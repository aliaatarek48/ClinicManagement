# ClinicManagement API

The course project for the Route .NET Track ASP.NET Core Web API course: a Clinic Management System
(clinics, doctors, patients, appointments) built over 9 sessions.

## Branches

| Branch | Contains |
| --- | --- |
| `session-01` … `session-09` | The code at the end of each session (built live). |
| `task-01` … `task-09` | The previous branch + that session's practice task solution. The next session starts from it. |
| `main` | The finished project (Session 9 + its task). |

## Run it

1. Install the .NET 10 SDK and SQL Server (LocalDB or full). Check `ConnectionStrings:DefaultConnection`
   in `ClinicManagement.Api/appsettings.Development.json`.
2. From Session 6 on, set the secrets once (they never go in appsettings):
   ```
   cd ClinicManagement.Api
   dotnet user-secrets set "Jwt:Key" "a-long-random-secret-of-at-least-32-characters"
   dotnet user-secrets set "SeedAdmin:Password" "Admin@123"
   ```
3. From Session 5 on, Hangfire stores its jobs in the same database; open https://localhost:7001/hangfire
   (local requests only) to see and trigger the No-Show and reminder jobs.
   From the Session 5 task on, run smtp4dev (`dotnet tool install -g Rnwood.Smtp4dev`, then `smtp4dev`)
   to see appointment emails at http://localhost:5000.
4. `dotnet run --project ClinicManagement.Api --launch-profile https` — migrations and seed data run at startup.
5. Open https://localhost:7001/swagger. Sign in with `admin@clinic.com` and use the Authorize button.
6. From Session 4 on, logs go through Serilog: to the console and to a daily file in
   `ClinicManagement.Api/logs/clinic-YYYYMMDD.log` (kept 14 days, ignored by git). Levels and sinks live in the
   `Serilog` section of `appsettings.json`; Development lowers the levels in `appsettings.Development.json`.

## Languages and feature flags (Session 9)

- Send `Accept-Language: ar` (or add `?culture=ar`) to get messages and clinic/doctor names in Arabic; English is the default.
- `FeatureManagement:AppointmentEmails` in `appsettings.json` turns appointment emails on or off while the app runs.

## Postman

Import `postman/ClinicManagement.postman_collection.json` and `postman/Local.postman_environment.json`.
Run "Auth → Login as Admin" first; the token is saved for every other request.

## Project layout

Controllers → Services → Repositories → `ClinicDbContext`, the same layers as the MVC course.
Business rules throw `BadRequestException` (400) or `ConflictException` (409); `GlobalExceptionHandler`
turns every error into ProblemDetails with a `traceId`.
