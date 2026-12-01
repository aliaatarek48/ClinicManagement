using System.Text.Json.Serialization;
using ClinicManagement.Api;
using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Classes;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Classes;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Settings;
using ClinicManagement.Api.Validators.Clinics;
using FluentValidation;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Serilog;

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

// Registers every validator in this project
builder.Services.AddValidatorsFromAssemblyContaining<CreateClinicDtoValidator>();

// One error format for the whole API: ProblemDetails + traceId
builder.Services.AddProblemDetails(o =>
    o.CustomizeProblemDetails = c =>
        c.ProblemDetails.Extensions["traceId"] = c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

var app = builder.Build();

await app.MigrateAndSeedAsync();

#region Pipeline

app.UseExceptionHandler();   // first: catches errors from everything after it

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();
