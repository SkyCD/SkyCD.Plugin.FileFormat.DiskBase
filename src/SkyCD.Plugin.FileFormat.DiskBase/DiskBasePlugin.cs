using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.Plugin.FileFormat.DiskBase.Parsing;

using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace SkyCD.Plugin.FileFormat.DiskBase;

public sealed class DiskBasePlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    internal int CodePage { get; init; } = 1252;

    public DiskBasePlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(DiskBasePlugin).Assembly,
            "SkyCD.Plugin.FileFormat.DiskBase.Translations."));
    }

    public FileFormatDescriptor SupportedFormat => new(
        "diskbase-qdr", "DiskBase catalog (*.qdr)", [".qdr"], ["application/x-diskbase-qdr"], true, false);

    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead || !stream.CanSeek ||
            (fileName is not null && !fileName.EndsWith(".qdr", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        var position = stream.Position;
        try
        {
            DiskBaseReader.ValidateHeader(stream);
            return true;
        }
        catch (Exception exception) when (exception is IOException or ArgumentException)
        {
            return false;
        }
        finally
        {
            stream.Position = position;
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, cancellationToken), cancellationToken);
    }

    private async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(string sourcePath,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var records = await Task.Run(() =>
        {
            using var source = File.OpenRead(sourcePath);
            return DiskBaseReader.Read(source, CodePage, cancellationToken);
        }, cancellationToken);

        foreach (var record in records)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return record;
        }

    }
}
