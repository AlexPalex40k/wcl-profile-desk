using Avalonia;

namespace ProfileDesk;

/// <summary>Provides the platform-independent entry point for the desktop app.</summary>
internal static class Program
{
    /// <summary>Starts Avalonia with platform detection and the classic desktop lifetime.</summary>
    [STAThread]
    public static void Main(string[] args)
    {
        AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
    }
}
