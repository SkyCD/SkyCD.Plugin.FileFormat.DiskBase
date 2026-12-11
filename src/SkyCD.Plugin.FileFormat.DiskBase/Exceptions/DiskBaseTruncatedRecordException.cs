namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseTruncatedRecordException()
    : DiskBaseFormatException("a record is truncated.");
