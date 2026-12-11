namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseTextDecodeException(int codePage)
    : DiskBaseFormatException($"text cannot be decoded using code page {codePage}.");
