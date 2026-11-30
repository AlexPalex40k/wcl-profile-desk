namespace ProfileDesk.Models;

/// <summary>Represents the identity and display details returned by the current-user endpoint.</summary>
public sealed record UserProfile(string Id, string Email, string Name, string Role, Uri? Avatar);
