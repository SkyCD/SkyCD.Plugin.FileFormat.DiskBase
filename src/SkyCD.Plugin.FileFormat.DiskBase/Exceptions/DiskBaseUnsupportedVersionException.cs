using System.Collections.Generic;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.DiskBase.Exceptions;

public sealed class DiskBaseUnsupportedVersionException(int version, int required)
    : DiskBaseFormatException($"database versions 0x{version:X4}/0x{required:X4} are not supported."), IExceptionTranslationArguments
{
    public IReadOnlyList<object> TranslationArguments { get; } = [version, required];
}
