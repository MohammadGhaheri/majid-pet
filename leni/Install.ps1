param(
 [ValidateSet('Build','Install','Stop','Uninstall')][string]$Mode='Build',
 [ValidatePattern('^([0-9a-f]{40}|unknown)$')][string]$Revision='unknown',
 [switch]$FromUpdater
)
$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
$src=Split-Path $PSScriptRoot -Parent
$parent=Join-Path $env:LOCALAPPDATA 'LeniPet'
$root=Join-Path $parent 'Companion'
$exe=Join-Path $root 'LeniCompanion.exe'
$task='Leni Independent Companion'
$updateTask='Leni Pet Update'
$user=[Security.Principal.WindowsIdentity]::GetCurrent().Name
$svc=New-Object -ComObject 'Schedule.Service'
$svc.Connect()
$folder=$svc.GetFolder('\')
function Find-Task($name){try{$folder.GetTask($name)}catch{if($_.Exception.HResult -eq -2147024894 -or $_.Exception.HResult -eq -2147024893){return $null};throw}}
function Get-Pet {
 @(Get-Process -Name 'LeniCompanion','LeniCompanion25D','LeniCartoon*' -ErrorAction SilentlyContinue | Where-Object {
  $_.Path -and [IO.Path]::GetDirectoryName($_.Path).Equals($root,[StringComparison]::OrdinalIgnoreCase)
 })
}
function Stop-Pet {
 $old=Find-Task $task;if($old){$old.Stop(0)}
 for($i=0;$i -lt 80 -and @(Get-Pet).Count;$i++){Start-Sleep -Milliseconds 250}
 if(@(Get-Pet).Count){throw 'Leni did not stop; close its tray application and retry'}
}
function New-Task($name,$program,$arguments,[bool]$periodic){
 $d=$svc.NewTask(0)
 $d.RegistrationInfo.Description='Independent Leni companion; official Ragna files unchanged'
 $d.Principal.UserId=$user;$d.Principal.LogonType=3;$d.Principal.RunLevel=0
 $d.Settings.Enabled=$true;$d.Settings.StartWhenAvailable=$true;$d.Settings.DisallowStartIfOnBatteries=$false;$d.Settings.StopIfGoingOnBatteries=$false;$d.Settings.MultipleInstances=2
 $d.Settings.ExecutionTimeLimit=if($periodic){'PT10M'}else{'PT0S'}
 if($periodic){$t=$d.Triggers.Create(2);$t.StartBoundary=(Get-Date).AddHours(4).ToString('yyyy-MM-ddTHH:mm:ss');$t.DaysInterval=1;$t.Repetition.Interval='PT4H';$t.Repetition.Duration='P1D'}
 else{$t=$d.Triggers.Create(9);$t.UserId=$user}
 $a=$d.Actions.Create(0);$a.Path=$program;$a.WorkingDirectory=$root;if($arguments){$a.Arguments=$arguments}
 $folder.RegisterTaskDefinition($name,$d,6,$user,$null,3,$null)
}
function Restore-Task($name,$xml){
 if($xml){$null=$folder.RegisterTask($name,$xml,6,$user,$null,3,$null)}
 else{if(Find-Task $name){$folder.DeleteTask($name,0)}}
}
if($Mode -in @('Stop','Uninstall')){
 $u=Find-Task $updateTask;if($u){$u.Stop(0)}
 Stop-Pet
 if($Mode -eq 'Uninstall'){foreach($n in @($task,$updateTask)){if(Find-Task $n){$folder.DeleteTask($n,0)}}}
 'Leni stopped. Local preferences retained; Ragna unchanged.';return
}
New-Item -ItemType Directory -Force $parent|Out-Null
$lock=[IO.File]::Open((Join-Path $parent 'install.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
$stage=Join-Path $parent ('stage-'+[guid]::NewGuid().ToString('N'))
$backup=Join-Path $parent ('rollback-'+[guid]::NewGuid().ToString('N'))
$retain=$false
try{
 New-Item -ItemType Directory -Force $stage|Out-Null
 $staged=Join-Path $stage 'LeniCompanion.exe'
 $csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
 $wpf=Join-Path (Split-Path $csc) 'WPF'
 $refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
 & $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$staged" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'Companion.cs')
 if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
 $p=Start-Process $staged -ArgumentList '--selftest' -PassThru
 if(-not $p.WaitForExit(60000)){$p.Kill();throw 'Self-test timeout'}
 if($p.ExitCode -ne 0){throw "Self-test failed: $($p.ExitCode)"}
 Get-Content (Join-Path $stage 'selftest.txt')
 if($Mode -eq 'Build'){return}
 if($Revision -eq 'unknown'){
  if((Get-Command git -ErrorAction SilentlyContinue) -and (Test-Path (Join-Path $src '.git'))){
   $rev=(& git -C $src rev-parse HEAD 2>$null);if($rev -match '^[a-f0-9]{40}$'){$Revision=$rev}
  }elseif((Split-Path $src -Leaf) -match '^majid-pet-([a-f0-9]{40})$'){$Revision=$Matches[1]}
 }
 Copy-Item (Join-Path $src 'Update-Pet.ps1') (Join-Path $stage 'Update-Pet.ps1')
 [IO.File]::WriteAllText((Join-Path $stage 'revision.txt'),$Revision)
 $managed=@('LeniCompanion.exe','Update-Pet.ps1','revision.txt')
 New-Item -ItemType Directory -Force $root,$backup|Out-Null
 $old=Find-Task $task;$oldXml=if($old){$old.Xml}else{$null}
 $oldU=Find-Task $updateTask;$oldUXml=if($oldU){$oldU.Xml}else{$null}
 $wasRunning=@(Get-Pet).Count -gt 0
 if($oldXml){[IO.File]::WriteAllText((Join-Path $backup 'old-task.xml'),$oldXml)}
 if($oldUXml){[IO.File]::WriteAllText((Join-Path $backup 'old-updater.xml'),$oldUXml)}
 foreach($f in $managed){if(Test-Path (Join-Path $root $f)){Copy-Item (Join-Path $root $f) $backup}}
 Stop-Pet
 try{
  foreach($f in $managed){Copy-Item (Join-Path $stage $f) (Join-Path $root $f) -Force}
  $null=New-Task $task $exe '' $false
  $before=Get-Date
  $null=(Find-Task $task).Run($null)
  $ok=$false
  for($i=0;$i -lt 120;$i++){
   Start-Sleep -Milliseconds 250
   $marker=Join-Path $root 'ready-pid.txt'
   if(Test-Path $marker){
    $m=Get-Item $marker;$pidText=(Get-Content $marker -Raw).Trim()
    if($m.LastWriteTime -ge $before -and (Get-Pet|Where-Object {$_.Path -eq $exe -and $_.SessionId -ne 0 -and $_.Id.ToString() -eq $pidText -and $_.Responding})){
     Start-Sleep -Seconds 1
     if(Get-Pet|Where-Object {$_.Path -eq $exe -and $_.Id.ToString() -eq $pidText -and $_.Responding}){$ok=$true;break}
    }
   }
  }
  if(-not $ok){throw 'Leni failed interactive startup verification'}
  if(-not $FromUpdater -or -not $oldU){
   $ps=Join-Path $env:WINDIR 'System32\WindowsPowerShell\v1.0\powershell.exe'
   $args='-NoProfile -NonInteractive -WindowStyle Hidden -ExecutionPolicy Bypass -File "'+(Join-Path $root 'Update-Pet.ps1')+'" -Character Leni'
   $null=New-Task $updateTask $ps $args $true
  }
  "PASS Leni running; revision=$Revision"
 }catch{
  $failure=$_;$retain=$true
  Stop-Pet
  foreach($f in $managed){
   $saved=Join-Path $backup $f;$dest=Join-Path $root $f
   if(Test-Path $saved){Copy-Item $saved $dest -Force}else{Remove-Item -LiteralPath $dest -ErrorAction SilentlyContinue}
  }
  Restore-Task $task $oldXml
  if(-not $FromUpdater){Restore-Task $updateTask $oldUXml}
  if($wasRunning -and $oldXml){$null=(Find-Task $task).Run($null)}
  throw $failure
 }
}finally{
 $lock.Dispose()
 foreach($dir in @($stage)+$(if(-not $retain){@($backup)}else{@()})){if(Test-Path -LiteralPath $dir){Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue}}
}
