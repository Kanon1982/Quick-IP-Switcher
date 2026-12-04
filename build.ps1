param(
    [ValidateSet("net48", "net35")]
    [string]$TargetFramework = "net48",
    [switch]$OpenOutput
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$windowsDirectory = [Environment]::GetFolderPath("Windows")
$outputDirectory = Join-Path $root "dist"
$iconFile = Join-Path $root "assets\QuickIpSwitcher.ico"

if ($TargetFramework -eq "net48") {
    $compilerCandidates = @(
        (Join-Path $windowsDirectory "Microsoft.NET\Framework64\v4.0.30319\csc.exe"),
        (Join-Path $windowsDirectory "Microsoft.NET\Framework\v4.0.30319\csc.exe")
    )
    $outputFile = Join-Path $outputDirectory "QuickIpSwitcher_i86_x64_win10-win11.exe"
    $extraCompilerArguments = @("/define:NET48")
    $description = ".NET Framework 4.8"
}
else {
    $compilerCandidates = @(
        (Join-Path $windowsDirectory "Microsoft.NET\Framework64\v3.5\csc.exe"),
        (Join-Path $windowsDirectory "Microsoft.NET\Framework\v3.5\csc.exe")
    )
    $outputFile = Join-Path $outputDirectory "QuickIpSwitcher_i86_x64_win7.exe"
    $extraCompilerArguments = @()
    $description = ".NET Framework 3.5"
}

$compiler = $compilerCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $compiler) {
    throw "No C# compiler was found for $description."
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
    (Join-Path $root "src\ProxyConfigurationService.cs"),
    (Join-Path $root "src\UiTheme.cs"),
    (Join-Path $root "src\Ipv4InputControl.cs"),
    (Join-Path $root "src\Localization.cs"),
    (Join-Path $root "src\RenameSetForm.cs"),
    (Join-Path $root "src\SettingsForm.cs"),
    (Join-Path $root "src\MainForm.cs"),
    (Join-Path $root "src\TargetFramework48.cs"),
    (Join-Path $root "src\AssemblyInfo.cs")
)

$compilerArguments = @(
    "/nologo",
    "/target:winexe",
    "/platform:anycpu",
    "/optimize+",
    "/codepage:65001",
    "/win32manifest:`"$(Join-Path $root 'app.manifest')`"",
    "/win32icon:`"$iconFile`"",
    "/out:`"$outputFile`"",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Management.dll",
    "/reference:System.Windows.Forms.dll"
)
$compilerArguments += $extraCompilerArguments
$compilerArguments += $sources

& $compiler $compilerArguments
if ($LASTEXITCODE -ne 0) {
    throw "Build failed with exit code $LASTEXITCODE"
}

$file = Get-Item $outputFile
Write-Host ("Build succeeded ({0}): {1} ({2:N0} bytes)" -f $description, $file.FullName, $file.Length)

if ($OpenOutput) {
    Start-Process explorer.exe -ArgumentList "/select,`"$outputFile`""
}
