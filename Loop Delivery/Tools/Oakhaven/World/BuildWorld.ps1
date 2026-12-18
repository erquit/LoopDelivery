# Rebuild the selected LimeZu sprites and editable exterior manifests.
# Use -Preview to inspect the exports in Library/Oakhaven/Streets without touching Assets.
param(
    [ValidateSet('Main','ClockTowerHill','CanalDocks','OldTown','All')]
    [string] $District = 'All',
    [switch] $Preview
)
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath([IO.Path]::Combine($PSScriptRoot,'../../..'))
$framework = 'C:/Windows/Microsoft.NET/Framework64/v4.0.30319'
# The Unity Hub installation includes Roslyn, even on a laptop without a .NET SDK.
$sdk = Get-ChildItem "$env:ProgramFiles/dotnet/sdk" -Directory -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if ($sdk) {
    $runtime = 'dotnet'
    $compiler = Join-Path $sdk.FullName 'Roslyn/bincore/csc.dll'
} else {
    $version = (Get-Content "$projectRoot/ProjectSettings/ProjectVersion.txt" -TotalCount 1).Split(' ')[1]
    $data = "$env:ProgramFiles/Unity/Hub/Editor/$version/Editor/Data"
    $runtime = "$data/NetCoreRuntime/dotnet.exe"
    $compiler = "$data/DotNetSdkRoslyn/csc.dll"
    if (!(Test-Path -LiteralPath $compiler)) { throw "No .NET SDK or Unity compiler at $compiler" }
}
$editorTemp = Join-Path $projectRoot 'Library/Oakhaven'
[void][IO.Directory]::CreateDirectory($editorTemp)
$target = Join-Path $editorTemp 'WorldBuilder.exe'
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'App.config') -Destination "$target.config"
$references = 'mscorlib','System','System.Core','System.Drawing','System.Web.Extensions','Microsoft.CSharp' | ForEach-Object { "/r:$framework/$_.dll" }
$sources = Get-ChildItem $PSScriptRoot -Filter '*.cs' | Select-Object -ExpandProperty FullName
& $runtime $compiler /nologo /noconfig /nostdlib /langversion:latest /optimize+ /target:exe "/out:$target" $references $sources
if ($LASTEXITCODE -ne 0) {throw 'Art compiler failed.'}
if ($Preview) { & $target $projectRoot $District preview }
else { & $target $projectRoot $District }
if ($LASTEXITCODE -ne 0) {throw 'Exterior export failed.'}
