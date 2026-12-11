namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseEmptyDiskNameException()
    : DiskBaseFormatException("an active disk has an empty name.");
