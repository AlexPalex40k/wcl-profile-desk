using System.Net;
using System.Text;
using System.Text.Json;
using ProfileDesk.Authentication;
using Xunit;

namespace ProfileDesk.Tests;

/// <summary>Verifies the HTTP contract and failure handling of the authentication client.</summary>
public sealed class AuthApiClientTests
{
    /// <summary>Checks authentication request paths, authorization headers, and response field mappings.</summary>
    [Fact]
    public async Task AuthFlowUsesTheApiRequestAndResponseContract()
    {
        using var http = new HttpClient(new StubHandler(async (request, cancellationToken) =>
        {
            switch (request.RequestUri!.AbsolutePath)
            {
                case "/api/auth/register":
                    Assert.Equal(HttpMethod.Post, request.Method);
                    using (var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken)))
                        Assert.Equal("Test User", body.RootElement.GetProperty("name").GetString());
                    return JsonResponse(HttpStatusCode.Created, """{"id":"registered"}""");
                case "/api/auth/login":
                    Assert.Equal(HttpMethod.Post, request.Method);
                    return JsonResponse(HttpStatusCode.OK, """{"access_token":"access","refresh_token":"refresh"}""");
                case "/api/auth/me":
                    Assert.Equal(HttpMethod.Get, request.Method);
                    Assert.Equal("Bearer access", request.Headers.Authorization?.ToString());
                    return JsonResponse(HttpStatusCode.OK,
                        """{"id":"current","email":"demo@example.com","name":"Demo","role":"user","avatar":"https://example.com/avatar.png"}""");
                case "/api/auth/logout":
                    Assert.Equal(HttpMethod.Post, request.Method);
                    Assert.Equal("Bearer access", request.Headers.Authorization?.ToString());
                    using (var body = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken)))
                        Assert.Equal("refresh", body.RootElement.GetProperty("refresh_token").GetString());
                    return JsonResponse(HttpStatusCode.OK, """{"success":true}""");
                default:
                    throw new InvalidOperationException(request.RequestUri.AbsolutePath);
            }
        }))
        {
            BaseAddress = new Uri("https://api.example.com/")
        };

        var api = new AuthApiClient(http);
        var cancellationToken = TestContextToken;

        await api.RegisterAsync("user@example.com", "Test User", "test password", cancellationToken);
        var tokens = await api.LoginAsync("user@example.com", "test password", cancellationToken);
        var profile = await api.GetCurrentUserAsync(tokens.AccessToken, cancellationToken);
        await api.LogoutAsync(tokens, cancellationToken);

        Assert.Equal("current", profile.Id);
        Assert.Equal("https://example.com/avatar.png", profile.Avatar?.AbsoluteUri);
    }

    /// <summary>Checks that representative HTTP errors produce the classifications used by the interface.</summary>
    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, AuthFailure.Unauthorized)]
    [InlineData(HttpStatusCode.TooManyRequests, AuthFailure.RateLimited)]
    [InlineData(HttpStatusCode.ServiceUnavailable, AuthFailure.ServiceUnavailable)]
    public async Task MapsHttpStatusToUiFacingFailure(HttpStatusCode status, AuthFailure expected)
    {
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(JsonResponse(status, """{"error":"example"}"""))))
        { 
            BaseAddress = new Uri("https://api.example.com/") 
        };
        var api = new AuthApiClient(http);

        var failure = await Assert.ThrowsAsync<AuthException>(() => api.GetCurrentUserAsync("token", TestContextToken));

        Assert.Equal(expected, failure.Failure);
    }

    /// <summary>Checks that a successful login status is rejected when the response lacks the required tokens.</summary>
    [Fact]
    public async Task RejectsSuccessfulResponseWithoutTokens()
    {
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"message":"unexpected"}"""))))
        { BaseAddress = new Uri("https://api.example.com/") };
        var api = new AuthApiClient(http);

        var failure = await Assert.ThrowsAsync<AuthException>(() =>
            api.LoginAsync("demo@example.com", "password", TestContextToken));

        Assert.Equal(AuthFailure.UnexpectedResponse, failure.Failure);
    }

    private static CancellationToken TestContextToken => CancellationToken.None;

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string body)
    {
        return new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }

    /// <summary>Routes test HTTP requests through a supplied response function.</summary>
    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return send(request, cancellationToken);
        }
    }
}
