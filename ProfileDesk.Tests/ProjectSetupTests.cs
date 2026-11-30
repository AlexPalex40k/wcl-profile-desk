using Xunit;

namespace ProfileDesk.Tests;

/// <summary>Checks that the desktop project packages the resources needed at startup.</summary>
public sealed class ProjectSetupTests
{
    /// <summary>Checks that the desktop assembly includes the Avalonia resource manifest for compiled XAML.</summary>
    [Fact]
    public void DesktopAssemblyContainsCompiledMainView()
    {
        var assets = typeof(App).Assembly.GetManifestResourceNames();
        Assert.Contains("!AvaloniaResources", assets);
    }
}
