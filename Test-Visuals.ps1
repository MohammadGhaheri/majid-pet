$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationFramework
$stockPath=Join-Path $env:LOCALAPPDATA 'Programs\Ragna\Pet\RagnaPet.ps1'
$stock=[IO.File]::ReadAllText($stockPath)
$start=$stock.IndexOf('<Canvas x:Name="AvatarCanvas"')
$bodyStart=$stock.IndexOf('</Canvas.Resources>',$start)+'</Canvas.Resources>'.Length
$bodyEnd=$stock.IndexOf('<Canvas x:Name="AvatarScarf"',$bodyStart)
$end=$stock.IndexOf('</Canvas></Viewbox>',$bodyEnd)+'</Canvas>'.Length
$skin=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'avatar.xaml'))
$markup='<Viewbox xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">'+$stock.Substring($start,$bodyStart-$start)+$skin+$stock.Substring($bodyEnd,$end-$bodyEnd)+'</Viewbox>'
$window=[Windows.Markup.XamlReader]::Parse($markup)
$script:avatarMotion=$true
. ([scriptblock]::Create([IO.File]::ReadAllText((Join-Path $PSScriptRoot 'state.ps1.txt'))))
foreach($state in @('idle','working','deploying','connecting','pairing','approval_needed','warning','error','offline','unlinked','success','petted')){
  Set-MajidVisual $state
  if($window.FindName('AvatarHearts').Opacity -ne 0){throw 'Heart not hidden'}
  Write-Output "PASS $state"
}
$script:avatarMotion=$false
Set-MajidVisual 'error'
if($window.FindName('MajidSmoke').Visibility -ne 'Collapsed'){throw 'Reduced motion failed'}
Write-Output 'PASS reduced motion'
