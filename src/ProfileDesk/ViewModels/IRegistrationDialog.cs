namespace ProfileDesk.ViewModels;

public interface IRegistrationDialog
{
    Task ShowAsync(string email);
}
