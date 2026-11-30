using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProfileDesk.Presentation;

/// <summary>Identifies the languages available in the application interface.</summary>
public enum UiLanguage { English, Russian }

/// <summary>Shares the current language and theme settings across windows and views.</summary>
public sealed partial class UiPreferences : ObservableObject
{
    [ObservableProperty]
    private bool isDark;

    public UiText Text { get; private set; } = new(UiLanguage.English);

    [RelayCommand]
    private void UseEnglish()
    {
        SetLanguage(UiLanguage.English);
    }

    [RelayCommand]
    private void UseRussian()
    {
        SetLanguage(UiLanguage.Russian);
    }

    /// <summary>Replaces the display strings and notifies bindings when the requested language differs from the current language.</summary>
    public void SetLanguage(UiLanguage language)
    {
        if (Text.Language == language)
        {
            return;
        }

        Text = new UiText(language);
        OnPropertyChanged(nameof(Text));
    }
}
