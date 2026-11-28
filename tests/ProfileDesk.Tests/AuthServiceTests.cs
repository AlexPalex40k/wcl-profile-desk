using ProfileDesk.Authentication;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;
using Xunit;

namespace ProfileDesk.Tests;

public sealed class AuthServiceTests
{
    private static readonly UserProfile DemoUser = new("profile", "demo@example.com", "Demo", "user", null);

    [Fact]
    public async Task SignInPublishesTheProfileReturnedByMeAndFlagsTheDemoIdentity()
    {
        var api = new FakeApi();
        var session = new AuthSession();
        var service = new AuthService(api, session);

        await service.SignInAsync("requested@example.com", "password", CancellationToken.None);

        Assert.Equal(new[] { "login", "me" }, api.Calls);
        Assert.True(session.IsAuthenticated);
        Assert.True(session.IsDemoProfile);
        Assert.Same(DemoUser, session.User);
    }

    [Fact]
    public async Task FailureToLoadProfileLeavesSessionSignedOut()
    {
        var session = new AuthSession();
        var api = new FakeApi { FailProfile = true };
        var service = new AuthService(api, session);

        await Assert.ThrowsAsync<AuthException>(() =>
            service.SignInAsync("requested@example.com", "password", CancellationToken.None));

        Assert.False(session.IsAuthenticated);
        Assert.Null(session.User);
    }

    [Fact]
    public async Task SignOutClearsLocalStateEvenWhenTheServerCannotRevokeTheSession()
    {
        var session = new AuthSession();
        var api = new FakeApi { FailLogout = true };
        var service = new AuthService(api, session);
        await service.SignInAsync(DemoUser.Email.ToUpperInvariant(), "password", CancellationToken.None);
        Assert.False(session.IsDemoProfile);

        await Assert.ThrowsAsync<AuthException>(() => service.SignOutAsync(CancellationToken.None));

        Assert.Equal(new[] { "login", "me", "logout" }, api.Calls);
        Assert.False(session.IsAuthenticated);
        Assert.Null(session.User);
    }

    [Fact]
    public async Task RegistrationSignsInAndClosesTheDialog()
    {
        var api = new FakeApi();
        var session = new AuthSession();
        using var form = CreateRegistration(api, session);
        var closed = false;
        form.CloseRequested += (_, _) => closed = true;

        await form.SubmitCommand.ExecuteAsync(null);

        Assert.Equal(new[] { "register", "login", "me" }, api.Calls);
        Assert.True(session.IsAuthenticated);
        Assert.True(closed);
        Assert.Empty(form.Password);
    }

    [Fact]
    public async Task RetryingAfterFailedAutomaticSignInDoesNotRegisterAgain()
    {
        var api = new FakeApi { FailLogin = true };
        var session = new AuthSession();
        using var form = CreateRegistration(api, session);
        var closed = false;
        form.CloseRequested += (_, _) => closed = true;

        await form.SubmitCommand.ExecuteAsync(null);

        Assert.False(closed);
        Assert.True(form.AccountCreated);
        Assert.False(session.IsAuthenticated);
        Assert.Contains("Registration succeeded", form.Error);
        form.Preferences.SetLanguage(UiLanguage.Russian);
        Assert.Contains("Регистрация прошла", form.Error);

        api.FailLogin = false;
        await form.SubmitCommand.ExecuteAsync(null);

        Assert.Equal(new[] { "register", "login", "login", "me" }, api.Calls);
        Assert.True(session.IsAuthenticated);
        Assert.True(closed);
    }

    [Fact]
    public async Task InvalidRegistrationDoesNotCallTheApi()
    {
        var api = new FakeApi();
        var session = new AuthSession();
        using var form = CreateRegistration(api, session);
        form.Password = "123";

        await form.SubmitCommand.ExecuteAsync(null);

        Assert.True(form.HasError);
        Assert.Empty(api.Calls);
    }

    private static RegistrationViewModel CreateRegistration(FakeApi api, AuthSession session) =>
        new(new UiPreferences(), new AuthService(api, session))
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "fake-password"
        };

    private sealed class FakeApi : IAuthApi
    {
        public List<string> Calls { get; } = [];
        public bool FailProfile { get; init; }
        public bool FailLogout { get; init; }
        public bool FailLogin { get; set; }

        public Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken)
        {
            Calls.Add("register");
            return Task.CompletedTask;
        }

        public Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken)
        {
            Calls.Add("login");
            return FailLogin
                ? Task.FromException<AuthTokens>(new AuthException(AuthFailure.Unauthorized))
                : Task.FromResult(new AuthTokens("access", "refresh"));
        }

        public Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken)
        {
            Calls.Add("me");
            return FailProfile
                ? Task.FromException<UserProfile>(new AuthException(AuthFailure.ServiceUnavailable))
                : Task.FromResult(DemoUser);
        }

        public Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken)
        {
            Calls.Add("logout");
            Assert.Equal("refresh", tokens.RefreshToken);
            return FailLogout
                ? Task.FromException(new AuthException(AuthFailure.ServiceUnavailable))
                : Task.CompletedTask;
        }
    }
}
