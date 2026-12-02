using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Asp.Versioning;
using ClinicManagement.Api;
using ClinicManagement.Api.BackgroundJobs;
using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Entities.Identity;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.HealthChecks;
using ClinicManagement.Api.Localization;
using ClinicManagement.Api.Repositories.Classes;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Classes;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using ClinicManagement.Api.Swagger;
using ClinicManagement.Api.Validators.Clinics;
using FluentValidation;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.FeatureManagement;

var builder = WebApplication.CreateBuilder(args);

// Serilog replaces the built-in logging providers; code still injects ILogger<T>.
// Levels and sinks (console + daily rolling file) come from the "Serilog" section.
builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

#region Services

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// External API: typed HttpClient created by IHttpClientFactory
builder.Services.Configure<HolidayApiSettings>(builder.Configuration.GetSection("HolidayApi"));
builder.Services.AddHttpClient<IHolidayService, HolidayService>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<HolidayApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(5);   // never wait forever
});

// Background jobs with Hangfire: jobs are stored in SQL Server, retried on failure, visible in a dashboard
builder.Services.Configure<BackgroundJobSettings>(builder.Configuration.GetSection("BackgroundJobs"));
builder.Services.AddHangfire(config => config
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();   // the hosted service that runs the jobs

// Health checks: the database and the holiday API (tagged "ready")
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ClinicDbContext>(tags: ["ready"])
    .AddCheck<HolidayApiHealthCheck>("holiday-api", tags: ["ready"]);

// PROVIDED for the Session 5 task: the email-sending service (MailKit)
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddTransient<IEmailService, EmailService>();

// Registers every validator in this project
builder.Services.AddValidatorsFromAssemblyContaining<CreateClinicDtoValidator>();

// One error format for the whole API: ProblemDetails + traceId
builder.Services.AddProblemDetails(o =>
    o.CustomizeProblemDetails = c =>
        c.ProblemDetails.Extensions["traceId"] = c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

#region Identity & JWT

// Users, roles and password hashing — without AddIdentity's cookies and login-page redirects
builder.Services.AddIdentityCore<ApplicationUser>(o => o.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ClinicDbContext>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;
if (string.IsNullOrEmpty(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Set Jwt:Key (32+ characters) in User Secrets: dotnet user-secrets set \"Jwt:Key\" \"...\"");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,   ValidIssuer = jwt.Issuer,
        ValidateAudience = true, ValidAudience = jwt.Audience,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
    });

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

#endregion

#region Rate limiting

var limits = builder.Configuration.GetSection("RateLimiting").Get<RateLimitSettings>() ?? new RateLimitSettings();

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Every request: a fixed window per client IP
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limits.GlobalPermitLimit,
                                                     Window = TimeSpan.FromMinutes(1) }));

    // Login and refresh: a much smaller window per client IP
    o.AddPolicy("auth", ctx =>
        RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limits.AuthPermitLimit,
                                                     Window = TimeSpan.FromMinutes(1) }));

    // Booking: a token bucket per user — short bursts are fine, a loop isn't
    o.AddPolicy("booking", ctx =>
        RateLimitPartition.GetTokenBucketLimiter(
            ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit = limits.BookingTokenLimit,
                TokensPerPeriod = limits.BookingTokensPerPeriod,
                ReplenishmentPeriod = TimeSpan.FromSeconds(limits.BookingReplenishSeconds),
                AutoReplenishment = true
            }));

    // 429 the same way as every other error: Retry-After + ProblemDetails + a Warning in the log
    o.OnRejected = async (context, ct) =>
    {
        var http = context.HttpContext;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            http.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();

        var logger = http.RequestServices.GetRequiredService<ILogger<RateLimitSettings>>();
        logger.LogWarning("Rate limit hit for {Ip} on {Path}", http.Connection.RemoteIpAddress, http.Request.Path);

        await http.RequestServices.GetRequiredService<IProblemDetailsService>().WriteAsync(new()
            { HttpContext = http, ProblemDetails = { Status = 429, Title = "Too many requests" } });
    };
});

#endregion

#region Localization & feature flags

// IStringLocalizer<T> + .resx files; the request's culture comes from ?culture= or Accept-Language
builder.Services.AddLocalization();

// Reads the "FeatureManagement" section; changes apply while the app runs (appsettings reloads on change)
builder.Services.AddFeatureManagement();

#endregion

#region Caching & versioning

builder.Services.AddMemoryCache();

// Every existing endpoint is 1.0 with no code changes; v2 is asked for with ?api-version=2.0
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ApiVersionReader = new QueryStringApiVersionReader("api-version");
    o.ReportApiVersions = true;   // api-supported-versions / api-deprecated-versions headers
})
.AddMvc()
.AddApiExplorer(o => o.GroupNameFormat = "'v'VVV");

builder.Services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

#endregion

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    // The "Authorize" button: paste the access token, Swagger sends "Authorization: Bearer ..."
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    o.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
    });
});

#endregion

var app = builder.Build();

await app.MigrateAndSeedAsync();

#region Pipeline

app.UseExceptionHandler();   // first: catches errors from everything after it

// Sets CultureInfo.CurrentCulture / CurrentUICulture for this request: en (default) or ar
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(SupportedCultures.English)
    .AddSupportedCultures(SupportedCultures.All)
    .AddSupportedUICultures(SupportedCultures.All));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        foreach (var d in app.DescribeApiVersions())
            o.SwaggerEndpoint($"/swagger/{d.GroupName}/swagger.json", d.GroupName.ToUpperInvariant());
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();   // who are you?
app.UseRateLimiter();      // after authentication: a policy can partition by user
app.UseAuthorization();    // may you?

app.MapControllers();

// Hangfire dashboard: by default only requests from this machine can open it
if (app.Environment.IsDevelopment())
    app.UseHangfireDashboard("/hangfire");

// Recurring jobs: added or updated at every startup, run by the Hangfire server
var jobSettings = app.Services.GetRequiredService<IOptions<BackgroundJobSettings>>().Value;
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<NoShowJob>(
    "no-show", job => job.RunAsync(CancellationToken.None), jobSettings.NoShowCron,
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<AppointmentEmailJobs>(
    "appointment-reminders", job => job.QueueRemindersAsync(CancellationToken.None), jobSettings.ReminderCron,
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });

app.MapHealthChecks("/health/live", new() { Predicate = _ => false })                      // alive? no checks
   .DisableRateLimiting();
app.MapHealthChecks("/health/ready", new() { Predicate = c => c.Tags.Contains("ready") })   // ready to serve?
   .DisableRateLimiting();
app.MapHealthChecks("/health").DisableRateLimiting();                                       // everything

#endregion

app.Run();
