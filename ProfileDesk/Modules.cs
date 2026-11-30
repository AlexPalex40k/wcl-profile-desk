using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using ProfileDesk.Authentication;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;

namespace ProfileDesk;

/// <summary>Registers the services and view models required by the desktop application.</summary>
internal static class Modules
{
    /// <summary>Builds the service provider for the main window using the supplied authentication transport.</summary>
    internal static ServiceProvider CreateServices(Window window, bool isDark, Func<HttpClient> createAuthHttpClient)
    {
        return new ServiceCollection()
            .AddSingleton(new UiPreferences { IsDark = isDark })
            .AddSingleton(_ => createAuthHttpClient())
            .AddSingleton<IAuthApiClient, AuthApiClient>()
            .AddSingleton<AuthSession>()
            .AddSingleton<AuthService>()
            .AddSingleton<AvatarLoader>()
            .AddSingleton<IRegistrationDialog>(provider => new RegistrationDialog(
                () => window,
                () => ActivatorUtilities.CreateInstance<RegistrationViewModel>(provider)))
            .AddSingleton<AuthViewModel>()
            .AddSingleton<ProfileViewModel>()
            .AddSingleton<AboutViewModel>()
            .AddSingleton<IMainViewModel, MainViewModel>()
            .BuildServiceProvider();
    }
}
