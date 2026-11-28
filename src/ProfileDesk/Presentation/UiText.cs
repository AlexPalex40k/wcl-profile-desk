namespace ProfileDesk.Presentation;

public sealed class UiText(UiLanguage language)
{
    public UiLanguage Language { get; } = language;

    public string Profile => Choose("Profile", "Профиль");
    public string About => Choose("About", "О разработчике");
    public string Appearance => Choose("Dark mode", "Тёмная тема");
    public string LanguageLabel => Choose("Language", "Язык");
    public string Welcome => Choose("Your account profile", "Профиль вашего аккаунта");
    public string ProfilePrompt => Choose("Sign in or create an account to see your profile.", "Войдите или создайте аккаунт, чтобы увидеть свой профиль.");
    public string Account => Choose("Account", "Аккаунт");
    public string DeveloperName => Choose("Alexander Pakhotin", "Александр Пахотин");
    public string Specialization => Choose(".NET Developer", ".NET-разработчик");
    public string ProjectDescription => Choose(
        "Profile Desk is an Avalonia desktop app for signing in, registering and viewing an account profile.",
        "Profile Desk — десктопное приложение на Avalonia для входа, регистрации и просмотра профиля.");

    private string Choose(string english, string russian) =>
        Language == UiLanguage.Russian ? russian : english;
}
