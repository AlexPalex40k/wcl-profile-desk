namespace ProfileDesk.Authentication;

public sealed record UserProfile(string Id, string Email, string Name, string Role, Uri? Avatar);

public sealed class AuthTokens(string accessToken, string refreshToken)
{
    public string AccessToken { get; } = accessToken;
    public string RefreshToken { get; } = refreshToken;
}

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

public sealed class AuthException(AuthFailure failure, Exception? innerException = null)
    : Exception(failure.ToString(), innerException)
{
    public AuthFailure Failure { get; } = failure;
}
