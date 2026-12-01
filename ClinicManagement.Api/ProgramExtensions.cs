using ClinicManagement.Api.Contexts;
using ClinicManagement.Api.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api;

public static class ProgramExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

        var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
        if (pending.Count > 0)
        {
            logger.LogInformation("Applying {Count} pending migrations", pending.Count);
            await dbContext.Database.MigrateAsync();
        }

        var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
        await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger, app.Environment.IsDevelopment());
    }
}
