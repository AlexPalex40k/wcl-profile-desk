namespace ProfileDesk.Presentation;

/// <summary>Lets the account panel open registration without depending on an Avalonia window.</summary>
public interface IRegistrationDialog
{
    /// <summary>Shows the registration form with the supplied email address and completes when the form closes.</summary>
    Task ShowAsync(string email);
}
