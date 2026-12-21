using SkyCD.SDK.Localization;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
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
        Assert.IsAssignableFrom<IFileReaderCapability>(capability);
        Assert.IsAssignableFrom<IContentAwareFileFormatCapability>(capability);
    }
}
