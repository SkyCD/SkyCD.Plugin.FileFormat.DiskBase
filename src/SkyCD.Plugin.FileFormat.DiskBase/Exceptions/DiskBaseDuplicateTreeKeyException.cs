namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseDuplicateTreeKeyException()
    : DiskBaseFormatException("multiple active keys reference the same tree.");
