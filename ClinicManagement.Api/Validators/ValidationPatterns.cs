namespace ClinicManagement.Api.Validators;

public static class ValidationPatterns
{
    // Egyptian mobile number, the same pattern as GymManagement.
    public const string EgyptianMobile = @"^(010|011|012|015)\d{8}$";

    // Egyptian landline with area code, e.g. 0223456701.
    public const string EgyptianPhone = @"^0\d{8,10}$";
}
