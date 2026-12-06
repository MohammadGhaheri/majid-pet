param([ValidateSet('Build','Install','Stop','Uninstall')][string]$Mode='Build')
$ErrorActionPreference='Stop'
$root=Join-Path $env:LOCALAPPDATA 'MajidPet\Companion'
$exe=Join-Path $root 'MajidCompanion.exe'
$task='Majid Independent Companion'
function Stop-Companion {
 Stop-ScheduledTask -TaskName $task -ErrorAction SilentlyContinue
 Get-Process -Name MajidCompanion -ErrorAction SilentlyContinue | Where-Object {$_.Path -eq $exe} | Stop-Process -ErrorAction SilentlyContinue
}
if($Mode -in @('Stop','Uninstall')){
 Stop-Companion
 if($Mode -eq 'Uninstall'){Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue}
 'Majid stopped. Ragna unchanged.';return
}
Stop-Companion
New-Item -ItemType Directory -Force $root|Out-Null
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$wpf=Join-Path (Split-Path $csc) 'WPF'
$refs=@('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')|ForEach-Object {'/r:'+(Join-Path $wpf $_)}
& $csc /nologo /target:winexe /optimize+ "/out:$exe" @refs /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Management.dll (Join-Path $PSScriptRoot 'Companion.cs')
if($LASTEXITCODE -ne 0){throw 'Compilation failed'}
Copy-Item (Join-Path $PSScriptRoot 'avatar.xaml') (Join-Path $root 'avatar.xaml') -Force
foreach($lang in @('fa','en')){
 Copy-Item (Join-Path $PSScriptRoot "personality.$lang.json") (Join-Path $root "personality.$lang.default.json") -Force
}
$p=Start-Process $exe -ArgumentList '--selftest' -Wait -PassThru
if($p.ExitCode -ne 0){throw 'Avatar self-test failed'}
'PASS build and XAML test'
if($Mode -eq 'Build'){return}
# The two old approaches would compete with the official Pet.
foreach($old in @('Majid Release Launcher','Majid Skin Manager')){
 Stop-ScheduledTask -TaskName $old -ErrorAction SilentlyContinue
 Unregister-ScheduledTask -TaskName $old -Confirm:$false -ErrorAction SilentlyContinue
}
Get-Process MajidSkinManager -ErrorAction SilentlyContinue|Stop-Process -ErrorAction SilentlyContinue
# Restore the official Pet only if a previous local preview is actually running.
$preview=Get-CimInstance Win32_Process | Where-Object {$_.Name -eq 'powershell.exe' -and $_.ProcessId -ne $PID -and $_.CommandLine -match 'MajidPet\\PreviewRuntime\\StartPet\.ps1'}
if($preview){& (Join-Path $PSScriptRoot 'Preview.ps1') -Mode Restore}
$user=[Security.Principal.WindowsIdentity]::GetCurrent().Name
$a=New-ScheduledTaskAction -Execute $exe
$t=New-ScheduledTaskTrigger -AtLogOn -User $user
$principal=New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Limited
$s=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -ExecutionTimeLimit ([TimeSpan]::Zero)
Register-ScheduledTask -TaskName $task -Action $a -Trigger $t -Principal $principal -Settings $s -Description 'Independent Majid companion; official Ragna Pet stays running' -Force|Out-Null
Remove-Item (Join-Path $root 'ready.txt') -ErrorAction SilentlyContinue
Start-ScheduledTask -TaskName $task
for($i=0;$i -lt 24;$i++){Start-Sleep -Milliseconds 250;if(Test-Path (Join-Path $root 'ready.txt')){break}}
if(-not(Get-Process MajidCompanion -ErrorAction SilentlyContinue) -or -not(Test-Path (Join-Path $root 'ready.txt'))){throw 'Companion failed to render'}
'PASS independent companion running'
