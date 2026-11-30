namespace ProfileDesk.Authentication;

/// <summary>Reports a classified authentication failure and preserves its underlying cause when available.</summary>
public sealed class AuthException(AuthFailure failure, Exception? innerException = null)
    : Exception(failure.ToString(), innerException)
{
    public AuthFailure Failure { get; } = failure;
}
