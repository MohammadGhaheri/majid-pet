param([ValidateSet('Install','Check','Uninstall')][string]$Mode='Check')
$ErrorActionPreference='Stop'
$root=Join-Path $env:LOCALAPPDATA 'MajidPet\Launcher'
$statePath=Join-Path $root 'state.json'
$task='Majid Release Launcher'
$official=Join-Path $env:LOCALAPPDATA 'Programs\Ragna\Pet'
$manifest=Join-Path $official 'pet-release.json'
$petState=Join-Path $env:LOCALAPPDATA 'Ragna\Pet'
$ps=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
function Read-Json([string]$path){try{Get-Content -LiteralPath $path -Raw|ConvertFrom-Json}catch{$null}}
function Save-State($state){$tmp="$statePath.tmp";$state|ConvertTo-Json -Depth 4|Set-Content -LiteralPath $tmp -Encoding UTF8;Move-Item -LiteralPath $tmp -Destination $statePath -Force}
function Get-VerifiedRelease{
  $m=Read-Json $manifest
  if(-not $m -or $m.version -notmatch '^\d+\.\d+\.\d+(?:[-+][A-Za-z0-9.-]+)?$'){return}
  $digest=(Get-FileHash -LiteralPath $manifest -Algorithm SHA256).Hash.ToLowerInvariant()
  $rt=Read-Json (Join-Path $petState 'runtime.json')
  if(-not $rt -or $rt.version -ne $m.version -or $rt.manifestSha256 -ne $digest){return}
  if(Test-Path (Join-Path $petState 'restart-request.json')){return}
  if([Math]::Abs(([DateTime]::UtcNow-([DateTime]$rt.heartbeatAt).ToUniversalTime()).TotalSeconds) -gt 120){return}
  $hash=(Get-FileHash -LiteralPath (Join-Path $official 'RagnaPet.ps1') -Algorithm SHA256).Hash
  if($m.files.'RagnaPet.ps1' -ne $hash -or $rt.scriptSha256 -ne $hash){return}
  $p=Get-CimInstance Win32_Process -Filter "ProcessId=$([int]$rt.pid)"
  if(-not $p -or $p.Name -ne 'powershell.exe' -or $p.CommandLine -notmatch [regex]::Escape((Join-Path $official 'StartPet.ps1'))){return}
  [pscustomobject]@{Version=[string]$m.version;Digest=$digest}
}
if($Mode -eq 'Uninstall'){
  Unregister-ScheduledTask -TaskName $task -Confirm:$false -ErrorAction SilentlyContinue
  Write-Output 'Release launcher removed. Pet and Agent unchanged.';return
}
New-Item -ItemType Directory -Force $root|Out-Null
if($Mode -eq 'Install'){
  $r=Get-VerifiedRelease
  if(-not $r){throw 'Official runtime is not yet confirmed; retry installation after the update completes.'}
  if(-not(Test-Path $statePath)){Save-State ([ordered]@{version=$r.Version;digest=$r.Digest;result='baseline';at=[DateTime]::UtcNow.ToString('o')})}
  $user=[Security.Principal.WindowsIdentity]::GetCurrent().Name
  $action=New-ScheduledTaskAction -Execute $ps -Argument ('-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "'+$PSCommandPath+'" -Mode Check')
  $atLogon=New-ScheduledTaskTrigger -AtLogOn -User $user
  $periodic=New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(1) -RepetitionInterval (New-TimeSpan -Minutes 2)
  $principal=New-ScheduledTaskPrincipal -UserId $user -LogonType Interactive -RunLevel Limited
  $settings=New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew -ExecutionTimeLimit (New-TimeSpan -Minutes 2)
  Register-ScheduledTask -TaskName $task -Action $action -Trigger @($atLogon,$periodic) -Principal $principal -Settings $settings -Description 'One optional local Majid preview per verified new Ragna Pet release; never changes official files or receipts.' -Force|Out-Null
  Write-Output "Launcher installed. Baseline $($r.Version).";return
}
$created=$false
$mutex=[Threading.Mutex]::new($true,'Local\MajidPet.ReleaseLauncher',[ref]$created)
if(-not $created){$mutex.Dispose();return}
try{
  $s=Read-Json $statePath
  if(-not $s){return}
  $r=Get-VerifiedRelease
  if(-not $r -or $s.version -eq $r.Version -or $s.digest -eq $r.Digest){return}
  # Respect disabled/hidden startup, and do not fight periodic official repair.
  $cfg=Read-Json (Join-Path $petState 'settings.json')
  if(-not $cfg -or -not $cfg.enabled -or -not $cfg.startupEnabled){return}
  Save-State ([ordered]@{version=$r.Version;digest=$r.Digest;result='attempted';at=[DateTime]::UtcNow.ToString('o')})
  try{
    & $ps -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'Preview.ps1') -Mode Start *> (Join-Path $root 'last-run.log')
    if($LASTEXITCODE -ne 0){throw 'Preview was incompatible or failed to start'}
    $result='preview-started'
  }catch{$result='failed-safe'}
  Save-State ([ordered]@{version=$r.Version;digest=$r.Digest;result=$result;at=[DateTime]::UtcNow.ToString('o')})
}finally{$mutex.ReleaseMutex();$mutex.Dispose()}
