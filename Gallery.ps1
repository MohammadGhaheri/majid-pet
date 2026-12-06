param([string]$OutputPath=(Join-Path $PSScriptRoot 'docs\gallery'))
$ErrorActionPreference='Stop'
# Compile a separate temporary executable; never stop the live companion.
$build=Join-Path ([IO.Path]::GetTempPath()) ('MajidGallery-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $build|Out-Null
$exe=Join-Path $build 'MajidGallery.exe'
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf=Join-Path (Split-Path $csc) 'WPF'
$refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
& $csc /nologo /target:winexe /optimize+ "/out:$exe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Management.dll (Join-Path $PSScriptRoot 'Companion.cs')
if($LASTEXITCODE -ne 0){throw 'Gallery compilation failed'}
$out=[IO.Path]::GetFullPath($OutputPath)
New-Item -ItemType Directory -Path $out -Force|Out-Null
$arg='--gallery "'+(Join-Path $PSScriptRoot 'avatar.xaml')+'" "'+$out+'"'
$p=Start-Process $exe -ArgumentList $arg -PassThru -Wait
if($p.ExitCode -ne 0){throw "Gallery rendering failed (exit $($p.ExitCode))"}
$files=@(Get-ChildItem -LiteralPath $out -Filter '*.png')
if($files.Count -ne 12){throw "Expected 11 pose PNGs and one atlas, found $($files.Count)"}
$files|Select-Object Name,Length
