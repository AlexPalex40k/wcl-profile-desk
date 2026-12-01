using System.Net.Mail;
using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Authentication;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Shares credential fields, email validation, and localized feedback across authentication forms.</summary>
public abstract partial class AuthFormViewModel : ObservableObject, IDisposable
{
    private const int MaxEmailAddressLength = 254;

    private Func<UiText, string>? errorText;

    protected AuthFormViewModel(UiPreferences preferences)
    {
        Preferences = preferences;
        Preferences.PropertyChanged += OnPreferencesChanged;
    }

    public UiPreferences Preferences { get; }
    public int EmailLengthLimit => MaxEmailAddressLength;
    public bool HasError => errorText is not null;
    public string? Error => errorText?.Invoke(Preferences.Text);

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    protected bool TryGetEmail(out string address)
    {
        address = Email.Trim();
        if (address.Length <= MaxEmailAddressLength &&
            MailAddress.TryCreate(address, out var parsed) &&
            string.Equals(parsed.Address, address, StringComparison.Ordinal))
        {
            return true;
        }

        ShowError(text => text.InvalidEmail);
        return false;
    }

    protected void ShowFailure(AuthFailure failure)
    {
        ShowError(text => text.ForFailure(failure));
    }

    protected void ShowError(Func<UiText, string>? message)
    {
        errorText = message;
        OnPropertyChanged(nameof(Error));
        OnPropertyChanged(nameof(HasError));
    }

    private void OnPreferencesChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(UiPreferences.Text))
        {
            OnPropertyChanged(nameof(Error));
        }
    }

    public void Dispose()
    {
        Preferences.PropertyChanged -= OnPreferencesChanged;
        Password = string.Empty;
    }
}
