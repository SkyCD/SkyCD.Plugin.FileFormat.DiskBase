[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.DiskBase?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.DiskBase?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# DiskBase

This plugin lets SkyCD open catalogs saved by [DiskBase](https://sourceforge.net/projects/diskbase/),
a program for [Windows](https://www.microsoft.com/en-us/windows) that keeps a list of the folders and
files on every CD, DVD or drive you have recorded, so you can search that list later without putting
the disc in the drive. With the plugin installed, a DiskBase catalog file (`.qdr`) opens in SkyCD as an
ordinary catalog: you can step through the discs, folders and files it recorded, search for a name, and
read the notes, sizes and dates DiskBase stored. Importing is read-only: SkyCD never changes the
original file and cannot save this catalog format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "DiskBase" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.DiskBase.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, and the text-encoding libraries `SkyCD.Text.Encodings.dll` and
   `UtfUnknown.dll`) into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK assembly,
   because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists every
released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **DiskBase catalog (\*.qdr)** or
**All supported files**, and pick a catalog file, for example `my-discs.qdr`. SkyCD loads it as a
catalog, and the details DiskBase stored appear on Properties (`Alt+Enter`). The plugin adds no
settings page and no window of its own.

## What this plugin supports

Imported from each DiskBase catalog:

- **Discs**: every disc the catalog holds becomes its own top level entry, named as you named it in
  DiskBase, for example `Backups 2003`.
- **Folders**: the folder tree under each disc, nested as recorded, so a file recorded inside
  `Photos\2003\Holiday` sits under three folder levels you can step through.
- **Files**: one entry per recorded file, with the name and size DiskBase stored. A file name recorded
  in two folders appears under both, because the names came from different places.
- **Descriptions**: the note text DiskBase kept for a disc, folder or file, carried as `Description`.
- **Details on every disc and folder** on Properties (`Alt+Enter`): `DateModified` when the catalog
  holds a readable date, `DiskBaseAttributes` with the attribute number as recorded, `DiskBaseArchive`
  saying whether the entry carries the archive flag, `DiskBaseFilesInFolder` with the number of files
  recorded directly inside, and `DiskBaseFolderFilesBytes` with their combined size.
- **Disc details** beyond that: the volume label in `DiskBaseVolumeLabel`, where it came from in
  `DiskBaseSourcePath` and `DiskBaseOriginalDrive`, the scan date in `DiskBaseScanDate`, capacity and
  free space in `DiskBaseCapacityBytes` and `DiskBaseFreeBytes`, recorded totals in
  `DiskBasePhysicalBytes`, `DiskBaseArchiveBytes` and `DiskBaseDataBytes`, the counts in
  `DiskBaseDirectoryCount`, `DiskBaseFileCount`, `DiskBaseArchiveCount`, `DiskBaseArchiveDirectoryCount`
  and `DiskBaseArchiveFileCount`, the file system and its flags in `DiskBaseFileSystem` and
  `DiskBaseFileSystemFlags`, and the disk geometry in `DiskBaseSectorsPerCluster`,
  `DiskBaseBytesPerSector`, `DiskBaseFreeClusters` and `DiskBaseTotalClusters`. Sizes are byte counts,
  and the character set the catalog was read with is kept as `DiskBaseCodePage`.

## Not supported

- **Saving back**: SkyCD cannot write or export this format. The catalog you opened is only read.
- **Other file types**: the plugin reads only DiskBase catalog files with the `.qdr` extension, so no
  other file is offered for opening through it.
- **Other catalog layouts**: a catalog whose stored version number or table layout differs from the one
  the plugin reads is refused with an error message instead of importing part of it.
- **Entries marked as removed**: discs and saved entries the catalog flags as deleted are left out, and
  an entry whose recorded name is empty stops the import rather than appearing as a blank row.
- **Text in other character sets**: names are decoded as the Western European character set
  (code page 1252, `windows-1252`). A catalog holding letters outside it reports that the text could not
  be decoded, and there is no setting to pick another character set.
- **Size limits**: a catalog with more than 1,000,000 entries, folders nested deeper than 512 levels,
  or a description longer than 65,000 bytes stops with an error, for example "The DiskBase catalog
  contains too many entries."
- **Broken records**: a record with a wrong length marker, an impossible file count, a reference
  outside the catalog data, two keys pointing at the same disc, or an invalid date produces an error
  message and no catalog at all.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.DiskBase/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK` and `SkyCD.Text.Encodings` packages, so no SkyCD checkout
  is needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.DiskBase/SkyCD.Plugin.FileFormat.DiskBase.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.DiskBase.Tests/SkyCD.Plugin.FileFormat.DiskBase.Tests.csproj -c Release

  The tests assemble their own synthetic `.qdr` catalogs in memory, so running them needs no DiskBase
  installation.

Licensed under [MIT](LICENSE). Bundled dependencies retain their own licenses.
