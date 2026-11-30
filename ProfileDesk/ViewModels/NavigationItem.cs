using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Associates a page view model with a title that follows the selected language.</summary>
public sealed class NavigationItem : ObservableObject
{
    private readonly Func<UiText, string> getTitle;

    /// <summary>Creates a navigation item and subscribes to language changes so its title stays current.</summary>
    public NavigationItem(ISectionViewModel page, Func<UiText, string> getTitle)
    {
        this.getTitle = getTitle;
        Page = page;

        Page.Preferences.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(UiPreferences.Text))
            {
                OnPropertyChanged(nameof(Title));
            }
        };
    }

    public string Title => getTitle(Page.Preferences.Text);
    public ISectionViewModel Page { get; }
}
