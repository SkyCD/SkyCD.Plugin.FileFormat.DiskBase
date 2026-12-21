using SkyCD.Testing;
using System;
using SkyCD.SDK.Database.Catalog.Items;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.DiskBase.Exceptions;
using SkyCD.Plugin.FileFormat.DiskBase.Parsing;

using SkyCD.SDK.FileFormats.Reading;
using SkyCD.SDK.FileFormats.Writing;
using Xunit;

namespace SkyCD.Plugin.FileFormat.DiskBase.Tests;

public sealed class DiskBaseReaderTests : IDisposable
{
    private readonly DirectoryInfo workspace = Directory.CreateTempSubdirectory("skycd-diskbase-reader-");

    public void Dispose() => workspace.Delete(recursive: true);

    [Fact]
    public async Task DetectionAndReadRejectUnrelatedUnsupportedAndTruncatedData()
    {
        var plugin = new DiskBasePlugin(new RecordingTranslationService());
        var fixture = DiskBaseFixture.Create();
        var unrelated = (byte[])fixture.Bytes.Clone();
        unrelated[0] = 0;
        var unsupported = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(unsupported.AsSpan(18), 0x0500);
        foreach (var bytes in new[] { unrelated, unsupported, fixture.Bytes[..100], fixture.Bytes[..(fixture.TreeOffset + 20)] })
        {
            await Assert.ThrowsAnyAsync<DiskBaseFormatException>(() => ReadAsync(plugin, WriteSource(bytes)));
        }

        Assert.NotEmpty(await ReadAsync(plugin, WriteSource(fixture.Bytes[..^1])));

        using var invalid = new MemoryStream(unrelated);
        Assert.False(plugin.CanHandleContent(invalid, "x.qdr"));
        using var valid = new MemoryStream(fixture.Bytes);
        Assert.False(plugin.CanHandleContent(valid, "x.txt"));
        valid.Position = 17;
        Assert.True(plugin.CanHandleContent(valid));
        Assert.Equal(17, valid.Position);
    }

    [Fact]
    public async Task RejectsCorruptPointersLengthsRecordTypesAndOldTreeLayouts()
    {
        var fixture = DiskBaseFixture.Create();
        var badKey = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(badKey.AsSpan(DiskBaseFixture.KeyOffset + 26), uint.MaxValue);
        var badList = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(badList.AsSpan(fixture.TreeOffset + 9 + 1180 + 4 + 19), uint.MaxValue);
        var badMarker = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(badMarker.AsSpan(fixture.RootListOffset + 4), 0);
        var badType = (byte[])fixture.Bytes.Clone();
        badType[fixture.DescriptionOffset + 8] = 1;
        var oldTree = (byte[])fixture.Bytes.Clone();
        var treeSize = BinaryPrimitives.ReadUInt32LittleEndian(oldTree.AsSpan(fixture.TreeOffset));
        BinaryPrimitives.WriteUInt32LittleEndian(oldTree.AsSpan(fixture.TreeOffset + 4), ~treeSize);
        var badChildren = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteInt16LittleEndian(badChildren.AsSpan(fixture.TreeOffset + 9 + 1180 + 2), 9);
        var duplicateTree = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(duplicateTree.AsSpan(DiskBaseFixture.KeyOffset + 32), (uint)fixture.TreeOffset);
        var badCount = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(badCount.AsSpan(fixture.RootListOffset + 9), int.MaxValue);
        var negativeDirectoryCount = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(negativeDirectoryCount.AsSpan(fixture.TreeOffset + 9 + 1180 + 4 + 23), -1);
        var badDescription = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(badDescription.AsSpan(fixture.TreeOffset + 9 + 1180 + 4), uint.MaxValue);
        var badDate = (byte[])fixture.Bytes.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(badDate.AsSpan(fixture.TreeOffset + 9 + 4), uint.MaxValue);
        var badString = (byte[])fixture.Bytes.Clone();
        badString[fixture.TreeOffset + 9 + 64] = 32;
        foreach (var bytes in new[] { badKey, badList, badMarker, badType, oldTree, badChildren, duplicateTree,
                     badCount, negativeDirectoryCount, badDescription, badDate, badString })
        {
            var error = await Assert.ThrowsAnyAsync<DiskBaseFormatException>(() =>
                ReadAsync(new DiskBasePlugin(new RecordingTranslationService()), WriteSource(bytes)));
            Assert.Contains("DiskBase", error.Message);
        }
    }

    [Fact]
    public async Task CodePageCanBeSelectedAndIsNotAssumedToBeUtf8()
    {
        var fixture = DiskBaseFixture.Create();
        fixture.Bytes[fixture.TreeOffset + 9 + 116 + 1] = 0xE8;
        var path = WriteSource(fixture.Bytes);
        var centralEuropean = await ReadAsync(new DiskBasePlugin(new RecordingTranslationService()) { CodePage = 1250 }, path);
        Assert.Contains(centralEuropean, record => record.Name.StartsWith("č", StringComparison.Ordinal));
        var westernEuropean = await ReadAsync(new DiskBasePlugin(new RecordingTranslationService()), path);
        Assert.Contains(westernEuropean, record => record.Name.StartsWith("è", StringComparison.Ordinal));

        fixture.Bytes[fixture.TreeOffset + 9 + 116 + 1] = 0xFF;
        var error = await Assert.ThrowsAnyAsync<DiskBaseFormatException>(() =>
            ReadAsync(new DiskBasePlugin(new RecordingTranslationService()) { CodePage = 65001 }, WriteSource(fixture.Bytes)));
        Assert.Contains("code page", error.Message);
    }

    [Fact]
    public async Task ExposesOnlyTheReaderRoleAndPropagatesCancellation()
    {
        var path = WriteSource(DiskBaseFixture.Create().Bytes);
        var plugin = new DiskBasePlugin(new RecordingTranslationService());
        Assert.IsAssignableFrom<IFileReaderCapability>(plugin);
        Assert.IsNotAssignableFrom<IFileWriterCapability>(plugin);
        Assert.Equal("diskbase-qdr", plugin.SupportedFormat.FormatId);
        Assert.True(plugin.SupportedFormat.CanRead);
        Assert.False(plugin.SupportedFormat.CanWrite);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => ReadAsync(plugin, path, cancellation.Token));
    }

    [Fact]
    public void CancellationDuringTreeImportIsPropagatedByTheParser()
    {
        var fixture = DiskBaseFixture.Create();
        using var cancellation = new CancellationTokenSource();
        using var source = new CancelOnTreeSeekStream(fixture.Bytes, fixture.TreeOffset, cancellation);
        Assert.ThrowsAny<OperationCanceledException>(() => DiskBaseReader.Read(source, 1252, cancellation.Token));
    }

    [Fact]
    public async Task ReadsTypedIdsHierarchyAndDescriptionsInTheOriginalEncounterOrder()
    {
        var fixture = DiskBaseFixture.Create();
        var path = WriteSource(fixture.Bytes);
        var plugin = new DiskBasePlugin(new RecordingTranslationService());
        var records = await ReadAsync(plugin, path);

        Assert.Equal(["café", "A", "Empty", "B", "pack.zip", "Second", "note.txt", "same.txt", "same.txt", "inside.bin", "other.dat"],
            records.Select(record => record.Name));
        Assert.Equal(records.Length, records.Select(record => record.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(records.Select(record => record.Id), (await ReadAsync(plugin, path)).Select(record => record.Id));

        var media = records[0];
        Assert.Equal($"media:diskbase:{fixture.TreeOffset}", media.Id);
        Assert.Equal(CatalogItemKind.Media, media.Kind);
        Assert.Null(media.ParentId);
        Assert.Equal("VOL", media.Properties["DiskBaseVolumeLabel"]);
        Assert.Equal(@"C:\source", media.Properties["DiskBaseSourcePath"]);
        Assert.Equal("2021-02-03T04:05:06", media.Properties["DiskBaseScanDate"]);
        var folder = records[1];
        Assert.Equal(CatalogItemKind.Folder, folder.Kind);
        Assert.Equal(media.Id, folder.ParentId);
        Assert.Equal(folder.Id, records[2].ParentId);
        Assert.Equal("résumé", folder.Properties["Description"]);
        Assert.True(Assert.IsType<bool>(records[4].Properties["DiskBaseArchive"]));

        var note = records[6];
        Assert.Equal($"file:diskbase:{fixture.TreeOffset + 1189}:{fixture.RootListOffset + 13}", note.Id);
        Assert.Equal(CatalogItemKind.File, note.Kind);
        Assert.Equal(media.Id, note.ParentId);
        Assert.Equal((long)uint.MaxValue, note.Size);
        Assert.Equal("résumé", note.Properties["Description"]);
        Assert.Equal("2021-02-03T04:05:06", note.Properties["DateModified"]);
        Assert.Equal(folder.Id, records[7].ParentId);
        Assert.Equal(records[3].Id, records[8].ParentId);
        Assert.Equal(records[4].Id, records[9].ParentId);
        Assert.Equal(records[5].Id, records[10].ParentId);
    }

    [Fact]
    public async Task SourceFileIsClosedBeforeTheFirstRecordIsConsumed()
    {
        var path = WriteSource(DiskBaseFixture.Create().Bytes);
        using var catalog = new InMemoryCatalogRepository();
        await new DiskBasePlugin(new RecordingTranslationService()).ReadAsync(path, catalog);
        await using var entries = catalog.Items.GetAll().GetAsyncEnumerator();
        Assert.True(await entries.MoveNextAsync());

        using var exclusive = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
        Assert.True(exclusive.Length > 0);
    }

    private string WriteSource(byte[] bytes)
    {
        var path = Path.Combine(workspace.FullName, Guid.NewGuid().ToString("N") + ".qdr");
        File.WriteAllBytes(path, bytes);
        return path;
    }

    private static async Task<CatalogItem[]> ReadAsync(IFileReaderCapability plugin, string path,
        CancellationToken cancellationToken = default)
    {
        using var catalog = new InMemoryCatalogRepository();
        await plugin.ReadAsync(path, catalog, cancellationToken: cancellationToken);
        var records = catalog.Items.GetAll();
        var metadata = catalog.Properties;
        var result = await records.ToArrayAsync(cancellationToken);
        Assert.Empty(metadata);
        return result;
    }

    private sealed class CancelOnTreeSeekStream(byte[] bytes, int treeOffset, CancellationTokenSource cancellation) : MemoryStream(bytes)
    {
        public override long Position
        {
            get => base.Position;
            set
            {
                base.Position = value;
                if (value == treeOffset)
                {
                    cancellation.Cancel();
                }
            }
        }
    }
}
