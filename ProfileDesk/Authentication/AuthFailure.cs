namespace ProfileDesk.Authentication;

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
