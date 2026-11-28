using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProfileDesk.Authentication;

public sealed class AuthApiClient(HttpClient http) : IAuthApi
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task RegisterAsync(string email, string name, string password, CancellationToken cancellationToken)
    {
        using var request = Post("register", new { email, name, password });
        var result = await SendAsync<RegistrationResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.Id))
            throw new AuthException(AuthFailure.UnexpectedResponse);
    }

    public async Task<AuthTokens> LoginAsync(string email, string password, CancellationToken cancellationToken)
    {
        using var request = Post("login", new { email, password });
        var result = await SendAsync<TokenResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.AccessToken) || string.IsNullOrWhiteSpace(result.RefreshToken))
            throw new AuthException(AuthFailure.UnexpectedResponse);

        return new AuthTokens(result.AccessToken, result.RefreshToken);
    }

    public async Task<UserProfile> GetCurrentUserAsync(string accessToken, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var result = await SendAsync<ProfileResponse>(request, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(result.Id) || string.IsNullOrWhiteSpace(result.Email)
            || string.IsNullOrWhiteSpace(result.Name) || string.IsNullOrWhiteSpace(result.Role))
        {
            throw new AuthException(AuthFailure.UnexpectedResponse);
        }

        var avatar = Uri.TryCreate(result.Avatar, UriKind.Absolute, out var uri)
            && uri.Scheme == Uri.UriSchemeHttps ? uri : null;
        return new UserProfile(result.Id, result.Email, result.Name, result.Role, avatar);
    }

    public async Task LogoutAsync(AuthTokens tokens, CancellationToken cancellationToken)
    {
        using var request = Post("logout", new { refreshToken = tokens.RefreshToken });
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        var result = await SendAsync<LogoutResponse>(request, cancellationToken).ConfigureAwait(false);
        if (!result.Success)
            throw new AuthException(AuthFailure.UnexpectedResponse);
    }

    private static HttpRequestMessage Post<T>(string operation, T body) =>
        new(HttpMethod.Post, $"api/auth/{operation}") { Content = JsonContent.Create(body, options: Json) };

    private async Task<T> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                throw new AuthException(ClassifyStatus(response.StatusCode));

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

    private static AuthFailure ClassifyStatus(HttpStatusCode status) => status switch
    {
        HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => AuthFailure.InvalidInput,
        HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => AuthFailure.Unauthorized,
        HttpStatusCode.Conflict => AuthFailure.Conflict,
        HttpStatusCode.TooManyRequests => AuthFailure.RateLimited,
        HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout => AuthFailure.Timeout,
        >= HttpStatusCode.InternalServerError => AuthFailure.ServiceUnavailable,
        _ => AuthFailure.UnexpectedResponse
    };

    private sealed record RegistrationResponse(string? Id);
    private sealed record TokenResponse(string? AccessToken, string? RefreshToken);
    private sealed record ProfileResponse(string? Id, string? Email, string? Name, string? Role, string? Avatar);
    private sealed record LogoutResponse(bool Success);
}
