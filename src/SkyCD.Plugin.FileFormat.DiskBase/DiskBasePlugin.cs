using SkyCD.Plugin.FileFormat.DiskBase.Parsing;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.SDK.Localization;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace SkyCD.Plugin.FileFormat.DiskBase;

public sealed class DiskBasePlugin : IFileReader, IContentAwareFileFormatCapability
{
    private readonly int codePage;

    public DiskBasePlugin() : this(1252)
    {
    }

    public DiskBasePlugin(ITranslationRegistry registry) : this()
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(DiskBasePlugin).Assembly,
            "SkyCD.Plugin.FileFormat.DiskBase.Translations."));
    }

    public DiskBasePlugin(int codePage)
    {
        this.codePage = codePage;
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

    public FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default)
        => new(ReadRecordsAsync(sourcePath, cancellationToken), ReadOnlyDictionary<string, object?>.Empty);

    private async IAsyncEnumerable<CatalogRecord> ReadRecordsAsync(string sourcePath,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var records = await Task.Run(() =>
        {
            using var source = File.OpenRead(sourcePath);
            return DiskBaseReader.Read(source, codePage, cancellationToken);
        }, cancellationToken);

        foreach (var record in records)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return record;
        }

    }
}
