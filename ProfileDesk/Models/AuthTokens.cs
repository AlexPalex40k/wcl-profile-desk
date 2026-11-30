namespace ProfileDesk.Models;

/// <summary>Holds the access and refresh tokens for one authentication session.</summary>
public sealed class AuthTokens(string accessToken, string refreshToken)
{
    public string AccessToken { get; } = accessToken;
    public string RefreshToken { get; } = refreshToken;
}
