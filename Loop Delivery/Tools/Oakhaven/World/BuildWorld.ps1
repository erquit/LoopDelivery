# Rebuild the selected LimeZu sprites and editable exterior manifests.
# The editor importer reads the output and creates actual Unity sprite objects and tilemaps.
param([string] $District = 'All')
$ErrorActionPreference = 'Stop'
$projectRoot = [IO.Path]::GetFullPath([IO.Path]::Combine($PSScriptRoot,'../../..'))
$sdk = Get-ChildItem 'C:/Program Files/dotnet/sdk' -Directory | Sort-Object Name -Descending | Select-Object -First 1
$framework = 'C:/Windows/Microsoft.NET/Framework64/v4.0.30319'
$compiler = Join-Path $sdk.FullName 'Roslyn/bincore/csc.dll'
$editorTemp = Join-Path $projectRoot 'Library/Oakhaven'
[void][IO.Directory]::CreateDirectory($editorTemp)
$target = Join-Path $editorTemp 'WorldBuilder.exe'
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'App.config') -Destination "$target.config"
$references = 'mscorlib','System','System.Core','System.Drawing','System.Web.Extensions','Microsoft.CSharp' | ForEach-Object { "/r:$framework/$_.dll" }
$sources = Get-ChildItem $PSScriptRoot -Filter '*.cs' | Select-Object -ExpandProperty FullName
& dotnet $compiler /nologo /noconfig /nostdlib /langversion:latest /optimize+ /target:exe "/out:$target" $references $sources
if ($LASTEXITCODE -ne 0) {throw 'Art compiler failed.'}
& $target $projectRoot $District
if ($LASTEXITCODE -ne 0) {throw 'Exterior export failed.'}
