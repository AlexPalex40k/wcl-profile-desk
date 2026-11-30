using Avalonia;

namespace ProfileDesk;

/// <summary>Provides the platform-independent entry point for the desktop app.</summary>
internal static class Program
{
    private const string SingleInstanceMutexName = "ProfileDesk.SingleInstance";

    /// <summary>Starts the desktop app when no other instance is running for the current user.</summary>
    [STAThread]
    public static void Main(string[] args)
    {
        var options = new NamedWaitHandleOptions
        {
            CurrentUserOnly = true,
            CurrentSessionOnly = false
        };

        using var mutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, options, out var isFirstInstance);
        if (!isFirstInstance)
        {
            return;
        }

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    /// <summary>Creates the Avalonia builder for the desktop app and the IDE previewer.</summary>
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect();
    }
}
