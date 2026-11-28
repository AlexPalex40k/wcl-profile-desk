using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ProfileDesk.Presentation;

public enum UiLanguage { English, Russian }

public sealed partial class UiPreferences : ObservableObject
{
    [ObservableProperty]
    private bool isDark;

    public UiText Text { get; private set; } = new(UiLanguage.English);

    [RelayCommand]
    private void UseEnglish() => SetLanguage(UiLanguage.English);

    [RelayCommand]
    private void UseRussian() => SetLanguage(UiLanguage.Russian);

    public void SetLanguage(UiLanguage language)
    {
        if (Text.Language == language)
            return;

        Text = new UiText(language);
        OnPropertyChanged(nameof(Text));
    }
}
