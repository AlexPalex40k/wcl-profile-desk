using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;
using Xunit;

namespace ProfileDesk.Tests;

public sealed class NavigationTests
{
    [Fact]
    public void LanguageSwitchUpdatesSectionTitlesWithoutChangingTheSelectedPage()
    {
        var preferences = new UiPreferences();
        var profile = new ProfileViewModel(preferences);
        var about = new AboutViewModel(preferences);
        var main = new MainViewModel(preferences, profile, about);
        Assert.Same(profile, main.SelectedSection.Page);
        main.SelectedSection = main.Sections[1];

        main.UseRussianCommand.Execute(null);

        Assert.Equal("Профиль", main.Sections[0].Title);
        Assert.Equal("О разработчике", main.SelectedSection.Title);
        Assert.Same(about, main.SelectedSection.Page);

        main.UseEnglishCommand.Execute(null);

        Assert.Equal("About", main.SelectedSection.Title);
    }
}
