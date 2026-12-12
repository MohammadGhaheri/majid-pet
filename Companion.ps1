param(
 [ValidateSet('Build','Install','Stop','Uninstall')][string]$Mode='Build',
 [ValidateSet('Majid','Eskandar','Leni')][string]$Character='Majid',
 [ValidatePattern('^([0-9a-f]{40}|unknown)$')][string]$Revision='unknown',
 [switch]$FromUpdater
)
$ErrorActionPreference='Stop'
# Leni remains gated until its verified source and migration are imported.
if($Character -eq 'Leni'){throw 'Leni integration is not yet released; existing installations are unchanged.'}
$ProgressPreference='SilentlyContinue'
$parent=Join-Path $env:LOCALAPPDATA ($Character+'Pet')
$root=Join-Path $parent 'Companion'
$exe=Join-Path $root ($Character+'Companion.exe')
$task=$Character+' Independent Companion'
$updateTask=$Character+' Pet Update'
$updater=Join-Path $root 'Update-Pet.ps1'
function Get-Pet {
 @(Get-Process -Name ($Character+'Companion') -ErrorAction SilentlyContinue|Where-Object {$_.Path -eq $exe})
}
function Stop-Pet {
 Stop-ScheduledTask -TaskName $task -ErrorAction SilentlyContinue
 Get-Pet|Stop-Process -ErrorAction SilentlyContinue
 for($i=0;$i -lt 40 -and @(Get-Pet).Count;$i++){Start-Sleep -Milliseconds 250}
 if(@(Get-Pet).Count){throw 'Pet did not stop'}
}
function Start-Verified {
 Remove-Item (Join-Path $root 'ready.txt'),(Join-Path $root 'ready-pid.txt') -ErrorAction SilentlyContinue
 Start-ScheduledTask -TaskName $task
 for($i=0;$i -lt 120;$i++){
  Start-Sleep -Milliseconds 250
  $p=@(Get-Pet)
  $ready=Join-Path $root 'ready-pid.txt'
  if($p.Count -gt 0 -and (Test-Path $ready)){
   $pidText=(Get-Content $ready -Raw).Trim()
   if($p|Where-Object {$_.Id.ToString() -eq $pidText -and $_.Responding}){
    Start-Sleep -Milliseconds 1000
    if(Get-Pet|Where-Object {$_.Id.ToString() -eq $pidText -and $_.Responding}){return}
   }
  }
 }
 throw 'New Pet failed startup verification'
}
if($Mode -in @('Stop','Uninstall')){
 Stop-ScheduledTask -TaskName $updateTask -ErrorAction SilentlyContinue
 Stop-Pet
 if($Mode -eq 'Uninstall'){
  Unregister-ScheduledTask -TaskName $updateTask -Confirm:$false -ErrorAction SilentlyContinue
  Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue
 }
 "$Character stopped. Ragna unchanged.";return
}
New-Item -ItemType Directory -Force $parent|Out-Null
$lock=[IO.File]::Open((Join-Path $parent 'install.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
$stage=Join-Path $parent ('stage-'+[guid]::NewGuid().ToString('N'))
$backup=Join-Path $parent ('rollback-'+[guid]::NewGuid().ToString('N'))
$retainBackup=$false
try{
 New-Item -ItemType Directory -Force $stage|Out-Null
 $stagedExe=Join-Path $stage ($Character+'Companion.exe')
 $csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
 $wpf=Join-Path (Split-Path $csc) 'WPF'
 $refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
 $defines=@();if($Character -eq 'Eskandar'){$defines+= '/define:ESKANDAR'}
 & $csc @defines /nologo /target:winexe /optimize+ /codepage:65001 "/out:$stagedExe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Management.dll (Join-Path $PSScriptRoot 'Companion.cs')
 if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
 $skin=if($Character -eq 'Eskandar'){'eskandar.xaml'}else{'avatar.xaml'}
 Copy-Item (Join-Path $PSScriptRoot $skin) (Join-Path $stage 'avatar.xaml')
 $langs=if($Character -eq 'Eskandar'){@('fa','az','en')}else{@('fa','en')}
 foreach($lang in $langs){
  $pack=if($Character -eq 'Eskandar'){"eskandar.$lang.json"}else{"personality.$lang.json"}
  Copy-Item (Join-Path $PSScriptRoot $pack) (Join-Path $stage "personality.$lang.default.json")
 }
 Copy-Item (Join-Path $PSScriptRoot 'Update-Pet.ps1') (Join-Path $stage 'Update-Pet.ps1')
 $p=Start-Process $stagedExe -ArgumentList ('--selftest "'+$stage+'"') -PassThru
 if(-not $p.WaitForExit(60000)){$p.Kill();throw 'Self-test timed out'}
 if($p.ExitCode -ne 0){$err=Get-Content (Join-Path $stage 'selftest-error.txt') -Raw -ErrorAction SilentlyContinue;throw "Staged self-test failed: $err"}
 'PASS staged build, avatar and tray icon tests'
 if($Mode -eq 'Build'){return}
 if($Revision -eq 'unknown'){
  if((Get-Command git -ErrorAction SilentlyContinue) -and (Test-Path (Join-Path $PSScriptRoot '.git'))){
   $rev=(& git -C $PSScriptRoot rev-parse HEAD 2>$null)
   if($rev -match '^[0-9a-f]{40}$'){$Revision=$rev}
  }elseif((Split-Path $PSScriptRoot -Leaf) -match '^majid-pet-([a-f0-9]{40})$'){$Revision=$Matches[1]}
 }
 [IO.File]::WriteAllText((Join-Path $stage 'revision.txt'),$Revision)
 $managed=@(Get-ChildItem -LiteralPath $stage -File | Where-Object {$_.Name -ne 'selftest-error.txt'}|Select-Object -ExpandProperty Name)
 New-Item -ItemType Directory -Force $root,$backup|Out-Null
 $existingTask=Get-ScheduledTask -TaskName $task -ErrorAction SilentlyContinue
 $hadExe=Test-Path $exe
 foreach($file in $managed){$old=Join-Path $root $file;if(Test-Path $old){Copy-Item -LiteralPath $old -Destination $backup}}
 Stop-Pet
 try{
  foreach($file in $managed){Copy-Item -LiteralPath (Join-Path $stage $file) -Destination (Join-Path $root $file) -Force}
  $user=[Security.Principal.WindowsIdentity]::GetCurrent().Name
  $principal=New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Limited
  $settings=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -ExecutionTimeLimit ([TimeSpan]::Zero)
  $a=New-ScheduledTaskAction -Execute $exe
  $t=New-ScheduledTaskTrigger -AtLogOn -User $user
  if(-not $FromUpdater -or -not $existingTask){Register-ScheduledTask -TaskName $task -Action $a -Trigger $t -Principal $principal -Settings $settings -Description ('Independent '+$Character+' companion; official Ragna Pet stays running') -Force|Out-Null}
  Start-Verified
  if(-not $FromUpdater){
   $ps=Join-Path $env:WINDIR 'System32\WindowsPowerShell\v1.0\powershell.exe'
   $ua=New-ScheduledTaskAction -Execute $ps -Argument ('-NoProfile -NonInteractive -WindowStyle Hidden -ExecutionPolicy Bypass -File "'+$updater+'" -Character '+$Character)
   $ut=New-ScheduledTaskTrigger -Once -At (Get-Date).AddHours(4) -RepetitionInterval (New-TimeSpan -Hours 4) -RepetitionDuration (New-TimeSpan -Days 3650)
   $us=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -ExecutionTimeLimit (New-TimeSpan -Minutes 10)
   Register-ScheduledTask -TaskName $updateTask -Action $ua -Trigger $ut -Principal $principal -Settings $us -Description ('Check trusted GitHub repository every four hours for '+$Character) -Force|Out-Null
  }
  "PASS $Character running; revision=$Revision"
 }catch{
  $failure=$_; $retainBackup=$true
  Stop-Pet
  foreach($file in $managed){
   $old=Join-Path $backup $file;$dest=Join-Path $root $file
   if(Test-Path $old){Copy-Item -LiteralPath $old -Destination $dest -Force}else{Remove-Item -LiteralPath $dest -ErrorAction SilentlyContinue}
  }
  if($hadExe -and $existingTask){Start-ScheduledTask -TaskName $task; 'ROLLBACK previous files restored and restart requested'}
  elseif(-not $existingTask){Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue}
  throw $failure
 }
}finally{
 $lock.Dispose()
 foreach($dir in @($stage)+$(if(-not $retainBackup){@($backup)}else{@()})){if(Test-Path -LiteralPath $dir){Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue}}
}
