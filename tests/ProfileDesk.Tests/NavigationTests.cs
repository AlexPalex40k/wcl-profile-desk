using ProfileDesk.Authentication;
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
        var session = new AuthSession();
        using var http = new HttpClient();
        using var avatarLoader = new AvatarLoader();
        using var profile = new ProfileViewModel(preferences, session, avatarLoader);
        var about = new AboutViewModel(preferences);
        using var auth = new AuthViewModel(preferences, new AuthService(new AuthApiClient(http), session), session, new UnusedDialog());
        var main = new MainViewModel(preferences, profile, about, auth);
        Assert.Same(profile, main.SelectedSection.Page);
        main.SelectedSection = main.Sections[1];

        preferences.UseRussianCommand.Execute(null);

        Assert.Equal("Профиль", main.Sections[0].Title);
        Assert.Equal("О разработчике", main.SelectedSection.Title);
        Assert.Same(about, main.SelectedSection.Page);

        preferences.UseEnglishCommand.Execute(null);

        Assert.Equal("About", main.SelectedSection.Title);
    }

    private sealed class UnusedDialog : IRegistrationDialog
    {
        public Task ShowAsync(string email) => throw new NotSupportedException();
    }
}
