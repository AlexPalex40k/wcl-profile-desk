using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Holds the main window's navigation, appearance settings, and account panel.</summary>
public sealed partial class MainViewModel : ObservableObject, IMainViewModel
{
    /// <summary>Creates the navigation sections and selects the profile page by default.</summary>
    public MainViewModel(UiPreferences preferences, ProfileViewModel profile, AboutViewModel about, AuthViewModel auth)
    {
        Preferences = preferences;
        Auth = auth;
        Sections = [
            new(profile, text => text.Profile),
            new(about, text => text.About)
        ];
        selectedSection = Sections[0];
    }

    public UiPreferences Preferences { get; }
    public AuthViewModel Auth { get; }
    public IReadOnlyList<NavigationItem> Sections { get; }

    [ObservableProperty]
    private NavigationItem selectedSection;
}
