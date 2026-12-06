param([ValidateSet('Build','Start','Restore')][string]$Mode='Build')
$ErrorActionPreference='Stop'
$official=Join-Path $env:LOCALAPPDATA 'Programs\Ragna\Pet'
$custom=Join-Path $env:LOCALAPPDATA 'MajidPet\PreviewRuntime'
$officialScript=Join-Path $official 'RagnaPet.ps1'
$customScript=Join-Path $custom 'RagnaPet.ps1'
$ps=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
function Find-PetRunner([string]$dir) {
    $escaped=[regex]::Escape((Join-Path $dir 'StartPet.ps1'))
    @(Get-CimInstance Win32_Process | Where-Object {
        $_.Name -eq 'powershell.exe' -and $_.ProcessId -ne $PID -and $_.CommandLine -match ('-File\s+"?'+$escaped+'(?:"|\s|$)')
    })
}
function Stop-PetRunner([string]$dir) {
    foreach($p in (Find-PetRunner $dir)){Stop-Process -Id $p.ProcessId -ErrorAction Stop}
}
function Start-Official{
    Start-Process $ps -ArgumentList ('-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "'+(Join-Path $official 'StartPet.ps1')+'"') -WindowStyle Hidden
}
if($Mode -eq 'Restore'){
    Stop-PetRunner $custom
    if(-not (Find-PetRunner $official)){Start-Official}
    Write-Output 'Official Pet restored. Agent unchanged.'
    return
}
if(-not (Test-Path $officialScript)){throw 'Official Pet is not installed'}
if(Find-PetRunner $custom){throw 'Restore official Pet before rebuilding the preview'}
New-Item -ItemType Directory -Force $custom | Out-Null
# Local vendor files are never committed or uploaded.
Copy-Item -Path (Join-Path $official '*') -Destination $custom -Recurse -Force
$stockHash=(Get-FileHash $officialScript -Algorithm SHA256).Hash
& $ps -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'Skin.ps1') -Mode Apply -PetPath $customScript
if($LASTEXITCODE -ne 0){throw 'Skin build failed'}
$source=[IO.File]::ReadAllText($customScript)
# Keep official runtime receipts separate. Never assert that the modified preview
# is the signed official runtime. The original release manifest remains unmodified.
$old='$readyPath=Join-Path $petDir ''ready.signal'';Remove-Item $readyPath -Force -ErrorAction SilentlyContinue'
$new='$readyPath=Join-Path $env:LOCALAPPDATA ''MajidPet\preview-ready.signal'';Remove-Item $readyPath -Force -ErrorAction SilentlyContinue'
if(-not $source.Contains($old)){throw 'Unsupported ready path'}
$source=$source.Replace($old,$new)
$old='$runtimePath=Join-Path $petDir ''runtime.json'''
$new='$runtimePath=Join-Path $env:LOCALAPPDATA ''MajidPet\preview-runtime.json'''
if(-not $source.Contains($old)){throw 'Unsupported runtime path'}
$source=$source.Replace($old,$new)
# Startup control still refers to the official installed launcher.
$old='$launcher=Join-Path $programPetDir ''StartPet.vbs'''
$new='$launcher=Join-Path $env:LOCALAPPDATA ''Programs\Ragna\Pet\StartPet.vbs'''
if(-not $source.Contains($old)){throw 'Unsupported startup layout'}
$source=$source.Replace($old,$new)
# Yield to the official updater on any restart signal or pending request.
$old='  Poll-PetRestartRequest'
$new=@'
  if(Test-Path -LiteralPath $restartRequestPath){
    $officialRunner=Join-Path $env:LOCALAPPDATA 'Programs\Ragna\Pet\StartPet.ps1'
    $officialPs=Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $request=Read-Json $restartRequestPath
    $ver=[string]$request.version
    if($ver -notmatch '^\d+\.\d+\.\d+(?:[-+][A-Za-z0-9.-]+)?$'){$ver=$script:petRuntimeVersion}
    Start-Process $officialPs -ArgumentList ('-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "'+$officialRunner+'" -UpdatedFromAgent "'+$ver+'"') -WindowStyle Hidden
    $script:allowExit=$true
    $window.Close()
    return
  }
  Poll-PetRestartRequest
'@
if(-not $source.Contains($old)){throw 'Unsupported restart layout'}
$source=$source.Replace($old,$new)
$tokens=$null;$errors=$null
[void][System.Management.Automation.Language.Parser]::ParseInput($source,[ref]$tokens,[ref]$errors)
if($errors.Count){throw ($errors|Out-String)}
[IO.File]::WriteAllText($customScript,$source,[Text.UTF8Encoding]::new($true))
if((Get-FileHash $officialScript -Algorithm SHA256).Hash -ne $stockHash){throw 'Official file changed during build'}
Write-Output "Built local preview: $custom"
if($Mode -eq 'Build'){return}
$pending=Join-Path $env:LOCALAPPDATA 'Ragna\Pet\restart-request.json'
if(Test-Path $pending){throw 'Official update/restart pending: leaving official Pet running'}
Stop-PetRunner $official
try{
    Start-Process $ps -ArgumentList ('-NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File "'+(Join-Path $custom 'StartPet.ps1')+'"') -WindowStyle Hidden
    $ready=Join-Path $env:LOCALAPPDATA 'MajidPet\preview-ready.signal'
    $ok=$false
    for($i=0;$i -lt 30;$i++){Start-Sleep -Milliseconds 250;if((Find-PetRunner $custom) -and (Test-Path $ready) -and (Get-Item $ready).LastWriteTime -gt (Get-Date).AddSeconds(-15)){$ok=$true;break}}
    if(-not $ok){throw 'Preview did not render'}
    Write-Output 'Preview rendered. It will yield to the official Pet on the next official restart request.'
}catch{
    Stop-PetRunner $custom
    if(-not (Find-PetRunner $official)){Start-Official}
    throw
}
