using Avalonia;

namespace ProfileDesk;

/// <summary>Provides the platform-independent entry point for the desktop app.</summary>
internal static class Program
{
    /// <summary>Starts Avalonia with platform detection and the classic desktop lifetime.</summary>
    [STAThread]
    public static void Main(string[] args)
    {
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>Creates the Avalonia builder for the desktop app and the IDE previewer.</summary>
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
