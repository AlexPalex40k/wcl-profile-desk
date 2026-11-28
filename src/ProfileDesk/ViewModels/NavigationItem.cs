using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

public sealed class NavigationItem : ObservableObject
{
    private readonly UiPreferences preferences;
    private readonly Func<UiText, string> getTitle;

    public NavigationItem(UiPreferences preferences, Func<UiText, string> getTitle, object page)
    {
        this.preferences = preferences;
        this.getTitle = getTitle;
        Page = page;
        preferences.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(UiPreferences.Text))
                OnPropertyChanged(nameof(Title));
        };
    }

    public string Title => getTitle(preferences.Text);
    public object Page { get; }
}
