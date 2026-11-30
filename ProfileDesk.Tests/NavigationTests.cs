using ProfileDesk.Authentication;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;
using Xunit;

namespace ProfileDesk.Tests;

/// <summary>Covers how the main window's navigation responds to language changes.</summary>
public sealed class NavigationTests
{
    /// <summary>Verifies that the navigation titles translate while the selected page instance is preserved.</summary>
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

    /// <summary>Rejects unexpected registration requests during navigation-only tests.</summary>
    private sealed class UnusedDialog : IRegistrationDialog
    {
        /// <summary>Throws if a navigation test inadvertently opens the registration dialog.</summary>
        public Task ShowAsync(string email)
        {
            throw new NotSupportedException();
        }
    }
}
