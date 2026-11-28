using Xunit;

namespace ProfileDesk.Tests;

public sealed class ProjectSetupTests
{
    [Fact]
    public void DesktopAssemblyContainsCompiledMainView()
    {
        var assets = typeof(App).Assembly.GetManifestResourceNames();
        Assert.Contains("!AvaloniaResources", assets);
    }
}
