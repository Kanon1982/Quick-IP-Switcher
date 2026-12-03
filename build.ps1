param(
    [switch]$OpenOutput
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$framework = "C:\Windows\Microsoft.NET\Framework\v3.5"
$compiler = Join-Path $framework "csc.exe"
$outputDirectory = Join-Path $root "dist"
$outputFile = Join-Path $outputDirectory "QuickIpSwitcher.exe"
$iconFile = Join-Path $root "assets\QuickIpSwitcher.ico"

if (-not (Test-Path $compiler)) {
    throw "The built-in .NET Framework 3.5 C# compiler was not found: $compiler"
}

if (-not (Test-Path $outputDirectory)) {
    New-Item -ItemType Directory -Path $outputDirectory | Out-Null
}

if (-not (Test-Path $iconFile)) {
    throw "Application icon was not found: $iconFile"
}

$sources = @(
    (Join-Path $root "src\Program.cs"),
    (Join-Path $root "src\ApplicationSettings.cs"),
    (Join-Path $root "src\StartupManager.cs"),
    (Join-Path $root "src\NetworkConfigurationService.cs"),
    (Join-Path $root "src\UiTheme.cs"),
    (Join-Path $root "src\Ipv4InputControl.cs"),
    (Join-Path $root "src\Localization.cs"),
    (Join-Path $root "src\RenameSetForm.cs"),
    (Join-Path $root "src\SettingsForm.cs"),
    (Join-Path $root "src\MainForm.cs"),
    (Join-Path $root "src\AssemblyInfo.cs")
)

& $compiler `
    /nologo `
    /target:winexe `
    /platform:anycpu `
    /optimize+ `
    /codepage:65001 `
    /win32manifest:"$(Join-Path $root 'app.manifest')" `
    /win32icon:"$iconFile" `
    /out:"$outputFile" `
    /reference:System.dll `
    /reference:System.Core.dll `
    /reference:System.Drawing.dll `
    /reference:System.Management.dll `
    /reference:System.Windows.Forms.dll `
    $sources

if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

$file = Get-Item $outputFile
Write-Host ("Build succeeded: {0} ({1:N0} bytes)" -f $file.FullName, $file.Length)

if ($OpenOutput) {
    Start-Process explorer.exe -ArgumentList "/select,`"$outputFile`""
}
