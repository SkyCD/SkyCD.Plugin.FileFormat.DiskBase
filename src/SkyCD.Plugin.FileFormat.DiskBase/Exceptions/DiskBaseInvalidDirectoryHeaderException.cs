namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseInvalidDirectoryHeaderException()
    : DiskBaseFormatException("a directory count or record version is invalid.");
