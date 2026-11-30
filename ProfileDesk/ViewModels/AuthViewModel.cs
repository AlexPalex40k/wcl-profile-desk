using CommunityToolkit.Mvvm.Input;
using ProfileDesk.Authentication;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Controls the account panel's sign-in, sign-out, and registration commands.</summary>
public sealed partial class AuthViewModel(
    UiPreferences preferences, AuthService auth, AuthSession session, IRegistrationDialog registration)
    : AuthFormViewModel(preferences)
{
    public AuthSession Session { get; } = session;

    [RelayCommand]
    private async Task OpenRegistrationAsync()
    {
        if (IsBusy || Session.IsAuthenticated)
        {
            return;
        }

        ShowError(null);
        await registration.ShowAsync(Email.Trim());
        if (Session.IsAuthenticated)
        {
            Password = string.Empty;
        }
    }

    [RelayCommand]
    private async Task SignInAsync(CancellationToken cancellationToken)
    {
        if (IsBusy || Session.IsAuthenticated)
        {
            return;
        }

        ShowError(null);
        if (!TryGetEmail(out var address))
        {
            return;
        }
        if (string.IsNullOrEmpty(Password))
        {
            ShowError(text => text.PasswordRequired);
            return;
        }

        IsBusy = true;
        try
        {
            await auth.SignInAsync(address, Password, cancellationToken);
            Password = string.Empty;
        }
        catch (AuthException exception)
        {
            ShowFailure(exception.Failure);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SignOutAsync(CancellationToken cancellationToken)
    {
        if (IsBusy || !Session.IsAuthenticated)
        {
            return;
        }

        ShowError(null);
        IsBusy = true;
        try
        {
            await auth.SignOutAsync(cancellationToken);
        }
        catch (AuthException)
        {
            ShowError(text => text.LogoutNotRevoked);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
