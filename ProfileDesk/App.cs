using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using ProfileDesk.Contracts;

namespace ProfileDesk;

/// <summary>Loads shared Avalonia resources and configures the desktop application's dependencies and lifetime.</summary>
public sealed partial class App : Application
{
    private static readonly TimeSpan AuthRequestTimeout = TimeSpan.FromSeconds(15);

    /// <summary>Loads the application-wide styles and resources declared in XAML.</summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>Creates the service provider and main window for the desktop lifetime.</summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var (window, services) = CreateMainWindow(CreateAuthHttpClient);
            desktop.MainWindow = window;
            desktop.Exit += (_, _) => services.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Builds the main window and its services using the supplied authentication transport.</summary>
    internal (Window Window, ServiceProvider Services) CreateMainWindow(Func<HttpClient> createAuthHttpClient)
    {
        var window = (Window)AvaloniaXamlLoader.Load(new Uri("avares://ProfileDesk/Views/MainView.axaml"));
        var services = Modules.CreateServices(window, ActualThemeVariant == ThemeVariant.Dark, createAuthHttpClient);

        window.DataContext = services.GetRequiredService<IMainViewModel>();
        return (window, services);
    }

    private static HttpClient CreateAuthHttpClient()
    {
        var client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = new Uri("https://fakeapifordevs.vercel.app/"),
            Timeout = AuthRequestTimeout
        };
        var demoKey = Environment.GetEnvironmentVariable("PROFILE_DESK_DEMO_KEY");
        if (!string.IsNullOrWhiteSpace(demoKey))
        {
            client.DefaultRequestHeaders.Add("X-Demo-Key", demoKey);
        }

        return client;
    }
}
