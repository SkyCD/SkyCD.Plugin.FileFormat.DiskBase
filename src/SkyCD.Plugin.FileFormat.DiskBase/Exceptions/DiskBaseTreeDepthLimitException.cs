namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseTreeDepthLimitException()
    : DiskBaseFormatException("the tree exceeds the supported depth.");
