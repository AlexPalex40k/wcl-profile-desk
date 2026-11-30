using ProfileDesk.Presentation;

namespace ProfileDesk.Contracts;

/// <summary>Represents a view model that can be displayed as a section of the main window.</summary>
public interface ISectionViewModel
{
    /// <summary>Gets the shared UI preferences used by the section and its navigation title.</summary>
    UiPreferences Preferences { get; }
}
