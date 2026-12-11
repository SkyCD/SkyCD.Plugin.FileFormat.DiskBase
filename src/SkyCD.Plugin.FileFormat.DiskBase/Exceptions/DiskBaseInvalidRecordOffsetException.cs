namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseInvalidRecordOffsetException()
    : DiskBaseFormatException("a record offset is outside the data area.");
