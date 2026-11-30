using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ProfileDesk.Contracts;
using ProfileDesk.Models;

namespace ProfileDesk.Authentication;

/// <summary>Implements the authentication API over HTTP and maps transport and response failures to application errors.</summary>
public sealed class AuthApiClient(HttpClient http) : IAuthApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    /// <summary>Posts the registration details and verifies that the response contains an account ID.</summary>
    public async Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken)
    {
        using var request = Post("register", new { email, name, password });
        var result = await SendAsync<RegistrationResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.Id))
        {
            throw new AuthException(AuthFailure.UnexpectedResponse);
        }
    }

    /// <summary>Posts the credentials and returns the access and refresh tokens required for the session.</summary>
    public async Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        using var request = Post("login", new { email, password });
        var result = await SendAsync<TokenResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.AccessToken) || string.IsNullOrWhiteSpace(result.RefreshToken))
        {
            throw new AuthException(AuthFailure.UnexpectedResponse);
        }

        return new AuthTokens(result.AccessToken, result.RefreshToken);
    }

    /// <summary>Loads the current user's profile with a bearer token and validates the required profile fields.</summary>
    public async Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var result = await SendAsync<ProfileResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.Id) ||
            string.IsNullOrWhiteSpace(result.Email) ||
            string.IsNullOrWhiteSpace(result.Name) ||
            string.IsNullOrWhiteSpace(result.Role))
        {
            throw new AuthException(AuthFailure.UnexpectedResponse);
        }

        var avatar = Uri.TryCreate(result.Avatar, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps ? uri : null;

        return new UserProfile(result.Id, result.Email, result.Name, result.Role, avatar);
    }

    /// <summary>Sends the refresh token to the logout endpoint and requires confirmation of revocation.</summary>
    public async Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken)
    {
        using var request = Post("logout", new { refreshToken = tokens.RefreshToken });
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        var result = await SendAsync<LogoutResponse>(request, cancellationToken).ConfigureAwait(false);
        if (!result.Success)
        {
            throw new AuthException(AuthFailure.UnexpectedResponse);
        }
    }

    private static HttpRequestMessage Post<T>(string operation, T body)
    {
        return new(HttpMethod.Post, $"api/auth/{operation}") { Content = JsonContent.Create(body, options: Json) };
    }

    private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new AuthException(ClassifyStatus(response.StatusCode));
            }

            return await response.Content.ReadFromJsonAsync<T>(Json, cancellationToken).ConfigureAwait(false)
                ?? throw new AuthException(AuthFailure.UnexpectedResponse);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AuthException(AuthFailure.Timeout, exception);
        }
        catch (HttpRequestException exception)
        {
            throw new AuthException(AuthFailure.Network, exception);
        }
        catch (JsonException exception)
        {
            throw new AuthException(AuthFailure.UnexpectedResponse, exception);
        }
    }

    private static AuthFailure ClassifyStatus(HttpStatusCode status)
    {
        return status switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => AuthFailure.InvalidInput,
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => AuthFailure.Unauthorized,
            HttpStatusCode.Conflict => AuthFailure.Conflict,
            HttpStatusCode.TooManyRequests => AuthFailure.RateLimited,
            HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout => AuthFailure.Timeout,
            >= HttpStatusCode.InternalServerError => AuthFailure.ServiceUnavailable,
            _ => AuthFailure.UnexpectedResponse
        };
    }

    /// <summary>Contains the account ID needed to verify a registration response.</summary>
    private sealed record RegistrationResponse(string? Id);

    /// <summary>Contains the access and refresh tokens returned by the login endpoint.</summary>
    private sealed record TokenResponse(string? AccessToken, string? RefreshToken);

    /// <summary>Contains the current-user response fields consumed by the profile view.</summary>
    private sealed record ProfileResponse(string? Id, string? Email, string? Name, string? Role, string? Avatar);

    /// <summary>Contains the server's confirmation that a session was revoked.</summary>
    private sealed record LogoutResponse(bool Success);
}
