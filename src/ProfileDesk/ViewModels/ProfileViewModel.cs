using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

public sealed class ProfileViewModel(UiPreferences preferences)
{
    public UiPreferences Preferences { get; } = preferences;
}
