param(
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9-]{1,48}$')][string]$RunId,
    [ValidateSet('host', 'join')][string]$Role = 'host',
    [string]$GameDir,
    [switch]$Deploy,
    [ValidateSet('freebuild', 'career')][string]$World = 'freebuild',
    [ValidateSet('3', '4', '6')][string]$Phase = '3',
    # Relaunch on this run's disposable saves. Hosts Continue; phase 6 guests request a fresh host snapshot.
    [switch]$Resume
)
$ErrorActionPreference = 'Stop'
if ($World -eq 'career' -and $Phase -ne '6') { throw 'Career launch is supported by the phase 6 probe only.' }
. (Join-Path $PSScriptRoot 'ProbeProcessIdentity.ps1')
. (Join-Path $PSScriptRoot 'LocalPaths.ps1')
$probeGame = [IO.Path]::GetFullPath((Resolve-LocalPath -Value $GameDir -EnvName 'PCBS2_GAME_DIR' -PropName 'GameDir' -What 'game folder'))
$probeWorkspace = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$probeRecordDir = Join-Path $probeWorkspace ".local/phase$Phase-$RunId"
$probeEvidenceDir = Join-Path $probeGame "BepInEx/PCBS2Coop-diag/phase$Phase/$RunId"
$probeRecordFile = Join-Path $probeRecordDir "$Role-process.json"
if ($Resume) {
    $probeCoopSaves = Join-Path $probeEvidenceDir "saves-$Role/Coop"
    if ($World -eq 'career') { $probeCoopSaves = Join-Path $probeCoopSaves 'Career' }
    if ($Role -eq 'host') {
        if (-not ((Test-Path -LiteralPath $probeCoopSaves) -and @(Get-ChildItem -LiteralPath $probeCoopSaves -Filter '*.binary*' -File).Count -gt 0)) { throw 'Nothing to resume: this run has no disposable co-op save.' }
    }
    elseif ($Phase -ne '6' -or -not (Test-Path -LiteralPath (Join-Path $probeEvidenceDir 'saves-join') -PathType Container)) {
        throw 'A guest can relaunch only an existing isolated phase 6 run.'
    }
    if (Test-Path -LiteralPath $probeRecordFile) {
        $probePrevious = Get-Content -LiteralPath $probeRecordFile -Raw | ConvertFrom-Json
        $probePreviousProcess = Get-Process -Id $probePrevious.id -ErrorAction SilentlyContinue
        if (Test-ProbeProcessIdentity -Process $probePreviousProcess -Record $probePrevious -ExpectedName 'PCBS2' -ExpectedPath (Join-Path $probePrevious.game 'PCBS2.exe')) {
            throw "The run's earlier process (PID $($probePrevious.id)) is still running. Stop it first."
        }
        # Keep the earlier record for the stop script's save check; the new launch takes the main record name.
        $probeArchiveIndex = 1
        while (Test-Path -LiteralPath (Join-Path $probeRecordDir "$Role-r$probeArchiveIndex-process.json")) { $probeArchiveIndex++ }
        Move-Item -LiteralPath $probeRecordFile -Destination (Join-Path $probeRecordDir "$Role-r$probeArchiveIndex-process.json")
    }
}
else {
    if (Test-Path -LiteralPath $probeRecordFile) { throw 'That role already has a process record. Use a new run ID.' }
    if (Test-Path -LiteralPath (Join-Path $probeEvidenceDir "saves-$Role")) { throw 'That role already has disposable saves. Use a new run ID.' }
}

# Refuse to deploy over, control or interfere with an owner's existing game.
$probeKnown = @()
if (Test-Path -LiteralPath $probeRecordDir) {
    $probeKnown = @(Get-ChildItem -LiteralPath $probeRecordDir -Filter '*-process.json' -File | ForEach-Object { Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json })
}
$probeRunning = @(Get-Process PCBS2 -ErrorAction SilentlyContinue)
foreach ($probeProcess in $probeRunning) {
    $probeOwned = @($probeKnown | Where-Object { Test-ProbeProcessIdentity -Process $probeProcess -Record $_ -ExpectedName 'PCBS2' -ExpectedPath (Join-Path $_.game 'PCBS2.exe') })
    if ($probeOwned.Count -ne 1) { throw "An unowned game instance is running (PID $($probeProcess.Id)). It was left alone." }
}
if ($Deploy -and $probeRunning.Count -gt 0) { throw 'Close only your owned probe instances before deploying; game DLLs may be locked.' }

New-Item -ItemType Directory -Path $probeRecordDir -Force | Out-Null
if (-not (Test-Path -LiteralPath (Join-Path $probeRecordDir 'owner-saves-before.json'))) {
    $probeSaveRoot = Join-Path $probeGame 'Saves'
    $probeHashes = @(if (Test-Path -LiteralPath $probeSaveRoot) {
        Get-ChildItem -LiteralPath $probeSaveRoot -File -Recurse | ForEach-Object {
            [pscustomobject]@{ name = $_.FullName.Substring($probeSaveRoot.Length); hash = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash }
        }
    })
    ConvertTo-Json -InputObject $probeHashes -Depth 3 | Set-Content -LiteralPath (Join-Path $probeRecordDir 'owner-saves-before.json') -Encoding UTF8
}

$probeBuilt = Join-Path $probeWorkspace 'src/PCBS2Coop.Plugin/bin/Release/net6.0'
# The probes and the self test live in the diagnostics plugin, built into its own folder.
$probeDiagnosticsBuilt = Join-Path $probeWorkspace 'src/PCBS2Coop.Diagnostics/bin/Release/net6.0'
$probeInstalled = Join-Path $probeGame 'BepInEx/plugins/PCBS2Coop'
$probeFiles = @('PCBS2Coop.dll', 'PCBS2Coop.Network.dll', 'LiteNetLib.dll', 'PCBS2Coop.Diagnostics.dll')
function Get-ProbeBuilt([string]$file) { if ($file -eq 'PCBS2Coop.Diagnostics.dll') { Join-Path $probeDiagnosticsBuilt $file } else { Join-Path $probeBuilt $file } }
if ($Deploy) {
    $probeBackup = Join-Path $probeRecordDir 'plugin-before'
    if (Test-Path -LiteralPath $probeBackup) { throw 'A deployment backup already exists for this run. Use a fresh run ID.' }
    New-Item -ItemType Directory -Path $probeBackup -Force | Out-Null
    foreach ($probeFile in $probeFiles) {
        $probeOld = Join-Path $probeInstalled $probeFile
        if (Test-Path -LiteralPath $probeOld) { Copy-Item -LiteralPath $probeOld -Destination $probeBackup }
    }
    foreach ($probeFile in $probeFiles) { Copy-Item -LiteralPath (Get-ProbeBuilt $probeFile) -Destination (Join-Path $probeInstalled $probeFile) -Force }
}
$probeDeployHashes = @(foreach ($probeFile in $probeFiles) {
    $probeBuildHash = (Get-FileHash -LiteralPath (Get-ProbeBuilt $probeFile) -Algorithm SHA256).Hash
    $probeGameHash = (Get-FileHash -LiteralPath (Join-Path $probeInstalled $probeFile) -Algorithm SHA256).Hash
    if ($probeBuildHash -ne $probeGameHash) { throw "Deployed $probeFile differs from the build. Deploy before launching." }
    [pscustomobject]@{ file = $probeFile; hash = $probeGameHash }
})
ConvertTo-Json -InputObject $probeDeployHashes | Set-Content -LiteralPath (Join-Path $probeRecordDir 'deployed-hashes.json') -Encoding UTF8

$probeEnvironment = @{}
foreach ($probeName in @('PCBS2COOP_AUTOTEST', 'PCBS2COOP_PROBE', 'PCBS2COOP_PROBE_RUN', 'PCBS2COOP_PROBE_RESUME', 'PCBS2COOP_AUTOTEST_WORLD')) { $probeEnvironment[$probeName] = [Environment]::GetEnvironmentVariable($probeName) }
try {
    $env:PCBS2COOP_AUTOTEST = $Role
    $env:PCBS2COOP_PROBE = $Phase
    $env:PCBS2COOP_PROBE_RUN = $RunId
    $env:PCBS2COOP_AUTOTEST_WORLD = $World
    $env:PCBS2COOP_PROBE_RESUME = $(if ($Resume) { '1' } else { $null })
    # This is the interactive game under test, not a background helper window.
    $probeLaunched = Start-Process -FilePath (Join-Path $probeGame 'PCBS2.exe') -WorkingDirectory $probeGame -ArgumentList @('-screen-fullscreen', '0', '-screen-width', '1280', '-screen-height', '720') -PassThru
    $probeRecord = [pscustomobject]@{ id = $probeLaunched.Id; startedUtc = $probeLaunched.StartTime.ToUniversalTime().ToString('O'); game = $probeGame; run = $RunId; role = $Role }
    $probeRecord | ConvertTo-Json | Set-Content -LiteralPath $probeRecordFile -Encoding UTF8
    $probeRecord | ConvertTo-Json
}
finally {
    foreach ($probeName in $probeEnvironment.Keys) { [Environment]::SetEnvironmentVariable($probeName, $probeEnvironment[$probeName]) }
}
