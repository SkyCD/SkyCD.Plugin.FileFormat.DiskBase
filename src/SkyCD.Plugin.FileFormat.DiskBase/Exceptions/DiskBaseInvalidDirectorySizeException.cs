namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseInvalidDirectorySizeException()
    : DiskBaseFormatException("a directory file count or total size is invalid.");
