using System.Net;
using System.Text;
using System.Text.Json;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(ProfileDesk.App))]

namespace ProfileDesk.Tests;

/// <summary>Covers the main authentication flow through the compiled Avalonia views.</summary>
public sealed class RegistrationFlowUiTests
{
    private const string TestName = "Sample Developer";
    private const string TestEmail = "sample@example.com";
    private const string TestPassword = "sample-password";
    private const string TestId = "user-123";
    private const string TestRole = "reviewer";
    private static readonly TimeSpan UiCommandTimeout = TimeSpan.FromSeconds(5);

    /// <summary>Signs in from the account panel and verifies the profile loaded from the API.</summary>
    [AvaloniaFact]
    public async Task SignInFromAccountPanelShowsTheProfile()
    {
        var handler = new AuthFlowHandler();
        var (window, services) = CreateMainWindow(handler);
        using var disposeServices = services;

        try
        {
            window.Show();
            AssertGuestView(window);
            TypeInto(window, "Email", TestEmail);
            TypeInto(window, "Password", TestPassword);

            await ClickButtonAsync(window, "Sign in");
            Dispatcher.UIThread.RunJobs();

            Assert.Equal(new[] { "POST /api/auth/login", "GET /api/auth/me" }, handler.Requests);
            var profile = VisibleText(window);
            Assert.Contains(TestName, profile);
            Assert.Contains(TestEmail, profile);
            Assert.Contains(TestId, profile);
            Assert.Contains(TestRole, profile);
            Assert.DoesNotContain("Your account profile", profile);
            Assert.DoesNotContain(VisibleControls<Button>(window), button => Equals(button.Content, "Sign in"));
            Assert.Contains(VisibleControls<Button>(window), button => Equals(button.Content, "Sign out"));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Registers from the dialog, verifies the automatically loaded profile, and signs out.</summary>
    [AvaloniaFact]
    public async Task RegistrationShowsTheProfileAndSignOutReturnsToGuest()
    {
        var handler = new AuthFlowHandler();
        var (window, services) = CreateMainWindow(handler);
        using var disposeServices = services;

        try
        {
            window.Show();
            AssertGuestView(window);

            var (dialog, dialogClosed) = OpenAndFillRegistrationForm(window);
            await ClickButtonAsync(dialog, "Create account");
            await dialogClosed;
            Dispatcher.UIThread.RunJobs();

            Assert.False(dialog.IsVisible);
            Assert.Empty(window.OwnedWindows);
            Assert.Equal(new[] { "POST /api/auth/register", "POST /api/auth/login", "GET /api/auth/me" }, handler.Requests);
            var profile = VisibleText(window);
            Assert.Contains(TestName, profile);
            Assert.Contains(TestEmail, profile);
            Assert.Contains(TestId, profile);
            Assert.Contains(TestRole, profile);
            Assert.DoesNotContain("Your account profile", profile);
            Assert.DoesNotContain(VisibleControls<Button>(window), button => Equals(button.Content, "Sign in"));

            await ClickButtonAsync(window, "Sign out");
            Dispatcher.UIThread.RunJobs();

            AssertGuestView(window);
            Assert.DoesNotContain(TestName, VisibleText(window));
            Assert.DoesNotContain(TestEmail, VisibleText(window));
            Assert.Equal(
                new[] { "POST /api/auth/register", "POST /api/auth/login", "GET /api/auth/me", "POST /api/auth/logout" },
                handler.Requests);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies that a failed automatic sign-in can be retried from the dialog without registering again.</summary>
    [AvaloniaFact]
    public async Task RegistrationDialogAllowsSignInRetryAfterAutomaticSignInFails()
    {
        var handler = new AuthFlowHandler(failFirstLogin: true);
        var (window, services) = CreateMainWindow(handler);
        using var disposeServices = services;

        try
        {
            window.Show();
            var (dialog, dialogClosed) = OpenAndFillRegistrationForm(window);

            await ClickButtonAsync(dialog, "Create account");
            Dispatcher.UIThread.RunJobs();

            Assert.True(dialog.IsVisible);
            AssertGuestView(window);
            Assert.Contains("Registration succeeded. You can retry signing in. The API is temporarily unavailable.",
                VisibleText(dialog));
            Assert.DoesNotContain(VisibleControls<Button>(dialog), button => Equals(button.Content, "Create account"));
            Assert.Equal(new[] { "POST /api/auth/register", "POST /api/auth/login" }, handler.Requests);

            await ClickButtonAsync(dialog, "Sign in");
            await dialogClosed;
            Dispatcher.UIThread.RunJobs();

            Assert.False(dialog.IsVisible);
            Assert.Empty(window.OwnedWindows);
            Assert.Contains(TestName, VisibleText(window));
            Assert.Contains(TestEmail, VisibleText(window));
            Assert.Contains(VisibleControls<Button>(window), button => Equals(button.Content, "Sign out"));
            Assert.Equal(
                new[] { "POST /api/auth/register", "POST /api/auth/login", "POST /api/auth/login", "GET /api/auth/me" },
                handler.Requests);
        }
        finally
        {
            window.Close();
        }
    }

    private static (Window Window, IDisposable Services) CreateMainWindow(AuthFlowHandler handler)
    {
        var app = Assert.IsType<App>(Application.Current);
        return app.CreateMainWindow(() => new HttpClient(handler)
        {
            BaseAddress = new Uri("https://auth.example.invalid/")
        });
    }

    private static (Window Dialog, Task Closed) OpenAndFillRegistrationForm(Window window)
    {
        var dialogClosed = ClickButtonAsync(window, "Create account");
        var dialog = Assert.Single(window.OwnedWindows);
        Assert.True(dialog.IsVisible);
        TypeInto(dialog, "Name", TestName);
        TypeInto(dialog, "Email", TestEmail);
        TypeInto(dialog, "Password", TestPassword);
        return (dialog, dialogClosed);
    }

    private static void AssertGuestView(Window window)
    {
        Assert.Contains("Sign in or create an account to see your profile.", VisibleText(window));
        Assert.Contains(VisibleControls<Button>(window), button => Equals(button.Content, "Sign in"));
        Assert.DoesNotContain(VisibleControls<Button>(window), button => Equals(button.Content, "Sign out"));
    }

    private static Task ClickButtonAsync(Window window, string label)
    {
        var button = Assert.Single(VisibleControls<Button>(window), candidate => Equals(candidate.Content, label));
        var command = Assert.IsAssignableFrom<IAsyncRelayCommand>(button.Command);
        Click(window, button);
        var execution = command.ExecutionTask;
        Assert.NotNull(execution);
        return execution.WaitAsync(UiCommandTimeout);
    }

    private static void TypeInto(Window window, string label, string text)
    {
        var field = Assert.Single(VisibleControls<TextBox>(window), control => AutomationProperties.GetName(control) == label);
        Click(window, field);
        window.KeyTextInput(text);
    }

    private static void Click(Window window, Control control)
    {
        Assert.True(control.IsEffectivelyEnabled);
        var position = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window);
        Assert.NotNull(position);
        window.MouseDown(position.Value, MouseButton.Left);
        window.MouseUp(position.Value, MouseButton.Left);
    }

    private static IEnumerable<string?> VisibleText(Window window)
    {
        return VisibleControls<TextBlock>(window).Select(text => text.Text);
    }

    private static IEnumerable<T> VisibleControls<T>(Window window) where T : Control
    {
        return window.GetVisualDescendants().OfType<T>().Where(control => control.IsEffectivelyVisible);
    }

    /// <summary>Provides deterministic responses and verifies that credentials entered in the UI reach the API.</summary>
    private sealed class AuthFlowHandler(bool failFirstLogin = false) : HttpMessageHandler
    {
        private bool failNextLogin = failFirstLogin;

        public List<string> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            await Task.Yield();
            var route = $"{request.Method} {request.RequestUri!.AbsolutePath}";
            Requests.Add(route);
            switch (route)
            {
                case "POST /api/auth/register":
                    using (var body = await ReadBodyAsync(request, cancellationToken))
                    {
                        Assert.Equal(TestName, body.RootElement.GetProperty("name").GetString());
                        AssertCredentials(body.RootElement);
                    }
                    return Json(HttpStatusCode.Created, $$"""{"id":"{{TestId}}"}""");
                case "POST /api/auth/login":
                    using (var body = await ReadBodyAsync(request, cancellationToken))
                        AssertCredentials(body.RootElement);
                    if (failNextLogin)
                    {
                        failNextLogin = false;
                        return Json(HttpStatusCode.ServiceUnavailable, """{"error":"service_unavailable"}""");
                    }
                    return Json(HttpStatusCode.OK, """{"access_token":"sample-access","refresh_token":"sample-refresh"}""");
                case "GET /api/auth/me":
                    Assert.Equal("Bearer sample-access", request.Headers.Authorization?.ToString());
                    return Json(HttpStatusCode.OK,
                        $$"""{"id":"{{TestId}}","email":"{{TestEmail}}","name":"{{TestName}}","role":"{{TestRole}}"}""");
                case "POST /api/auth/logout":
                    using (var body = await ReadBodyAsync(request, cancellationToken))
                        Assert.Equal("sample-refresh", body.RootElement.GetProperty("refresh_token").GetString());
                    return Json(HttpStatusCode.OK, """{"success":true}""");
                default:
                    throw new InvalidOperationException($"Unexpected auth request: {route}");
            }
        }

        private static async Task<JsonDocument> ReadBodyAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            using var stream = await request.Content!.ReadAsStreamAsync(cancellationToken);
            return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        }

        private static void AssertCredentials(JsonElement body)
        {
            Assert.Equal(TestEmail, body.GetProperty("email").GetString());
            Assert.Equal(TestPassword, body.GetProperty("password").GetString());
        }

        private static HttpResponseMessage Json(HttpStatusCode status, string body)
        {
            return new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }
}
