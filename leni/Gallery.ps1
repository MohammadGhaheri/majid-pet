param([string]$OutputDirectory=(Join-Path (Split-Path $PSScriptRoot -Parent) 'docs\leni'))
$ErrorActionPreference='Stop'
$stage=Join-Path ([IO.Path]::GetTempPath()) ('LeniGallery-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force $stage,$OutputDirectory|Out-Null
try{
 $csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
 $wpf=Join-Path (Split-Path $csc) 'WPF'
 $refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
 $exe=Join-Path $stage 'LeniGallery.exe'
 & $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$exe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'Companion.cs')
 if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
 $p=Start-Process $exe -ArgumentList ('--gallery "'+$OutputDirectory+'"') -Wait -PassThru
 if($p.ExitCode -ne 0){throw 'Gallery export failed'}
 Add-Type -AssemblyName System.Drawing
 $names=@('idle','story','cello','craft','basket','dance','ice','dress','sleep','happy','hold','work')
 $bmp=New-Object System.Drawing.Bitmap 1200,990
 $g=[Drawing.Graphics]::FromImage($bmp)
 $font=New-Object Drawing.Font 'Segoe UI',14
 try{
  $g.Clear([Drawing.Color]::FromArgb(255,251,246,253))
  $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
  for($i=0;$i -lt $names.Count;$i++){
   $x=($i%4)*300;$y=[Math]::Floor($i/4)*330
   $im=[Drawing.Image]::FromFile((Join-Path $OutputDirectory ($names[$i]+'.png')))
   try{$g.DrawImage($im,[Drawing.Rectangle]::new($x,$y,300,300))}finally{$im.Dispose()}
   $label=$names[$i].Substring(0,1).ToUpper()+$names[$i].Substring(1)
   $sz=$g.MeasureString($label,$font)
   $g.DrawString($label,$font,[Drawing.Brushes]::DarkSlateGray,[float]($x+(300-$sz.Width)/2),[float]($y+300))
  }
  $bmp.Save((Join-Path $OutputDirectory 'expressions.png'),[Drawing.Imaging.ImageFormat]::Png)
 }finally{$font.Dispose();$g.Dispose();$bmp.Dispose()}
 "PASS: 12 native pose PNGs and expression atlas"
}finally{Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue}
