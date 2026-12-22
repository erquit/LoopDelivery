#Requires -Version 7.3
<#
.SYNOPSIS
Runs one Loop Delivery Play Mode check in an open, saved Main scene.
.EXAMPLE
./Tools/Oakhaven/VerifyRoute.ps1 Story -Capture
.EXAMPLE
./Tools/Oakhaven/VerifyRoute.ps1 Playthrough -WordsPerMinute 150 -Capture
.NOTES
Runs against the local Unity Editor through Unity CLI and com.unity.pipeline.
The chosen report is replaced. Capture replaces the corresponding screenshots.
SoundRun, Foot, Keyboard and Playthrough also update their audio evidence.
#>
[CmdletBinding()]
param(
    [ValidateSet('Story','Early','Foot','Keyboard','Playthrough','SoundRun')]
    [string] $Route = 'Story',
    [ValidateRange(80,400)]
    [int] $WordsPerMinute = 150,
    [switch] $Capture,
    [switch] $CheckOnly
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$report = Join-Path $root "Screenshots/Verification/$Route.txt"
$images = $Capture.IsPresent.ToString().ToLowerInvariant()
$entry = switch ($Route) {
    'Story'       { "Start(false,$images)" }
    'Early'       { 'Start(true,false)' }
    'Foot'        { 'StartPaced(true,0,false)' }
    'Keyboard'    { "StartPaced(false,0,$images)" }
    'Playthrough' { "StartPaced(false,$WordsPerMinute,$images)" }
    'SoundRun'    { 'StartPaced(false,0,false,true)' }
}

function Invoke-LoopDeliveryUnity([string[]] $Arguments, [string[]] $Options = @()) {
    $Arguments += @('--project-path',$root,'--format','json')
    if ($Options.Count) {
        $Arguments += '--'
        $Arguments += $Options
    }
    $data = & unity @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Unity CLI failed ($LASTEXITCODE). $data" }
    if ($data) { return ($data -join "`n") | ConvertFrom-Json }
}

function Invoke-LoopDeliveryCommand([string] $Group, [string] $Command, [string[]] $Options = @()) {
    Invoke-LoopDeliveryUnity @('command',$Group,$Command) $Options
}

function Wait-LoopDeliveryEditor {
    $null = Invoke-LoopDeliveryUnity @('status','--until-ready','--timeout','90')
}

# Read only the Pipeline package's session setting. Restore the original background
# tick interval in finally, including on a failed assertion or an interrupted run.
Wait-LoopDeliveryEditor
$check = @'
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
return new {
    scene = scene.path, dirty = scene.isDirty,
    count = UnityEngine.SceneManagement.SceneManager.sceneCount,
    busy = UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode || UnityEditor.EditorApplication.isCompiling,
    ticking = UnityEditor.SessionState.GetBool("Unity.Pipeline.AutoTick.Enabled", false),
    interval = UnityEditor.SessionState.GetInt("Unity.Pipeline.AutoTick.IntervalMs", 16)
};
'@
$state = Invoke-LoopDeliveryCommand script eval @('--code',$check)
if ($state.busy -or $state.dirty -or $state.count -ne 1 -or $state.scene -ne 'Assets/_Game/Scenes/Main.unity') {
    throw 'Open only the saved Main scene in Edit Mode and wait for compilation to finish.'
}
$before = Invoke-LoopDeliveryCommand console status
if ($before.groundTruth.compilationFailed -or $before.groundTruth.consoleErrors) {
    throw 'Resolve the current Unity Console errors before running a route.'
}
$previous = if (Test-Path -LiteralPath $report) { (Get-Item -LiteralPath $report).LastWriteTimeUtc.Ticks } else { 0 }
if ($CheckOnly) {
    Write-Host "Ready to run $Route in the saved Main scene. No Play Mode session started."
    return
}
$started = $false
try {
    if (!$state.ticking) {
        $null = Invoke-LoopDeliveryCommand editor set_auto_tick @('--enabled','true')
    }
    $null = Invoke-LoopDeliveryCommand editor.playmode start
    $started = $true
    Wait-LoopDeliveryEditor

    # Clone settings in memory. Never change PlayerControls or persistent input settings.
    $source = @"
await Wait.Until(() => Oakhaven.TownSession.Current != null &&
    Oakhaven.TownSession.Current.Zone != null &&
    Oakhaven.TownSession.Current.Zone.id == "PostOfficeInterior" &&
    !Oakhaven.TownSession.Current.Occupied);
var game = Oakhaven.TownSession.Current;
var input = UnityEngine.Object.Instantiate(UnityEngine.InputSystem.InputSystem.settings);
input.hideFlags = UnityEngine.HideFlags.HideAndDontSave;
input.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
input.editorInputBehaviorInPlayMode = UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
UnityEngine.InputSystem.InputSystem.settings = input;
var keyboard = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
UnityEngine.InputSystem.Users.InputUser.PerformPairingWithDevice(keyboard, game.player.GetComponent<UnityEngine.InputSystem.PlayerInput>().user);
keyboard.MakeCurrent();
return Oakhaven.EditorTools.StoryPlayChecks.$entry;
"@
    $result = Invoke-LoopDeliveryCommand script eval @('--code',$source)
    if ($result -match 'fresh play|Start from closing') { throw $result }
    $idle = [Diagnostics.Stopwatch]::StartNew()
    Write-Host "Running $Route. Leave the Game view controls alone until the test finishes."
    while ($idle.Elapsed.TotalSeconds -lt 100) {
        Start-Sleep -Milliseconds 1000
        if (!(Test-Path -LiteralPath $report)) { continue }
        $stamp = (Get-Item -LiteralPath $report).LastWriteTimeUtc.Ticks
        if ($stamp -eq $previous) { continue }
        try { $lines = Get-Content -LiteralPath $report -Encoding UTF8 } catch [IO.IOException] { continue }
        if (!$lines) { continue }
        $idle.Restart()
        $previous = $stamp
        $failure = $lines -match '^FAIL   '
        if ($failure) { throw "$failure See $report" }
        Write-Host ($lines | Select-Object -Last 1)
        if ($lines -match '^PASS   ') { break }
    }
    if ($idle.Elapsed.TotalSeconds -ge 100) { throw "No new route milestone in 100 seconds. See $report" }
}
finally {
    try {
        if ($started) {
            $null = Invoke-LoopDeliveryCommand editor.playmode stop
            Wait-LoopDeliveryEditor
        }
    }
    finally {
        if (!$state.ticking) {
            $null = Invoke-LoopDeliveryCommand editor set_auto_tick @('--enabled','false','--interval-ms',"$($state.interval)")
        }
    }
}

$after = Invoke-LoopDeliveryCommand console get @('--since',"$($before.cursor)",'--since-session',$before.session,'--level','error','--tail','5')
if ($after.reset -or $after.dropped -or $after.returned -gt 0 -or $after.groundTruth.compilationFailed -or $after.groundTruth.consoleErrors) {
    $after.entries | Format-List
    throw 'Console errors or an incomplete log. Inspect the active Unity Console.'
}
Write-Host "No compilation or runtime errors. Report saved to $report."
