using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using ProfileDesk.Authentication;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;

namespace ProfileDesk;

public sealed partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection()
                .AddSingleton(new UiPreferences { IsDark = ActualThemeVariant == ThemeVariant.Dark })
                .AddSingleton(_ => CreateAuthHttpClient())
                .AddSingleton<IAuthApi, AuthApiClient>()
                .AddSingleton<AuthSession>()
                .AddSingleton<AuthService>()
                .AddSingleton<AvatarLoader>()
                .AddSingleton<IRegistrationDialog>(provider => new RegistrationDialog(
                    () => desktop.MainWindow ?? throw new InvalidOperationException("The main window is not ready."),
                    () => ActivatorUtilities.CreateInstance<RegistrationViewModel>(provider)))
                .AddSingleton<AuthViewModel>()
                .AddSingleton<ProfileViewModel>()
                .AddSingleton<AboutViewModel>()
                .AddSingleton<MainViewModel>()
                .BuildServiceProvider();

            var window = (Window)AvaloniaXamlLoader.Load(
                new Uri("avares://ProfileDesk/Views/MainView.axaml"));
            window.DataContext = services.GetRequiredService<MainViewModel>();
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static HttpClient CreateAuthHttpClient()
    {
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = new Uri("https://fakeapifordevs.vercel.app/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
        var demoKey = Environment.GetEnvironmentVariable("PROFILE_DESK_DEMO_KEY");
        if (!string.IsNullOrWhiteSpace(demoKey))
            client.DefaultRequestHeaders.Add("X-Demo-Key", demoKey);

        return client;
    }
}
