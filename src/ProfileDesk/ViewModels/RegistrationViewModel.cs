using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProfileDesk.Authentication;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Validates registration details and allows an automatic sign-in failure to be retried without creating another account.</summary>
public sealed partial class RegistrationViewModel(UiPreferences preferences, AuthService auth)
    : AuthFormViewModel(preferences)
{
    private string? registeredEmail;

    public event EventHandler? CloseRequested;

    [ObservableProperty] private string name = string.Empty;
    [ObservableProperty] private bool accountCreated;

    [RelayCommand]
    private async Task SubmitAsync(CancellationToken cancellationToken)
    {
        if (IsBusy)
        {
            return;
        }

        ShowError(null);
        var address = registeredEmail;
        if (address is null && !TryGetEmail(out address))
        {
            return;
        }

        var fullName = Name.Trim();
        if (!AccountCreated && fullName.Length is 0 or > 100)
        {
            ShowError(text => text.InvalidName);
            return;
        }
        if (Password.Length < 8)
        {
            ShowError(text => text.InvalidPassword);
            return;
        }

        var signedIn = false;
        IsBusy = true;
        try
        {
            if (!AccountCreated)
            {
                await auth.RegisterAsync(address, fullName, Password, cancellationToken);
                registeredEmail = address;
                AccountCreated = true;
            }

            await auth.SignInAsync(address, Password, cancellationToken);
            signedIn = true;
        }
        catch (AuthException exception)
        {
            var failure = exception.Failure;
            if (AccountCreated)
            {
                ShowError(text => text.RegistrationSignInFailed + " " + text.ForFailure(failure));
            }
            else
            {
                ShowFailure(failure);
            }
        }
        finally
        {
            IsBusy = false;
        }

        if (signedIn)
        {
            Password = string.Empty;
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        if (!IsBusy)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
