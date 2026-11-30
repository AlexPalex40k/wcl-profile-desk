using ProfileDesk.Models;

namespace ProfileDesk.Authentication;

/// <summary>Defines the requests the application makes to the authentication API.</summary>
public interface IAuthApiClient
{
    /// <summary>Creates an account from an email address, name, and password.</summary>
    Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken);

    /// <summary>Exchanges account credentials for access and refresh tokens.</summary>
    Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>Returns the profile associated with the supplied access token.</summary>
    Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken);

    /// <summary>Requests revocation of the session identified by the supplied tokens.</summary>
    Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken);
}
