namespace ProfileDesk.Authentication;

public interface IAuthApi
{
    Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken);
    Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken);
    Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken);
    Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken);
}
