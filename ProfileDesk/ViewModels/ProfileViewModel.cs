using System.ComponentModel;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using ProfileDesk.Authentication;
using ProfileDesk.Contracts;
using ProfileDesk.Presentation;

namespace ProfileDesk.ViewModels;

/// <summary>Provides the signed-in profile and keeps its avatar in sync with session changes.</summary>
public sealed partial class ProfileViewModel : ObservableObject, ISectionViewModel, IDisposable
{
    private readonly AvatarLoader avatarLoader;
    private CancellationTokenSource? avatarRequest;

    /// <summary>Creates the profile page and subscribes to changes in the current user.</summary>
    public ProfileViewModel(UiPreferences preferences, AuthSession session, AvatarLoader avatarLoader)
    {
        Preferences = preferences;
        Session = session;
        this.avatarLoader = avatarLoader;

        session.PropertyChanged += OnSessionChanged;
    }

    public UiPreferences Preferences { get; }
    public AuthSession Session { get; }

    [ObservableProperty]
    private Bitmap? avatar;

    private void OnSessionChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(AuthSession.User))
        {
            _ = UpdateAvatarAsync(Session.User?.Avatar);
        }
    }

    private async Task UpdateAvatarAsync(Uri? uri)
    {
        avatarRequest?.Cancel();
        SetAvatar(null);
        if (uri is null)
        {
            return;
        }

        using var request = new CancellationTokenSource();
        avatarRequest = request;
        try
        {
            var bitmap = await avatarLoader.LoadAsync(uri, request.Token);
            if (request.IsCancellationRequested)
            {
                bitmap?.Dispose();
            }
            else
            {
                SetAvatar(bitmap);
            }
        }
        finally
        {
            if (ReferenceEquals(avatarRequest, request))
            {
                avatarRequest = null;
            }
        }
    }

    private void SetAvatar(Bitmap? bitmap)
    {
        var previous = Avatar;
        Avatar = bitmap;
        previous?.Dispose();
    }

    public void Dispose()
    {
        Session.PropertyChanged -= OnSessionChanged;
        avatarRequest?.Cancel();
        SetAvatar(null);
    }
}
