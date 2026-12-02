using System.Globalization;

namespace ClinicManagement.Api.Localization;

public static class SupportedCultures
{
    public const string English = "en";
    public const string Arabic = "ar";
    public static readonly string[] All = [English, Arabic];

    public static bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == Arabic;

    // Bilingual data: the value in the request's language.
    public static string Pick(string english, string arabic) => IsArabic ? arabic : english;
}
