using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    public MainViewModel(UiPreferences preferences, ProfileViewModel profile, AboutViewModel about, AuthViewModel auth)
    {
        Preferences = preferences;
        Auth = auth;
        Sections = [
            new(preferences, text => text.Profile, profile),
            new(preferences, text => text.About, about)
        ];
        selectedSection = Sections[0];
    }

    public UiPreferences Preferences { get; }
    public AuthViewModel Auth { get; }
    public IReadOnlyList<NavigationItem> Sections { get; }

    [ObservableProperty]
    private NavigationItem selectedSection;

    [RelayCommand]
    private void UseEnglish() => Preferences.SetLanguage(UiLanguage.English);

    [RelayCommand]
    private void UseRussian() => Preferences.SetLanguage(UiLanguage.Russian);
}
