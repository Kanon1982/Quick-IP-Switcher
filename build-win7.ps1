param(
    [switch]$OpenOutput
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
& (Join-Path $root "build.ps1") -TargetFramework "net35" -OpenOutput:$OpenOutput
exit $LASTEXITCODE
