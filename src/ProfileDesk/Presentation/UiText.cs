using ProfileDesk.Authentication;

namespace ProfileDesk.Presentation;

/// <summary>Provides captions, validation messages, and status text in the selected language.</summary>
public sealed class UiText(UiLanguage language)
{
    public UiLanguage Language { get; } = language;
    public bool IsEnglish => Language == UiLanguage.English;
    public bool IsRussian => Language == UiLanguage.Russian;

    public string Profile => Choose("Profile", "Профиль");
    public string About => Choose("About", "О разработчике");
    public string Appearance => Choose("Dark mode", "Тёмная тема");
    public string LanguageLabel => Choose("Language", "Язык");
    public string Welcome => Choose("Your account profile", "Профиль вашего аккаунта");
    public string ProfilePrompt => Choose("Sign in or create an account to see your profile.", "Войдите или создайте аккаунт, чтобы увидеть свой профиль.");
    public string Account => Choose("Account", "Аккаунт");
    public string Email => Choose("Email", "Электронная почта");
    public string Name => Choose("Name", "Имя");
    public string Role => Choose("Role", "Роль");
    public string Password => Choose("Password", "Пароль");
    public string SignIn => Choose("Sign in", "Войти");
    public string CreateAccount => Choose("Create account", "Создать аккаунт");
    public string Cancel => Choose("Cancel", "Отмена");
    public string SignOut => Choose("Sign out", "Выйти");
    public string SignedIn => Choose("Signed in", "Вход выполнен");
    public string Working => Choose("Please wait…", "Подождите…");
    public string InvalidEmail => Choose("Enter a valid email address.", "Укажите корректный адрес электронной почты.");
    public string PasswordRequired => Choose("Enter your password.", "Введите пароль.");
    public string InvalidName => Choose("Enter a name of 1–100 characters.", "Введите имя длиной от 1 до 100 символов.");
    public string InvalidPassword => Choose("Use at least 8 characters for the password.", "Пароль должен содержать не менее 8 символов.");
    public string RegistrationSignInFailed => Choose(
        "Registration succeeded. You can retry signing in.",
        "Регистрация прошла. Вы можете повторить вход.");
    public string LogoutNotRevoked => Choose(
        "You are signed out on this device. The API could not confirm that the session was revoked.",
        "На этом устройстве выполнен выход. API не подтвердил завершение сессии.");
    public string SharedDemoProfile => Choose(
        "The API returned a shared demo profile. The details below belong to that profile.",
        "API вернул общий демонстрационный профиль. Ниже показаны его данные.");
    public string DeveloperName => Choose("Alexander Pakhotin", "Александр Пахотин");
    public string Specialization => Choose(".NET Developer", ".NET-разработчик");
    public string ProjectDescription => Choose(
        "Profile Desk is an Avalonia desktop app for signing in, registering and viewing an account profile.",
        "Profile Desk — десктопное приложение на Avalonia для входа, регистрации и просмотра профиля.");

    private string Choose(string english, string russian)
    {
        return Language == UiLanguage.Russian ? russian : english;
    }

    /// <summary>Returns a localized explanation for the specified authentication failure.</summary>
    public string ForFailure(AuthFailure failure)
    {
        return failure switch
        {
            AuthFailure.InvalidInput => Choose("Check the information you entered.", "Проверьте введённые данные."),
            AuthFailure.Unauthorized => Choose("The API declined authorization.", "API отклонил авторизацию."),
            AuthFailure.Conflict => Choose("An account with this email already exists.", "Аккаунт с этой почтой уже существует."),
            AuthFailure.RateLimited => Choose("Too many requests. Try again shortly.", "Слишком много запросов. Попробуйте чуть позже."),
            AuthFailure.ServiceUnavailable => Choose("The API is temporarily unavailable.", "API временно недоступен."),
            AuthFailure.Network => Choose("Check your connection and try again.", "Проверьте подключение к сети и повторите попытку."),
            AuthFailure.Timeout => Choose("The request timed out. Try again.", "Время ожидания запроса истекло. Попробуйте ещё раз."),
            _ => Choose("The API returned an unexpected response.", "API вернул неожиданный ответ.")
        };
    }
}
