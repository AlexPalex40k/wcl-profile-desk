using CommunityToolkit.Mvvm.ComponentModel;

namespace ProfileDesk.Authentication;

public sealed class AuthSession : ObservableObject
{
    internal AuthTokens? Tokens { get; private set; }
    public UserProfile? User { get; private set; }
    public bool IsAuthenticated => User is not null;
    public bool IsDemoProfile { get; private set; }

    internal void Start(AuthTokens tokens, UserProfile user, string requestedEmail)
    {
        Tokens = tokens;
        User = user;
        IsDemoProfile = !string.Equals(user.Email, requestedEmail, StringComparison.OrdinalIgnoreCase);
        NotifyStateChanged();
    }

    internal void Clear()
    {
        Tokens = null;
        User = null;
        IsDemoProfile = false;
        NotifyStateChanged();
    }

    private void NotifyStateChanged()
    {
        OnPropertyChanged(nameof(User));
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(IsDemoProfile));
    }
}
