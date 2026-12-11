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
        var registry = new RecordingTranslationRegistry();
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
        var registry = new RecordingTranslationRegistry();
        _ = new DiskBasePlugin(registry);

        var catalog = Assert.IsType<EmbeddedTranslationCatalog>(registry.Catalog);
        var yaml = Assert.IsType<string>(catalog.GetCatalog(culture));
        Assert.Contains("0x{0:X4}", yaml);
        Assert.Contains("0x{1:X4}", yaml);
        Assert.Contains("{0}.", yaml);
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

    [Fact]
    public void FormattingArgumentsPreserveNumericVersionAndCodePageValues()
    {
        Assert.Equal(new object[] { 0x100, 0x101 },
            ExceptionTranslationKey.GetArguments(new DiskBaseUnsupportedVersionException(0x100, 0x101)));
        Assert.Equal(1252,
            Assert.IsType<int>(Assert.Single(ExceptionTranslationKey.GetArguments(new DiskBaseTextDecodeException(1252)))));
    }
}
