using System.Globalization;
using System.Resources;
using ProfileDesk.Authentication;

namespace ProfileDesk.Presentation;

/// <summary>Provides captions, validation messages, and status text in the selected language.</summary>
public sealed class UiText(UiLanguage language)
{
    private static readonly ResourceManager Resources = new("ProfileDesk.Localization.Strings", typeof(UiText).Assembly);
    private readonly CultureInfo culture = CultureInfo.GetCultureInfo(language == UiLanguage.Russian ? "ru" : "en");

    public UiLanguage Language { get; } = language;
    public bool IsEnglish => Language == UiLanguage.English;
    public bool IsRussian => Language == UiLanguage.Russian;

    public string Profile => GetString(nameof(Profile));
    public string About => GetString(nameof(About));
    public string DarkMode => GetString(nameof(DarkMode));
    public string LanguageLabel => GetString(nameof(LanguageLabel));
    public string YourAccountProfile => GetString(nameof(YourAccountProfile));
    public string ProfilePrompt => GetString(nameof(ProfilePrompt));
    public string Account => GetString(nameof(Account));
    public string Email => GetString(nameof(Email));
    public string Name => GetString(nameof(Name));
    public string Role => GetString(nameof(Role));
    public string Password => GetString(nameof(Password));
    public string SignIn => GetString(nameof(SignIn));
    public string CreateAccount => GetString(nameof(CreateAccount));
    public string Cancel => GetString(nameof(Cancel));
    public string SignOut => GetString(nameof(SignOut));
    public string SignedIn => GetString(nameof(SignedIn));
    public string Working => GetString(nameof(Working));
    public string InvalidEmail => GetString(nameof(InvalidEmail));
    public string PasswordRequired => GetString(nameof(PasswordRequired));
    public string RegistrationSignInFailed => GetString(nameof(RegistrationSignInFailed));
    public string LogoutNotRevoked => GetString(nameof(LogoutNotRevoked));
    public string SharedDemoProfile => GetString(nameof(SharedDemoProfile));
    public string AboutProject => GetString(nameof(AboutProject));
    public string Developer => GetString(nameof(Developer));
    public string DeveloperName => GetString(nameof(DeveloperName));
    public string Specialization => GetString(nameof(Specialization));
    public string ProjectDescription => GetString(nameof(ProjectDescription));

    /// <summary>Returns the localized validation message for a name outside the allowed length.</summary>
    public string InvalidName(int maxLength)
    {
        return string.Format(culture, GetString(nameof(InvalidName)), maxLength);
    }

    /// <summary>Returns the localized validation message for a password below the required length.</summary>
    public string InvalidPassword(int minLength)
    {
        return string.Format(culture, GetString(nameof(InvalidPassword)), minLength);
    }

    /// <summary>Returns a localized explanation for the specified authentication failure.</summary>
    public string ForFailure(AuthFailure failure)
    {
        return Resources.GetString($"AuthError{failure}", culture) ?? GetString("AuthErrorUnexpectedResponse");
    }

    private string GetString(string key)
    {
        return Resources.GetString(key, culture)
            ?? throw new InvalidOperationException($"Missing UI string resource '{key}'.");
    }
}
