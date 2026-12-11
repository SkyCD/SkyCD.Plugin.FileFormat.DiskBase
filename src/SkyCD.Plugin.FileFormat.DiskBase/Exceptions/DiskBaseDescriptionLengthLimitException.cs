namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseDescriptionLengthLimitException()
    : DiskBaseFormatException("a description exceeds 65000 bytes.");
