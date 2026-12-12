#Requires -Version 5.1
<#
.SYNOPSIS
Runs the F4Forge in-game tests in Fallout 4 and reports results and coverage.
.DESCRIPTION
Builds F4Forge and the test plugin, deploys them, writes run.json, starts the game through
F4SE and waits for the test plugin to finish. If the game crashes or hangs, the running test is
recorded as crashed or timed out, the newest Buffout 4 crash log is copied, and the game starts
again; tests that already have a result are not repeated. The run ends with summary.json and
summary.md in build/game-tests/<RunId>/.

Exit codes: 0 when no test failed, crashed or timed out; 1 when a test did; 2 when the run
could not finish.
.EXAMPLE
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4'
.EXAMPLE
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -Filter 'Actors.*','Inventory.*' -SkipNativeBuild
.EXAMPLE
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -StartCommand 'load F4ForgeTests'
.EXAMPLE
# Mod Organizer 2: deploy into the mod F4Forge-GameTests and launch F4SE through MO2.
./scripts/game-tests.ps1 -ModOrganizerDirectory 'C:\Games\FalloutAEReborn' -Profile 'Default'
.EXAMPLE
# With the game already running with F4FORGE_HOT_RELOAD=1: redeploy and rerun without restarting.
./scripts/game-tests.ps1 -GameDirectory 'D:\Games\Fallout 4' -Attach -SkipNativeBuild
.NOTES
Requires Steam running, F4SE, Address Library and the .NET 10 x64 Runtime in the game. Buffout 4
is recommended so crashes leave a log. Use a dedicated test profile: tests change the world, write
a save named F4ForgeGameTests and quit the game when they finish.
#>
[CmdletBinding()]
param(
    # Fallout 4 installation directory containing Fallout4.exe and f4se_loader.exe.
    # With Mod Organizer 2 it defaults to the game path in ModOrganizer.ini.
    [string]$GameDirectory = $env:F4FORGE_GAME_DIR,

    # Where Data files are deployed. Defaults to the game's Data folder, or with Mod Organizer 2
    # to the folder of the test mod.
    [string]$DataDirectory,

    # Mod Organizer 2 directory containing ModOrganizer.exe. When set, the run deploys into an
    # MO2 mod and launches the game through MO2 so that the profile's mods are loaded.
    [string]$ModOrganizerDirectory = $env:F4FORGE_MO2_DIR,

    # MO2 profile to launch.
    [Alias('Profile')]
    [string]$ModOrganizerProfile = 'Default',

    # MO2 mod that receives the build. It must be enabled above the installed F4Forge mod.
    [string]$ModName = 'F4Forge-GameTests',

    # Title of the MO2 executable that starts F4SE.
    [Alias('Executable')]
    [string]$ModOrganizerExecutable = 'F4SE',

    # Enable the test mod in the profile's modlist.txt when it is missing. MO2 must be closed.
    [switch]$EnableMod,

    # Test name patterns with * wildcards. Empty runs every test.
    [string[]]$Filter = @(),

    # Console command that enters the world from the main menu, for example 'load F4ForgeTests'.
    [string]$StartCommand = 'coc QASmoke',

    # Reuse a run to continue it; tests with a result are skipped.
    [string]$RunId,

    # Restarts allowed after crashes and hangs.
    [ValidateRange(0, 100)]
    [int]$MaxRestarts = 3,

    # A test that runs longer than this is treated as a hang and the game is stopped.
    [ValidateRange(10, 3600)]
    [int]$HangTimeoutSeconds = 120,

    # Time from launch until the first test starts.
    [ValidateRange(30, 3600)]
    [int]$StartupTimeoutSeconds = 300,

    # Default timeout of a test without its own TimeoutSeconds.
    [ValidateRange(1, 600)]
    [double]$TestTimeoutSeconds = 5,

    # Directory with Buffout 4 crash logs.
    [string]$CrashLogDirectory = (Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'My Games\Fallout4\F4SE'),

    # Skip building F4Forge.dll with xmake.
    [switch]$SkipNativeBuild,

    # Skip all builds and deploy the existing outputs.
    [switch]$SkipBuild,

    # Leave the game open after the run and enable managed hot reload for the next -Attach run.
    [switch]$KeepGameOpen,

    # Run in a game that is already open with F4FORGE_HOT_RELOAD=1 instead of launching it.
    [switch]$Attach
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repositoryDirectory = Split-Path -Parent $PSScriptRoot
$gameProcessName = 'Fallout4'
$pluginFolderName = 'F4Forge.GameTests'
$testProject = Join-Path $repositoryDirectory 'tests\game\F4Forge.GameTests\F4Forge.GameTests.csproj'
$testOutput = Join-Path $repositoryDirectory 'tests\game\F4Forge.GameTests\bin\Release\net10.0'
$apiDocument = Join-Path $repositoryDirectory 'docs\api.md'
$useModOrganizer = -not [string]::IsNullOrWhiteSpace($ModOrganizerDirectory)
# MO2 can take minutes to build its virtual file system before the game process appears.
$launchGraceSeconds = if ($useModOrganizer) { 180 } else { 60 }

function Read-ModOrganizerGameDirectory {
    $line = Get-Content -LiteralPath (Join-Path $ModOrganizerDirectory 'ModOrganizer.ini') |
        Where-Object { $_ -like 'gamePath=*' } | Select-Object -First 1
    if ($null -eq $line) {
        return $null
    }
    # MO2 writes the path as gamePath=@ByteArray(C:\\Games\\Fallout 4) with doubled backslashes.
    $value = $line.Substring('gamePath='.Length)
    if ($value -match '^@ByteArray\((.*)\)$') {
        $value = $Matches[1]
    }
    return $value -replace '\\\\', '\'
}

function Get-ModListPath {
    return Join-Path $ModOrganizerDirectory "profiles\$ModOrganizerProfile\modlist.txt"
}

# Returns why the test mod cannot be used, or $null when it is enabled with the right priority.
function Get-ModListProblem {
    $lines = @(Get-Content -LiteralPath (Get-ModListPath))
    $testLine = "+$ModName"
    $testIndex = [array]::IndexOf([string[]]$lines, $testLine)
    if ($testIndex -lt 0) {
        return "The mod '$ModName' is not enabled in profile '$ModOrganizerProfile'."
    }
    # MO2 lists mods from the highest priority down: a mod overrides the files of the mods below it.
    for ($index = 0; $index -lt $testIndex; $index++) {
        if ($lines[$index] -match '^[+-]F4Forge-') {
            return "The mod '$ModName' must be above '$($lines[$index].Substring(1))' so that its F4Forge.dll wins."
        }
    }
    return $null
}

function Enable-TestMod {
    if (Get-Process -Name 'ModOrganizer' -ErrorAction SilentlyContinue) {
        throw 'Close Mod Organizer before -EnableMod changes modlist.txt; MO2 rewrites the file on exit.'
    }
    $path = Get-ModListPath
    $lines = @(Get-Content -LiteralPath $path | Where-Object { $_ -ne "+$ModName" -and $_ -ne "-$ModName" })
    Copy-Item -LiteralPath $path -Destination "$path.bak-f4forge-gametests" -Force
    # Insert after the comment header so the test mod gets the highest priority.
    $headerLength = 0
    while ($headerLength -lt $lines.Count -and $lines[$headerLength].StartsWith('#')) {
        $headerLength++
    }
    $updated = @($lines | Select-Object -First $headerLength) + "+$ModName" + @($lines | Select-Object -Skip $headerLength)
    # MO2 writes the file as UTF-8 without a byte order mark.
    [System.IO.File]::WriteAllLines($path, [string[]]$updated, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Enabled '$ModName' in $path (backup: modlist.txt.bak-f4forge-gametests)."
}

function Assert-ModOrganizer {
    foreach ($file in @('ModOrganizer.exe', 'ModOrganizer.ini')) {
        if (-not (Test-Path -LiteralPath (Join-Path $ModOrganizerDirectory $file))) {
            throw "Missing $file in $ModOrganizerDirectory."
        }
    }
    if (-not (Test-Path -LiteralPath (Get-ModListPath))) {
        throw "Missing MO2 profile '$ModOrganizerProfile' in $ModOrganizerDirectory\profiles."
    }
}

function Assert-Environment {
    if ([string]::IsNullOrWhiteSpace($GameDirectory)) {
        throw 'Pass -GameDirectory or set F4FORGE_GAME_DIR to the Fallout 4 installation directory.'
    }
    foreach ($file in @('Fallout4.exe', 'f4se_loader.exe')) {
        if (-not (Test-Path -LiteralPath (Join-Path $GameDirectory $file))) {
            throw "Missing $file in $GameDirectory."
        }
    }
    if (-not $Attach -and -not (Get-Process -Name 'steam' -ErrorAction SilentlyContinue)) {
        throw 'Steam is not running. Start Steam before running the in-game tests.'
    }
    if ($Attach -and -not (Get-Process -Name $gameProcessName -ErrorAction SilentlyContinue)) {
        throw '-Attach needs Fallout 4 running with F4FORGE_HOT_RELOAD=1. Start it with -KeepGameOpen first.'
    }
    if (-not $Attach -and (Get-Process -Name $gameProcessName -ErrorAction SilentlyContinue)) {
        throw 'Fallout 4 is already running. Close it, or use -Attach with a hot-reload session.'
    }
}

function Invoke-Checked([string]$Command, [string[]]$Arguments) {
    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Command $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

function Build-Outputs {
    Push-Location -LiteralPath $repositoryDirectory
    try {
        if (-not $SkipNativeBuild) {
            Invoke-Checked 'xmake' @('f', '-P', $repositoryDirectory, '-m', 'releasedbg', '-a', 'x64', '-y')
            Invoke-Checked 'xmake' @('build', '-P', $repositoryDirectory, 'F4Forge')
        }
        Invoke-Checked 'dotnet' @('build', $testProject, '-c', 'Release', '--nologo')
    }
    finally {
        Pop-Location
    }
}

function Deploy-Outputs([string]$PluginDirectory) {
    if (-not $SkipNativeBuild -and -not $Attach) {
        $nativePlugins = Join-Path $DataDirectory 'F4SE\Plugins'
        New-Item -ItemType Directory -Force -Path $nativePlugins | Out-Null
        Copy-Item -LiteralPath (Join-Path $repositoryDirectory 'build\bin\F4Forge.dll') -Destination $nativePlugins -Force
    }
    New-Item -ItemType Directory -Force -Path $PluginDirectory | Out-Null
    # The entry DLL goes last so a hot-reload watcher sees a complete deployment.
    Get-ChildItem -LiteralPath $testOutput -File | Where-Object { $_.Name -ne "$pluginFolderName.dll" } |
        Copy-Item -Destination $PluginDirectory -Force
    Copy-Item -LiteralPath (Join-Path $testOutput "$pluginFolderName.dll") -Destination $PluginDirectory -Force
}

function Write-RunSettings([string]$PluginDirectory, [string]$OutputDirectory) {
    $settings = [ordered]@{
        runId                 = $RunId
        outputDirectory       = $OutputDirectory
        filter                = @($Filter)
        startCommand          = $StartCommand
        quitWhenDone          = -not $KeepGameOpen
        defaultTimeoutSeconds = $TestTimeoutSeconds
        startupTimeoutSeconds = $StartupTimeoutSeconds
    }
    $settings | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $PluginDirectory 'run.json') -Encoding UTF8
}

function Read-Json([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) {
        return $null
    }
    try {
        return Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json
    }
    catch {
        # The plugin replaces files atomically; a failed read is retried on the next poll.
        return $null
    }
}

function Read-Results([string]$OutputDirectory) {
    $path = Join-Path $OutputDirectory 'results.jsonl'
    if (-not (Test-Path -LiteralPath $path)) {
        return @()
    }
    $results = foreach ($line in Get-Content -LiteralPath $path) {
        if (-not [string]::IsNullOrWhiteSpace($line)) {
            try { $line | ConvertFrom-Json } catch { }
        }
    }
    # The latest line of a test wins, as in the plugin's own summary.
    return @($results | Group-Object -Property test | ForEach-Object { $_.Group[-1] })
}

function Add-InterruptedResult([string]$OutputDirectory, [string]$Test, [string]$Status, [string]$Message, [string]$Details) {
    $line = [ordered]@{
        test                 = $Test
        status               = $Status
        durationMilliseconds = 0
        message              = $Message
        details              = $Details
        covers               = @()
        coversNative         = @()
        routes               = @{}
        failedRoutes         = @()
        routesTruncated      = $false
    } | ConvertTo-Json -Compress
    Add-Content -LiteralPath (Join-Path $OutputDirectory 'results.jsonl') -Value $line -Encoding UTF8
}

function Save-CrashLog([string]$OutputDirectory, [datetime]$Since) {
    if (-not (Test-Path -LiteralPath $CrashLogDirectory)) {
        return $null
    }
    $log = Get-ChildItem -LiteralPath $CrashLogDirectory -Filter 'crash-*.log' -File |
        Where-Object { $_.LastWriteTime -ge $Since } | Sort-Object LastWriteTime | Select-Object -Last 1
    if ($null -eq $log) {
        return $null
    }
    $target = Join-Path $OutputDirectory 'crash-logs'
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    Copy-Item -LiteralPath $log.FullName -Destination $target -Force
    # The exception line and the top of the probable call stack are enough for a first look.
    $lines = Get-Content -LiteralPath $log.FullName
    $exception = $lines | Where-Object { $_ -match 'Unhandled exception' } | Select-Object -First 1
    $stackStart = [array]::FindIndex([string[]]$lines, [Predicate[string]] { param($l) $l -match 'PROBABLE CALL STACK' })
    $stack = if ($stackStart -ge 0) { $lines[($stackStart + 1)..([Math]::Min($stackStart + 6, $lines.Count - 1))] } else { @() }
    return [pscustomobject]@{
        File    = Join-Path 'crash-logs' $log.Name
        Summary = ((@($exception) + $stack) -join "`n").Trim()
    }
}

function Start-Game {
    if ($KeepGameOpen) {
        $env:F4FORGE_HOT_RELOAD = '1'
    }
    if ($useModOrganizer) {
        # An empty instance name before ':' selects the portable instance in this MO2 directory.
        $arguments = "-p `"$ModOrganizerProfile`" `"moshortcut://:$ModOrganizerExecutable`""
        Start-Process -FilePath (Join-Path $ModOrganizerDirectory 'ModOrganizer.exe') -ArgumentList $arguments -WorkingDirectory $ModOrganizerDirectory | Out-Null
    }
    else {
        Start-Process -FilePath (Join-Path $GameDirectory 'f4se_loader.exe') -WorkingDirectory $GameDirectory | Out-Null
    }
}

function Stop-Game {
    Get-Process -Name $gameProcessName -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Seconds 3
}

# Waits for one game session. Returns 'done', 'crashed', 'hung' or 'startup'.
function Wait-Session([string]$OutputDirectory, [datetime]$Launched) {
    $progressPath = Join-Path $OutputDirectory 'progress.json'
    $donePath = Join-Path $OutputDirectory 'done.json'
    $currentTest = $null
    $currentSince = Get-Date
    $sawGame = $Attach
    while ($true) {
        Start-Sleep -Seconds 1
        if (Test-Path -LiteralPath $donePath) {
            return [pscustomobject]@{ Outcome = 'done'; Test = $null }
        }
        $game = Get-Process -Name $gameProcessName -ErrorAction SilentlyContinue
        if ($null -ne $game) {
            $sawGame = $true
        }
        elseif ($sawGame -or ((Get-Date) - $Launched).TotalSeconds -gt $launchGraceSeconds) {
            # Read progress once more: the game may have ended right after a test started.
            $progress = Read-Json $progressPath
            $test = if ($null -ne $progress) { $progress.currentTest } else { $currentTest }
            return [pscustomobject]@{ Outcome = 'crashed'; Test = $test }
        }

        $progress = Read-Json $progressPath
        if ($null -eq $progress) {
            if (((Get-Date) - $Launched).TotalSeconds -gt $StartupTimeoutSeconds + 60) {
                return [pscustomobject]@{ Outcome = 'startup'; Test = $null }
            }
            continue
        }
        if ($progress.currentTest -ne $currentTest) {
            $currentTest = $progress.currentTest
            $currentSince = Get-Date
            if ($null -ne $currentTest) {
                Write-Host "  running $currentTest"
            }
        }
        elseif ($null -ne $currentTest -and ((Get-Date) - $currentSince).TotalSeconds -gt $HangTimeoutSeconds) {
            return [pscustomobject]@{ Outcome = 'hung'; Test = $currentTest }
        }
    }
}

function Get-NativeCoverage($Coverage) {
    if (-not (Test-Path -LiteralPath $apiDocument)) {
        return $null
    }
    # docs/api.md lists functions under '### `RE::Type`' headings; '- [x]' marks implemented ones.
    $implemented = New-Object System.Collections.Generic.List[string]
    $type = $null
    foreach ($line in Get-Content -LiteralPath $apiDocument) {
        if ($line -match '^### `(.+)`') {
            $type = $Matches[1]
        }
        elseif ($null -ne $type -and $line -match '^- \[x\] `([^`]+)`') {
            $implemented.Add("$type::$($Matches[1])")
        }
    }
    $covered = @()
    if ($null -ne $Coverage) {
        $covered = @($Coverage.nativeFunctions)
    }
    $all = @($implemented | Sort-Object -Unique)
    return [ordered]@{
        total   = $all.Count
        covered = @($all | Where-Object { $covered -contains $_ })
        missing = @($all | Where-Object { $covered -notcontains $_ })
    }
}

function Write-Summary([string]$OutputDirectory, [string]$RunError) {
    $results = Read-Results $OutputDirectory
    $coverage = Read-Json (Join-Path $OutputDirectory 'coverage.json')
    $native = Get-NativeCoverage $coverage
    $count = { param($status) @($results | Where-Object { $_.status -eq $status }).Count }
    $problems = @($results | Where-Object { $_.status -in @('failed', 'timeout', 'crashed') } | ForEach-Object {
        [ordered]@{ test = $_.test; status = $_.status; message = $_.message; details = $_.details }
    })
    $summary = [ordered]@{
        runId     = $RunId
        error     = $RunError
        passed    = & $count 'passed'
        failed    = & $count 'failed'
        timeout   = & $count 'timeout'
        crashed   = & $count 'crashed'
        skipped   = & $count 'skipped'
        problems  = $problems
        coverage  = [ordered]@{
            routes     = if ($null -ne $coverage) { $coverage.routes } else { $null }
            operations = if ($null -ne $coverage) { $coverage.operations } else { $null }
            events     = if ($null -ne $coverage) { $coverage.events } else { $null }
            native     = $native
        }
    }
    $summary | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'summary.json') -Encoding UTF8

    $markdown = New-Object System.Collections.Generic.List[string]
    $markdown.Add("# In-game test run $RunId")
    $markdown.Add('')
    if ($RunError) {
        $markdown.Add("Run error: $RunError")
        $markdown.Add('')
    }
    $markdown.Add("Passed $($summary.passed), failed $($summary.failed), timed out $($summary.timeout), crashed $($summary.crashed), skipped $($summary.skipped).")
    $markdown.Add('')
    if ($null -ne $coverage) {
        $markdown.Add('| Coverage | Covered | Total |')
        $markdown.Add('| --- | --- | --- |')
        $markdown.Add("| Channel routes | $(@($coverage.routes.covered).Count) | $($coverage.routes.total) |")
        $markdown.Add("| SDK queries and commands | $(@($coverage.operations.covered).Count) | $($coverage.operations.total) |")
        $markdown.Add("| SDK events | $(@($coverage.events.covered).Count) | $($coverage.events.total) |")
        if ($null -ne $native) {
            $markdown.Add("| Implemented CommonLibF4 functions | $(@($native.covered).Count) | $($native.total) |")
        }
        $markdown.Add('')
    }
    foreach ($problem in $problems) {
        $markdown.Add("## $($problem.test): $($problem.status)")
        $markdown.Add('')
        $markdown.Add([string]$problem.message)
        if ($problem.details) {
            $markdown.Add('')
            $markdown.Add('```text')
            $markdown.Add([string]$problem.details)
            $markdown.Add('```')
        }
        $markdown.Add('')
    }
    if ($null -ne $coverage) {
        foreach ($section in @(
                @{ Title = 'Routes without a passing test'; Items = $coverage.routes.missing },
                @{ Title = 'SDK operations without a passing test'; Items = $coverage.operations.missing },
                @{ Title = 'SDK events without a passing test'; Items = $coverage.events.missing })) {
            $items = @($section.Items)
            if ($items.Count -gt 0) {
                $markdown.Add("## $($section.Title) ($($items.Count))")
                $markdown.Add('')
                $items | ForEach-Object { $markdown.Add("- ``$_``") }
                $markdown.Add('')
            }
        }
    }
    $markdown | Set-Content -LiteralPath (Join-Path $OutputDirectory 'summary.md') -Encoding UTF8
    return $summary
}

if ($useModOrganizer) {
    Assert-ModOrganizer
    if ([string]::IsNullOrWhiteSpace($GameDirectory)) {
        $GameDirectory = Read-ModOrganizerGameDirectory
    }
    if ([string]::IsNullOrWhiteSpace($DataDirectory)) {
        $DataDirectory = Join-Path $ModOrganizerDirectory "mods\$ModName"
    }
    New-Item -ItemType Directory -Force -Path $DataDirectory | Out-Null
    if ($EnableMod -and $null -ne (Get-ModListProblem)) {
        Enable-TestMod
    }
    $modListProblem = Get-ModListProblem
    if ($null -ne $modListProblem) {
        Write-Host $modListProblem
        Write-Host "Enable the mod in MO2 and drag it above the installed F4Forge mod, or add the line '+$ModName'"
        Write-Host "at the top of $(Get-ModListPath) after the '#' header while MO2 is closed, or rerun with -EnableMod."
        exit 2
    }
}
Assert-Environment
if ([string]::IsNullOrWhiteSpace($DataDirectory)) {
    $DataDirectory = Join-Path $GameDirectory 'Data'
}
if ([string]::IsNullOrWhiteSpace($RunId)) {
    $RunId = Get-Date -Format 'yyyy-MM-dd_HH-mm-ss'
}
$outputDirectory = Join-Path $repositoryDirectory "build\game-tests\$RunId"
$pluginDirectory = Join-Path $DataDirectory "F4ForgeNet\$pluginFolderName"
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null

if (-not $SkipBuild) {
    Build-Outputs
}
# run.json must exist before the entry DLL changes so a hot reload picks up the new run.
New-Item -ItemType Directory -Force -Path $pluginDirectory | Out-Null
Write-RunSettings $pluginDirectory $outputDirectory
Deploy-Outputs $pluginDirectory

$runError = $null
$restarts = 0
try {
    while ($true) {
        Remove-Item -LiteralPath (Join-Path $outputDirectory 'done.json'), (Join-Path $outputDirectory 'progress.json') -ErrorAction SilentlyContinue
        $launched = Get-Date
        if (-not $Attach) {
            Write-Host "Starting Fallout 4 (run $RunId, attempt $($restarts + 1))."
            Start-Game
        }
        $session = Wait-Session $outputDirectory $launched
        if ($session.Outcome -eq 'done') {
            if (-not $KeepGameOpen) {
                # The plugin quits the game itself; stop it if it is still closing after 30 s.
                $deadline = (Get-Date).AddSeconds(30)
                while ((Get-Process -Name $gameProcessName -ErrorAction SilentlyContinue) -and (Get-Date) -lt $deadline) {
                    Start-Sleep -Seconds 1
                }
                Stop-Game
            }
            break
        }

        if ($session.Outcome -ne 'crashed') {
            Stop-Game
        }
        $crash = Save-CrashLog $outputDirectory $launched
        $details = if ($null -ne $crash) { "$($crash.File)`n$($crash.Summary)" } else { $null }
        if ($session.Outcome -eq 'startup') {
            $runError = "No test started within $StartupTimeoutSeconds s."
            break
        }
        if ($null -ne $session.Test) {
            $status = if ($session.Outcome -eq 'hung') { 'timeout' } else { 'crashed' }
            $message = if ($status -eq 'timeout') { "The game stopped responding for $HangTimeoutSeconds s during this test." } else { 'The game process ended during this test.' }
            Add-InterruptedResult $outputDirectory $session.Test $status $message $details
            Write-Host "  $($session.Test): $status"
        }
        if ($Attach) {
            $runError = 'The game closed during an attached run.'
            break
        }
        if ($restarts -ge $MaxRestarts) {
            $runError = "Stopped after $MaxRestarts restarts."
            break
        }
        $restarts++
    }
}
finally {
    if (-not $KeepGameOpen) {
        # Without run.json the test plugin stays idle in a normal game.
        Remove-Item -LiteralPath (Join-Path $pluginDirectory 'run.json') -ErrorAction SilentlyContinue
    }
}

$summary = Write-Summary $outputDirectory $runError
Write-Host "Run $RunId`: passed $($summary.passed), failed $($summary.failed), timed out $($summary.timeout), crashed $($summary.crashed), skipped $($summary.skipped)."
Write-Host "Report: $(Join-Path $outputDirectory 'summary.md')"
if ($runError) {
    Write-Host "Run error: $runError"
    exit 2
}
if (($summary.failed + $summary.timeout + $summary.crashed) -gt 0) {
    exit 1
}
exit 0
