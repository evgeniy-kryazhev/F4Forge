param([string] $ReleaseTag)

$ErrorActionPreference = 'Stop'
$project = 'sdk/src/F4Forge.Net.csproj'
$version = dotnet msbuild $project -nologo -getProperty:PackageVersion -p:Configuration=Release
if ($LASTEXITCODE -ne 0) {
    throw 'Could not read the SDK package version.'
}
if ($ReleaseTag -and $ReleaseTag -cne "v$version") {
    throw "Release tag '$ReleaseTag' must match the SDK version 'v$version'."
}

$hostDll = Get-Item -LiteralPath 'build/dist/F4Forge.dll'
$native = $hostDll.VersionInfo
$hostVersion = "$($native.FileMajorPart).$($native.FileMinorPart).$($native.FileBuildPart)"
if ($hostVersion -ne ($version -split '-', 2)[0]) {
    throw "Host version '$hostVersion' does not match SDK version '$version'."
}

$output = 'build/release'
dotnet pack $project -c Release --no-build -p:F4ForgeBindingsReady=true --output $output
if ($LASTEXITCODE -ne 0) {
    throw 'Packing the SDK failed.'
}

# Mod managers install the archive relative to Fallout 4's Data directory.
$zipPath = Join-Path $output "F4Forge-$version.zip"
$stream = [IO.File]::Create($zipPath)
try {
    $archive = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $archive, $hostDll.FullName, 'F4SE/Plugins/F4Forge.dll')
    }
    finally {
        $archive.Dispose()
    }
}
finally {
    $stream.Dispose()
}

if ($env:GITHUB_OUTPUT) {
    Add-Content -LiteralPath $env:GITHUB_OUTPUT -Value "version=$version" -Encoding utf8
}
