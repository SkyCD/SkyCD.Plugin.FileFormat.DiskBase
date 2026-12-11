namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseMissingSignatureException()
    : DiskBaseFormatException("the QuickDir signature is missing.");
