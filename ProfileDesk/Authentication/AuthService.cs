using ProfileDesk.Contracts;
using ProfileDesk.Models;

namespace ProfileDesk.Authentication;

/// <summary>Coordinates the authentication API and local session state for the application.</summary>
public sealed class AuthService(IAuthApiClient api, AuthSession session)
{
    /// <summary>Creates an account through the API without changing the current session.</summary>
    public Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken)
    {
        return api.RegisterAsync(email, name, password, cancellationToken);
    }

    /// <summary>Authenticates the credentials and loads the current profile before publishing the local session.</summary>
    public async Task SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        var tokens = await api.LoginAsync(email, password, cancellationToken);
        UserProfile user;
        try
        {
            user = await api.GetCurrentUserAsync(tokens.AccessToken, cancellationToken);
        }
        catch
        {
            try
            {
                // Revoke the issued tokens even if the sign-in request was canceled.
                await api.LogoutAsync(tokens, CancellationToken.None);
            }
            catch
            {
                // A revocation failure must not mask the original sign-in error.
            }

            throw;
        }

        session.Start(tokens, user, email);
    }

    /// <summary>Clears the local session immediately and requests server-side revocation when tokens are available.</summary>
    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        var tokens = session.Tokens;
        session.Clear();
        if (tokens is not null)
        {
            await api.LogoutAsync(tokens, cancellationToken);
        }
    }
}
