using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ProfileDesk.Contracts;
using ProfileDesk.ViewModels;

namespace ProfileDesk.Presentation;

/// <summary>Creates and owns the Avalonia registration window for the duration of a modal interaction.</summary>
public sealed class RegistrationDialog(Func<Window> getOwner, Func<RegistrationViewModel> createForm)
    : IRegistrationDialog
{
    /// <summary>Opens the modal registration form with the supplied email address prefilled and waits for it to close.</summary>
    public async Task ShowAsync(string email)
    {
        using var form = createForm();
        form.Email = email;

        var window = (Window)AvaloniaXamlLoader.Load(
            new Uri("avares://ProfileDesk/Views/RegistrationView.axaml"));
        window.DataContext = form;

        form.CloseRequested += (_, _) => window.Close();
        window.Closing += (_, args) => args.Cancel = form.IsBusy;
        await window.ShowDialog(getOwner());
    }
}
