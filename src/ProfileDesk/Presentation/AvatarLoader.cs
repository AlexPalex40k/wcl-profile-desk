using Avalonia.Media.Imaging;

namespace ProfileDesk.Presentation;

public sealed class AvatarLoader : IDisposable
{
    private readonly HttpClient http = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(7),
        MaxResponseContentBufferSize = 1024 * 1024
    };

    public async Task<Bitmap?> LoadAsync(Uri uri, CancellationToken cancellationToken)
    {
        if (uri.Scheme != Uri.UriSchemeHttps || uri.Host != "avatar.vercel.sh")
            return null;

        try
        {
            var bytes = await http.GetByteArrayAsync(uri, cancellationToken).ConfigureAwait(false);
            using var image = new MemoryStream(bytes);
            return Bitmap.DecodeToWidth(image, 144);
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException
                                              or IOException or ArgumentException or InvalidOperationException)
        {
            return null;
        }
    }

    public void Dispose() => http.Dispose();
}
