namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseIncompleteHeaderException()
    : DiskBaseFormatException("the header or key table is truncated, or the stream is not seekable.");
