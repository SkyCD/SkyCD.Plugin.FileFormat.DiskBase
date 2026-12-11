namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseTreeLengthMismatchException()
    : DiskBaseFormatException("the tree length does not match its directory records.");
