param(
    [string]$RimWorldDir = 'C:\Program Files (x86)\Steam\steamapps\common\RimWorld'
)
$ErrorActionPreference = 'Stop'
$modRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $modRoot 'Source\ManaResourcePreserver.csproj'
$assembly = Get-ChildItem -LiteralPath $RimWorldDir -Filter 'Assembly-CSharp.dll' -Recurse -File -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $assembly) {
    Write-Error "Assembly-CSharp.dll was not found under '$RimWorldDir'. Check the RimWorld installation path or pass -RimWorldDir."
    exit 1
}
$resolvedGameDir = $assembly.DirectoryName
Write-Host "Using RimWorld assemblies from: $resolvedGameDir"
$env:NUGET_PACKAGES = Join-Path $modRoot '.nuget'
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if (-not $dotnet) {
    Write-Error 'The .NET SDK was not found. Install a .NET SDK and try again.'
    exit 1
}
& $dotnet.Source build $project --configuration Release "-p:RimWorldDir=$resolvedGameDir" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) {
    Write-Error "Compilation failed (dotnet exit code $LASTEXITCODE). Review the messages above."
    exit $LASTEXITCODE
}
$output = Join-Path $modRoot 'Source\bin\Release\ManaResourcePreserver.dll'
$assemblies = Join-Path $modRoot 'Assemblies'
New-Item -ItemType Directory -Force -Path $assemblies | Out-Null
Copy-Item -LiteralPath $output -Destination (Join-Path $assemblies 'ManaResourcePreserver.dll') -Force
Write-Host "Build succeeded: $(Join-Path $assemblies 'ManaResourcePreserver.dll')"

