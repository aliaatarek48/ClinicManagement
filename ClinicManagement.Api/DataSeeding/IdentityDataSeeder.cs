using ClinicManagement.Api.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace ClinicManagement.Api.DataSeeding;

// No public sign-up, so the roles and the first Admin must exist on day one (BR-19).
public static class IdentityDataSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole> roles, UserManager<ApplicationUser> users,
        IConfiguration config, ILogger logger)
    {
        foreach (var role in AppRoles.All)
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];   // from User Secrets, never from code
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning("SeedAdmin:Email or SeedAdmin:Password is missing — no Admin seeded");
            return;
        }

        if (await users.FindByEmailAsync(email) is not null) return;

        var admin = new ApplicationUser { UserName = email, Email = email, FullName = "Clinic Admin" };
        var result = await users.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            logger.LogError("Admin seeding failed: {Errors}", string.Join(" ", result.Errors.Select(e => e.Description)));
            return;
        }

        await users.AddToRoleAsync(admin, AppRoles.Admin);
        logger.LogInformation("Seeded Admin {Email}", email);
    }
}
