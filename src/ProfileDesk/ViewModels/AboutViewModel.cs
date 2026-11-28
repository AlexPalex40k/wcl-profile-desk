using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

public sealed class AboutViewModel(UiPreferences preferences)
{
    public UiPreferences Preferences { get; } = preferences;
    public static Uri GitHub { get; } = new("https://github.com/AlexPalex40k");
    public static Uri EmailLink { get; } = new("mailto:narworker@gmail.com");
    public static string Email => EmailLink.OriginalString["mailto:".Length..];
}
