using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Associates a page view model with a title that follows the selected language.</summary>
public sealed class NavigationItem : ObservableObject
{
    private readonly UiPreferences preferences;
    private readonly Func<UiText, string> getTitle;

    /// <summary>Creates a navigation item and subscribes to language changes so its title stays current.</summary>
    public NavigationItem(UiPreferences preferences, Func<UiText, string> getTitle, object page)
    {
        this.preferences = preferences;
        this.getTitle = getTitle;
        Page = page;

        preferences.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(UiPreferences.Text))
            {
                OnPropertyChanged(nameof(Title));
            }
        };
    }

    public string Title => getTitle(preferences.Text);
    public object Page { get; }
}
