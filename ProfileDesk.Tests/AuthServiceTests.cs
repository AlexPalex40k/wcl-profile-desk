using ProfileDesk.Authentication;
using ProfileDesk.Contracts;
using ProfileDesk.Models;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;
using Xunit;

namespace ProfileDesk.Tests;

/// <summary>Covers session transitions and the registration form's automatic sign-in flow.</summary>
public sealed class AuthServiceTests
{
    private static readonly UserProfile DemoUser = new("profile", "demo@example.com", "Demo", "user", null);

    /// <summary>Verifies that sign-in publishes the API profile and marks a profile whose email differs from the login email.</summary>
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

    /// <summary>Verifies that a failed current-user request triggers revocation and preserves the original error.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailureToLoadProfileRevokesTokensAndLeavesSessionSignedOut(bool failLogout)
    {
        var session = new AuthSession();
        var api = new FakeApi { FailProfile = true, FailLogout = failLogout };
        var service = new AuthService(api, session);

        var failure = await Assert.ThrowsAsync<AuthException>(() =>
            service.SignInAsync("requested@example.com", "password", CancellationToken.None));

        Assert.Equal(AuthFailure.UnexpectedResponse, failure.Failure);
        Assert.Equal(new[] { "login", "me", "logout" }, api.Calls);
        Assert.False(session.IsAuthenticated);
        Assert.Null(session.User);
        Assert.Null(session.Tokens);
    }

    /// <summary>Verifies that canceling profile loading does not cancel token revocation.</summary>
    [Fact]
    public async Task CancellationWhileLoadingProfileStillRevokesTokens()
    {
        using var cancellation = new CancellationTokenSource();
        var session = new AuthSession();
        var api = new FakeApi { CancelDuringProfile = cancellation };
        var service = new AuthService(api, session);

        var failure = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            service.SignInAsync("requested@example.com", "password", cancellation.Token));

        Assert.Equal(cancellation.Token, failure.CancellationToken);
        Assert.Equal(new[] { "login", "me", "logout" }, api.Calls);
        Assert.False(session.IsAuthenticated);
        Assert.Null(session.Tokens);
    }

    /// <summary>Verifies that a revocation failure does not restore the cleared local session.</summary>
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

    /// <summary>Verifies that registration signs in, clears the password field, and requests that the dialog close.</summary>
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

    /// <summary>Verifies that a sign-in retry after successful registration skips the registration request.</summary>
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

    /// <summary>Verifies that an invalid registration password is reported before any API request.</summary>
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

    private static RegistrationViewModel CreateRegistration(FakeApi api, AuthSession session)
    {
        return new(new UiPreferences(), new AuthService(api, session))
        {
            Name = "Test User",
            Email = "test@example.com",
            Password = "fake-password"
        };
    }

    /// <summary>Records authentication requests and provides configurable responses for workflow tests.</summary>
    private sealed class FakeApi : IAuthApiClient
    {
        public List<string> Calls { get; } = [];
        public bool FailProfile { get; init; }
        public bool FailLogout { get; init; }
        public bool FailLogin { get; set; }
        public CancellationTokenSource? CancelDuringProfile { get; init; }

        /// <summary>Records a successful registration request.</summary>
        public Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken)
        {
            Calls.Add("register");
            return Task.CompletedTask;
        }

        /// <summary>Records a login request and returns test tokens or the configured login failure.</summary>
        public Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken)
        {
            Calls.Add("login");
            return FailLogin
                ? Task.FromException<AuthTokens>(new AuthException(AuthFailure.Unauthorized))
                : Task.FromResult(new AuthTokens("access", "refresh"));
        }

        /// <summary>Records a profile request and returns the demo profile or the configured service failure.</summary>
        public Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken)
        {
            Calls.Add("me");
            CancelDuringProfile?.Cancel();
            if (cancellationToken.IsCancellationRequested)
            {
                return Task.FromCanceled<UserProfile>(cancellationToken);
            }

            return FailProfile
                ? Task.FromException<UserProfile>(new AuthException(AuthFailure.UnexpectedResponse))
                : Task.FromResult(DemoUser);
        }

        /// <summary>Records a logout request, checks its refresh token, and applies the configured revocation outcome.</summary>
        public Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Assert.Equal("access", tokens.AccessToken);
            Assert.Equal("refresh", tokens.RefreshToken);
            Calls.Add("logout");
            return FailLogout
                ? Task.FromException(new AuthException(AuthFailure.ServiceUnavailable))
                : Task.CompletedTask;
        }
    }
}
