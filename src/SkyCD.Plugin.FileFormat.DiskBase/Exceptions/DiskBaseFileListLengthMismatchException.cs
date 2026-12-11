namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseFileListLengthMismatchException()
    : DiskBaseFormatException("the file-list length does not match its records.");
