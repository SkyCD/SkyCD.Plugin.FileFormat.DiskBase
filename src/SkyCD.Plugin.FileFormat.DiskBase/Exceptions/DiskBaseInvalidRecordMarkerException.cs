namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseInvalidRecordMarkerException()
    : DiskBaseFormatException("a record has an invalid type, version, size, or length marker.");
