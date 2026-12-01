using System.Text.Json.Serialization;
using ClinicManagement.Api;
using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Classes;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Classes;
using ClinicManagement.Api.Services.Interfaces;
using ClinicManagement.Api.Validators.Clinics;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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
