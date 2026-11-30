using ProfileDesk.Contracts;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Supplies localized project and developer details for the About section.</summary>
public sealed class AboutViewModel(UiPreferences preferences) : ISectionViewModel
{
    public UiPreferences Preferences { get; } = preferences;
    public static Uri GitHub { get; } = new("https://github.com/AlexPalex40k");
    public static Uri EmailLink { get; } = new("mailto:narworker@gmail.com");
    public static string Email => EmailLink.OriginalString["mailto:".Length..];
}
