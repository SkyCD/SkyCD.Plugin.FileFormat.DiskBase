using System.Linq;
using System.Text.Json;
using SkyCD.Plugin.FileFormat.DiskBase.Exceptions;
using SkyCD.SDK.Localization;
using Xunit;

namespace SkyCD.Plugin.FileFormat.DiskBase.Tests;

public sealed class ExceptionCatalogTests
{
    [Fact]
    public void CapabilityRegistersEnglishAndLithuanianExceptionCatalogs()
    {
        var registry = new RecordingRegistry();
        _ = new DiskBasePlugin(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        Assert.Equivalent(new[] { "en", "lt" }, catalog.GetSupportedCultures());
        Assert.Contains("disk_base_format_exception:", catalog.GetCatalog("en"));
        Assert.Contains("duomenų bazė netinkama", catalog.GetCatalog("lt"));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("lt")]
    public void CatalogCoversEveryConcreteReaderException(string culture)
    {
        var registry = new RecordingRegistry();
        _ = new DiskBasePlugin(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        var baseType = typeof(DiskBaseFormatException);
        var exceptionTypes = baseType.Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.IsSubclassOf(baseType)).ToArray();
        Assert.NotEmpty(exceptionTypes);
        Assert.All(exceptionTypes, exceptionType =>
        {
            var key = JsonNamingPolicy.SnakeCaseLower.ConvertName(exceptionType.Name);
            Assert.Contains($"            {key}: \"", yaml);
        });
    }

    private sealed class RecordingRegistry : ITranslationRegistry
    {
        public EmbeddedTranslationCatalog? Catalog { get; private set; }

        public void RegisterCatalog(EmbeddedTranslationCatalog catalog) => Catalog = catalog;
    }
}
