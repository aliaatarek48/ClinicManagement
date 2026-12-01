namespace ClinicManagement.Api.Entities.Identity;

// Role names in one place — no magic strings in [Authorize].
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";

    public static readonly string[] All = [Admin, Receptionist];
}
