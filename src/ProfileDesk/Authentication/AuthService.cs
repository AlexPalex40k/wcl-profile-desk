namespace ProfileDesk.Authentication;

public sealed class AuthService(IAuthApi api, AuthSession session)
{
    public Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken) =>
        api.RegisterAsync(email, name, password, cancellationToken);

    public async Task SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        var tokens = await api.LoginAsync(email, password, cancellationToken);
        var user = await api.GetCurrentUserAsync(tokens.AccessToken, cancellationToken);
        session.Start(tokens, user, email);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        var tokens = session.Tokens;
        session.Clear();
        if (tokens is not null)
            await api.LogoutAsync(tokens, cancellationToken);
    }
}
