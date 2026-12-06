param([ValidateSet('Build','Install','Stop','Uninstall')][string]$Mode='Build',[ValidateSet('Majid','Eskandar')][string]$Character='Majid')
$ErrorActionPreference='Stop'
$root=Join-Path $env:LOCALAPPDATA ($Character+'Pet\Companion')
$exe=Join-Path $root ($Character+'Companion.exe')
$task=($Character+' Independent Companion')
function Stop-Companion {
 Stop-ScheduledTask -TaskName $task -ErrorAction SilentlyContinue
 Get-Process -Name ($Character+'Companion') -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $exe} | Stop-Process -ErrorAction SilentlyContinue
}
if($Mode -in @('Stop','Uninstall')){
 Stop-Companion
 if($Mode -eq 'Uninstall'){Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue}
 ($Character+' stopped. Ragna unchanged.');return
}
Stop-Companion
New-Item -ItemType Directory -Force $root|Out-Null
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf=Join-Path (Split-Path $csc) 'WPF'
$refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
$defines=@(); if($Character -eq 'Eskandar'){$defines+= '/define:ESKANDAR'}
& $csc @defines /nologo /target:winexe /optimize+ "/out:$exe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Management.dll (Join-Path $PSScriptRoot 'Companion.cs')
if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
$skin=if($Character -eq 'Eskandar'){'eskandar.xaml'}else{'avatar.xaml'}
Copy-Item (Join-Path $PSScriptRoot $skin) (Join-Path $root 'avatar.xaml') -Force
$langs=if($Character -eq 'Eskandar'){@('fa','az','en')}else{@('fa','en')}
foreach($lang in $langs){
 $pack=if($Character -eq 'Eskandar'){"eskandar.$lang.json"}else{"personality.$lang.json"}
 Copy-Item (Join-Path $PSScriptRoot $pack) (Join-Path $root "personality.$lang.default.json") -Force
}
$p=Start-Process $exe -ArgumentList '--selftest' -Wait -PassThru
if($p.ExitCode -ne 0){throw 'Avatar self-test failed'}
'PASS build and XAML test'
if($Mode -eq 'Build'){return}
# The two old approaches would compete with the official Pet.
if($Character -eq 'Majid'){
foreach($old in @('Majid Release Launcher','Majid Skin Manager')){
 Stop-ScheduledTask -TaskName $old -ErrorAction SilentlyContinue
 Unregister-ScheduledTask -TaskName $old -Confirm:$false -ErrorAction SilentlyContinue
}
Get-Process MajidSkinManager -ErrorAction SilentlyContinue|Stop-Process -ErrorAction SilentlyContinue
# Restore the official Pet only if a previous local preview is actually running.
$preview=Get-CimInstance Win32_Process | Where-Object {$_.Name -eq 'powershell.exe' -and $_.ProcessId -ne $PID -and $_.CommandLine -match 'MajidPet\\PreviewRuntime\\StartPet\.ps1'}
if($preview){& (Join-Path $PSScriptRoot 'Preview.ps1') -Mode Restore}
}
$user=[Security.Principal.WindowsIdentity]::GetCurrent().Name
$a=New-ScheduledTaskAction -Execute $exe
$t=New-ScheduledTaskTrigger -AtLogOn -User $user
$principal=New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Limited
$s=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -ExecutionTimeLimit ([TimeSpan]::Zero)
Register-ScheduledTask -TaskName $task -Action $a -Trigger $t -Principal $principal -Settings $s -Description ('Independent '+$Character+' companion; official Ragna Pet stays running') -Force|Out-Null
Remove-Item (Join-Path $root 'ready.txt') -ErrorAction SilentlyContinue
Start-ScheduledTask -TaskName $task
for($i=0;$i -lt 24;$i++){Start-Sleep -Milliseconds 250;if(Test-Path (Join-Path $root 'ready.txt')){break}}
if(-not(Get-Process -Name ($Character+'Companion') -ErrorAction SilentlyContinue) -or -not(Test-Path (Join-Path $root 'ready.txt'))){throw 'Companion failed to render'}
'PASS independent companion running'
