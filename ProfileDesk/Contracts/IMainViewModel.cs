using System.ComponentModel;
using ProfileDesk.Presentation;
using ProfileDesk.ViewModels;

namespace ProfileDesk.Contracts;

/// <summary>Exposes the navigation, appearance, and authentication state used by the main window.</summary>
public interface IMainViewModel : INotifyPropertyChanged
{
    /// <summary>Gets the shared language and appearance preferences.</summary>
    UiPreferences Preferences { get; }

    /// <summary>Gets the model used by the authentication panel.</summary>
    AuthViewModel Auth { get; }

    /// <summary>Gets the sections available in the navigation menu.</summary>
    IReadOnlyList<NavigationItem> Sections { get; }

    /// <summary>Gets or sets the section shown in the main window.</summary>
    NavigationItem SelectedSection { get; set; }
}
