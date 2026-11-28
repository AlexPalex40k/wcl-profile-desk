using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ProfileDesk.ViewModels;

namespace ProfileDesk.Presentation;

public sealed class RegistrationDialog(Func<Window> getOwner, Func<RegistrationViewModel> createForm)
    : IRegistrationDialog
{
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
