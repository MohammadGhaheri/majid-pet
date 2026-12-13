[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$target = Join-Path $env:LOCALAPPDATA 'AftoPetPreview'
$source = Join-Path $root 'Companion-v05.cs'
$audio = Join-Path $root 'audio-v05'
$names = @('afto-laugh-001.wav','afto-laugh-002.wav','afto-reaction-001.wav','afto-catchphrase-001.wav')
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)) { throw '64-bit .NET Framework compiler not found.' }
$running = Get-Process -Name 'AftoCompanion*' -ErrorAction SilentlyContinue
if ($running) { throw 'Exit the existing Afto companion using its tray menu, then rerun this installer.' }
$wpf = Join-Path (Split-Path $csc) 'WPF'
$refs = @('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll') | ForEach-Object { '/r:' + (Join-Path $wpf $_) }
foreach ($name in $names) { if (!(Test-Path (Join-Path $audio $name))) { throw "Missing bundled audio: $name" } }
$stage = Join-Path $env:TEMP ('AftoBuild-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path (Join-Path $stage 'audio-v05') -Force | Out-Null
$exe = Join-Path $stage 'AftoCompanion-v05.exe'
& $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$exe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll $source
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
foreach ($name in $names) { Copy-Item (Join-Path $audio $name) (Join-Path $stage 'audio-v05') }
$t = Start-Process $exe -ArgumentList '--selftest' -PassThru -Wait
if ($t.ExitCode -ne 0) { throw "Self-test failed; inspect $stage\selftest-error.txt" }
Get-Content (Join-Path $stage 'selftest.txt')
New-Item -ItemType Directory -Path (Join-Path $target 'audio-v05') -Force | Out-Null
Copy-Item $exe (Join-Path $target 'AftoCompanion-v05.exe') -Force
Copy-Item $source (Join-Path $target 'Companion-v05.cs') -Force
foreach ($name in $names) { Copy-Item (Join-Path $stage "audio-v05\$name") (Join-Path $target 'audio-v05') -Force }
Copy-Item (Join-Path $audio 'manifest.json') (Join-Path $target 'audio-v05') -Force
Copy-Item (Join-Path $stage 'selftest.txt') $target -Force
$started = Start-Process (Join-Path $target 'AftoCompanion-v05.exe') -PassThru
$ready = $false
for ($i=0; $i -lt 30; $i++) {
    Start-Sleep -Milliseconds 400
    if ($started.HasExited) { break }
    if ((Get-Content (Join-Path $target 'ready-pid.txt') -ErrorAction SilentlyContinue) -eq [string]$started.Id) { $ready=$true; break }
}
if (!$ready) { throw 'Afto startup was not confirmed. Inspect the installation folder.' }
Write-Host "Afto 0.5 running; PID $($started.Id)."
