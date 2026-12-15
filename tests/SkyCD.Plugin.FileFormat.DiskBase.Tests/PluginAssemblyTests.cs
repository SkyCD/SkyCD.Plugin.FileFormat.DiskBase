using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.FileFormat.DiskBase.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesReaderCapabilityWithRegistryConstructor()
    {
        var constructor = Assert.Single(typeof(DiskBasePlugin).GetConstructors());
        var parameter = Assert.Single(constructor.GetParameters());
        Assert.Equal(typeof(ITranslationService), parameter.ParameterType);

        var capability = constructor.Invoke([new RecordingTranslationService()]);
        Assert.IsAssignableFrom<IFileReader>(capability);
        Assert.IsAssignableFrom<IContentAwareFileFormatCapability>(capability);
    }
}
