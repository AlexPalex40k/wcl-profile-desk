using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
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
}
