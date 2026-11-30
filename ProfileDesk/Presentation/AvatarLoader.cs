using Avalonia.Media.Imaging;

namespace ProfileDesk.Presentation;

/// <summary>Downloads and decodes profile avatars from the demo API's avatar provider.</summary>
public sealed class AvatarLoader : IDisposable
{
    private const int MaxAvatarDownloadBytes = 1024 * 1024;
    private const int AvatarDecodeWidthPixels = 144;
    private static readonly TimeSpan AvatarRequestTimeout = TimeSpan.FromSeconds(7);

    private readonly HttpClient http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = AvatarRequestTimeout,
        MaxResponseContentBufferSize = MaxAvatarDownloadBytes
    };

    /// <summary>Loads an avatar as a bitmap or returns <see langword="null"/> when a placeholder should be used.</summary>
    public async Task<Bitmap?> LoadAsync(Uri uri, CancellationToken cancellationToken)
    {
        if (uri.Scheme != Uri.UriSchemeHttps || uri.Host != "avatar.vercel.sh")
        {
            return null;
        }

        try
        {
            var bytes = await http.GetByteArrayAsync(uri, cancellationToken).ConfigureAwait(false);
            using var image = new MemoryStream(bytes);

            return Bitmap.DecodeToWidth(image, AvatarDecodeWidthPixels);
        }
        catch (Exception exception) when (exception is HttpRequestException or
        OperationCanceledException or
        IOException or
        ArgumentException or
        InvalidOperationException)
        {
            return null;
        }
    }

    public void Dispose()
    {
        http.Dispose();
    }
}
