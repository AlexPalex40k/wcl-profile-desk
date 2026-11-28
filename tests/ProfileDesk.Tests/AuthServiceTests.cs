using ProfileDesk.Authentication;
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

    private sealed class FakeApi : IAuthApi
    {
        public List<string> Calls { get; } = [];
        public bool FailProfile { get; init; }
        public bool FailLogout { get; init; }

        public Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken)
        {
            Calls.Add("login");
            return Task.FromResult(new AuthTokens("access", "refresh"));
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
