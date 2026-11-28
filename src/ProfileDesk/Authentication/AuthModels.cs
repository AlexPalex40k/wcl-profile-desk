namespace ProfileDesk.Authentication;

/// <summary>Represents the identity and display details returned by the current-user endpoint.</summary>
public sealed record UserProfile(string Id, string Email, string Name, string Role, Uri? Avatar);

/// <summary>Holds the access and refresh tokens for one authentication session.</summary>
public sealed class AuthTokens(string accessToken, string refreshToken)
{
    public string AccessToken { get; } = accessToken;
    public string RefreshToken { get; } = refreshToken;
}

/// <summary>Identifies the authentication failures that the interface can report to a user.</summary>
public enum AuthFailure
{
    InvalidInput,
    Unauthorized,
    Conflict,
    RateLimited,
    ServiceUnavailable,
    Network,
    Timeout,
    UnexpectedResponse
}

/// <summary>Reports a classified authentication failure and preserves its underlying cause when available.</summary>
public sealed class AuthException(AuthFailure failure, Exception? innerException = null)
    : Exception(failure.ToString(), innerException)
{
    public AuthFailure Failure { get; } = failure;
}
