using System.IO;

namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public abstract class DiskBaseFormatException(string reason) : IOException($"Invalid or unsupported DiskBase QDR database: {reason}");
