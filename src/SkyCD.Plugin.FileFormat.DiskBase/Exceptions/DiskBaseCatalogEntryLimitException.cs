namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseCatalogEntryLimitException()
    : DiskBaseFormatException("the catalog contains too many entries.");
