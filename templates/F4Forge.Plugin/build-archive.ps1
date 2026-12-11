#Requires -Version 5.1
<#
.SYNOPSIS
Builds the plugin and writes a ready-to-install ZIP to dist/.
.PARAMETER RestoreSource
Optional local or remote NuGet source for the SDK package.
#>
[CmdletBinding()]
param(
    [string]$RestoreSource
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$projects = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.csproj' -File)
if ($projects.Count -ne 1) {
    throw 'Expected exactly one plugin project next to build-archive.ps1.'
}
$projectPath = $projects[0].FullName
$metadataJson = & dotnet msbuild $projectPath -nologo -p:Configuration=Release '-getProperty:AssemblyName,Version'
if ($LASTEXITCODE -ne 0) {
    throw "Could not read plugin metadata (exit code ${LASTEXITCODE}): $($metadataJson -join ' ')"
}

$metadata = ($metadataJson | Out-String | ConvertFrom-Json).Properties
$pluginName = $metadata.AssemblyName
$version = $metadata.Version
if ($pluginName -notmatch '^[\p{L}\p{M}\p{N}_][\p{L}\p{M}\p{N}_. -]*$' -or
    $pluginName.EndsWith('.') -or $pluginName.EndsWith(' ') -or
    $version -notmatch '^[0-9][0-9A-Za-z.+-]*$') {
    throw 'The assembly name and version must be safe to use in archive paths.'
}

$distDirectory = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Path $distDirectory -Force | Out-Null
$archivePath = Join-Path $distDirectory "$pluginName-$version.zip"
$temporaryArchive = Join-Path $distDirectory "$([guid]::NewGuid().ToString('N')).zip"
$publishDirectory = Join-Path ([IO.Path]::GetTempPath()) "f4forge-plugin-$([guid]::NewGuid().ToString('N'))"

try {
    $publishArguments = @(
        'publish', $projectPath, '-c', 'Release', '-o', $publishDirectory,
        '-p:GenerateDependencyFile=false', '-p:DebugType=none', '-p:GenerateDocumentationFile=false'
    )
    if ($RestoreSource) {
        $publishArguments += @('--source', $RestoreSource)
    }

    & dotnet @publishArguments
    if ($LASTEXITCODE -ne 0) {
        throw "Plugin build failed with exit code $LASTEXITCODE."
    }

    $dllName = "$pluginName.dll"
    $dllPath = Join-Path $publishDirectory $dllName
    if (-not (Test-Path -LiteralPath $dllPath -PathType Leaf)) {
        throw "Build output is missing: $dllPath"
    }

    $extraOutputs = @(Get-ChildItem -LiteralPath $publishDirectory -Force |
        Where-Object { $_.Name -ne $dllName })
    if ($extraOutputs.Count -ne 0) {
        throw "A single-DLL archive cannot include extra runtime files: $($extraOutputs.Name -join ', ')."
    }

    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::Open($temporaryArchive, [IO.Compression.ZipArchiveMode]::Create)
    try {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $archive,
            $dllPath,
            "F4ForgeNet/$pluginName/$dllName",
            [IO.Compression.CompressionLevel]::Optimal
        ) | Out-Null
    }
    finally {
        $archive.Dispose()
    }

    # Keep the previous package until the replacement ZIP is complete.
    Move-Item -LiteralPath $temporaryArchive -Destination $archivePath -Force
    Write-Host "Archive created: $archivePath"
}
finally {
    if (Test-Path -LiteralPath $temporaryArchive -PathType Leaf) {
        Remove-Item -LiteralPath $temporaryArchive
    }
    if (Test-Path -LiteralPath $publishDirectory -PathType Container) {
        Remove-Item -LiteralPath $publishDirectory -Recurse
    }
}
