param([ValidateSet('Apply','Restore','Check')][string]$Mode='Check',[string]$PetPath=(Join-Path $env:LOCALAPPDATA 'Programs\Ragna\Pet\RagnaPet.ps1'))
$ErrorActionPreference='Stop'
$backupDir=Join-Path $env:LOCALAPPDATA 'MajidPet\Backups'
$marker='<!-- MajidSkin v0.1: original vector artwork -->'
$utf8=New-Object System.Text.UTF8Encoding($true)
function Validate-Script([string]$source){
  $tokens=$null;$errors=$null
  $ast=[System.Management.Automation.Language.Parser]::ParseInput($source,[ref]$tokens,[ref]$errors)
  if($errors.Count){throw ($errors|Out-String)}
  $node=$ast.Find({param($n) $n -is [System.Management.Automation.Language.StringConstantExpressionAst] -and $n.Value.TrimStart().StartsWith('<Window ') -and $n.Value.Contains('AvatarCanvas')},$true)
  if(-not $node){throw 'Window XAML not found'}
  [xml]$doc=$node.Value
  Add-Type -AssemblyName PresentationFramework
  $fragment=$doc.SelectSingleNode("//*[local-name()='Canvas' and @*[local-name()='Name']='AvatarCanvas']")
  if(-not $fragment){throw 'AvatarCanvas missing'}
  $wrapper='<Viewbox xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">'+$fragment.OuterXml+'</Viewbox>'
  $view=[Windows.Markup.XamlReader]::Parse($wrapper)
  $required=@('AvatarCanvas','AvatarEyes','AvatarGaze','AvatarBlink','PupilL','PupilR','Mouth','AvatarScarf','AvatarHeadphones','AvatarCrown','AvatarGuardian','AvatarBow','PetAccessoryOverlay','AvatarWink','AvatarSparkle','PetEvolutionOverlay','AvatarHearts','Glow','MajidHairTilt','MajidHairScale','MajidHairSway','MajidSmoke','MajidBrows','MajidHighlightL','MajidHighlightR')
  foreach($name in $required){if(-not $view.FindName($name)){throw "Missing named visual: $name"}}
}
$original=[IO.File]::ReadAllText($PetPath)
if($Mode -eq 'Restore'){
  $pointer=Join-Path $backupDir 'active-backup.txt'
  if(-not $original.Contains($marker)){throw 'Current runtime has no Majid skin; refusing to overwrite an unmodified or updated Ragna runtime.'}
  if(-not(Test-Path $pointer)){throw 'Backup pointer missing'}
  $backup=Get-Content $pointer -Raw
  $backup=$backup.Trim()
  $clean=[IO.File]::ReadAllText($backup)
  Validate-Script $clean
  [IO.File]::WriteAllText($PetPath,$clean,$utf8)
  Write-Output 'Restored stock skin. Restart only the Pet.'
  return
}
if($original.Contains($marker)){Validate-Script $original;Write-Output 'Majid skin already installed and validated.';return}
$canvasStart=$original.IndexOf('<Canvas x:Name="AvatarCanvas"')
if($canvasStart -lt 0){throw 'Unsupported Ragna avatar layout'}
$start=$original.IndexOf('</Canvas.Resources>',$canvasStart)+'</Canvas.Resources>'.Length
$end=$original.IndexOf('<Canvas x:Name="AvatarScarf"',$start)
if($start -le $canvasStart -or $end -le $start){throw 'Unsupported Ragna avatar boundaries'}
$segment=$original.Substring($start,$end-$start)
if(-not($segment.Contains('x:Name="AvatarEyes"') -and $segment.Contains('x:Name="Mouth"'))){throw 'Unexpected stock layout'}
$skin=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'avatar.xaml'))
$state=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'state.ps1.txt'))
$patched=$original.Substring(0,$start)+"`r`n"+$skin+"       "+$original.Substring($end)
$stateStart=$patched.IndexOf('function Set-State(')
$hook=$patched.IndexOf('  Set-Mouth $(', $stateStart)
if($stateStart -lt 0 -or $hook -lt $stateStart){throw 'Unsupported Ragna visual-state hook'}
# Insert original functions outside the native state handler; visual callbacks only.
$patched=$patched.Insert($stateStart,$state+"\n".Replace('\n',"`n"))
$stateStart=$patched.IndexOf('function Set-State(')
$hook=$patched.IndexOf('  Set-Mouth $(', $stateStart)
$lineEnd=$patched.IndexOf("`n",$hook)
if($lineEnd -lt $hook){throw 'State hook newline missing'}
$patched=$patched.Insert($lineEnd+1,'  Set-MajidVisual $state' + "`r`n")
$appearance=$patched.IndexOf("  `$window.FindName('AvatarSparkle').Visibility=")
if($appearance -lt 0){throw 'Unsupported expression hook'}
$lineEnd=$patched.IndexOf("`n",$appearance)
$patched=$patched.Insert($lineEnd+1,'  $script:majidExpression=$expression; Set-MajidVisual $script:state $false' + "`r`n")
$motion=$patched.IndexOf("  Update-AvatarMotion")
if($motion -lt 0){throw 'Unsupported motion hook'}
$lineEnd=$patched.IndexOf("`n",$motion)
$patched=$patched.Insert($lineEnd+1,'  Update-MajidMotion' + "`r`n")
Validate-Script $patched
if($Mode -eq 'Check'){Write-Output 'PASS: PowerShell syntax, XAML and named visual contracts';return}
New-Item -ItemType Directory -Force $backupDir|Out-Null
$hash=(Get-FileHash $PetPath -Algorithm SHA256).Hash
$backup=Join-Path $backupDir ("RagnaPet-"+$hash+".ps1")
if(-not(Test-Path $backup)){Copy-Item -LiteralPath $PetPath -Destination $backup}
Set-Content -LiteralPath (Join-Path $backupDir 'active-backup.txt') -Value $backup -Encoding UTF8
[IO.File]::WriteAllText($PetPath,$patched,$utf8)
Write-Output "Installed Majid skin. Original SHA256: $hash"
