# ClinicManagement API

The course project for the Route .NET Track ASP.NET Core Web API course: a Clinic Management System
(clinics, doctors, patients, appointments) built over 8 sessions.

- One branch per session: `session-01` … `session-08`. Each branch is the code at the end of that session.
- `task-0N` branches hold each practice task's reference solution; the next session starts from it.
- `main` is the finished project (Session 8 + its task).

## Run it

1. .NET 10 SDK and SQL Server (LocalDB or full).
2. Check the connection string in `ClinicManagement.Api/appsettings.Development.json`.
3. `dotnet run --project ClinicManagement.Api` — migrations and seed data are applied at startup.
4. Open `/swagger`.
