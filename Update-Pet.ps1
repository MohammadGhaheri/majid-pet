param([Parameter(Mandatory=$true)][ValidateSet('Majid','Eskandar','Leni')][string]$Character,[switch]$CheckOnly)
$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
$root=Join-Path $env:LOCALAPPDATA ($Character+'Pet\Companion')
$repo='MohammadGhaheri/majid-pet'
$log=Join-Path $root 'update.log'
function Log($message){Add-Content -LiteralPath $log -Value ("{0:o} {1}" -f [DateTime]::UtcNow,$message) -Encoding UTF8}
if(-not(Test-Path $root)){return}
$mutex=New-Object System.Threading.Mutex($false,('Local\'+$Character+'Pet.Updater'))
$own=$false;$tmp=$null
try{
 $own=$mutex.WaitOne(0);if(-not $own){return}
 $pref=Join-Path $root 'auto-update.json'
 if(Test-Path $pref){try{if((Get-Content $pref -Raw|ConvertFrom-Json).enabled -eq $false){Log 'Disabled by user';return}}catch{Log 'Invalid preferences; skipped';return}}
 $exe=Join-Path $root ($Character+'Companion.exe')
 if(-not $CheckOnly -and -not(Get-Process -Name ($Character+'Companion') -ErrorAction SilentlyContinue|Where-Object {$_.Path -eq $exe})){Log 'Pet not running; skipped';return}
 [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
 $headers=@{'User-Agent'='MajidPetUpdater/1.0';'Accept'='application/vnd.github+json'}
 $head=Invoke-RestMethod -Uri "https://api.github.com/repos/$repo/commits/main" -Headers $headers -TimeoutSec 30
 $sha=[string]$head.sha
 if($sha -notmatch '^[a-f0-9]{40}$'){throw 'Invalid GitHub commit'}
 $current='unknown';$rev=Join-Path $root 'revision.txt'
 if(Test-Path $rev){$current=(Get-Content $rev -Raw).Trim()}
 if($sha -eq $current){Log "Current $sha";"CURRENT=$sha";return}
 Log "Update available $current -> $sha";"AVAILABLE=$sha"
 if($CheckOnly){return}
 $tmp=Join-Path ([IO.Path]::GetTempPath()) ('PetUpdate-'+[guid]::NewGuid().ToString('N'))
 New-Item -ItemType Directory -Path $tmp|Out-Null
 $zip=Join-Path $tmp 'source.zip'
 Invoke-WebRequest -UseBasicParsing -Uri "https://codeload.github.com/$repo/zip/$sha" -OutFile $zip -TimeoutSec 60
 if((Get-Item $zip).Length -gt 100MB){throw 'Archive exceeds size limit'}
 Expand-Archive -LiteralPath $zip -DestinationPath $tmp
 $src=Join-Path $tmp ('majid-pet-'+$sha)
 foreach($f in @('Companion.ps1','Companion.cs','Update-Pet.ps1','LICENSE')){if(-not(Test-Path (Join-Path $src $f))){throw "Missing $f"}}
 # Recheck the local opt-out immediately before installing.
 if(Test-Path $pref){if((Get-Content $pref -Raw|ConvertFrom-Json).enabled -eq $false){Log 'Disabled before installation';return}}
 & powershell -NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -File (Join-Path $src 'Companion.ps1') -Mode Install -Character $Character -Revision $sha -FromUpdater
 if($LASTEXITCODE -ne 0){throw "Installer exit $LASTEXITCODE"}
 if((Get-Content $rev -Raw).Trim() -ne $sha){throw 'Revision verification failed'}
 Log "Installed $sha"
}catch{Log ("ERROR "+$_.Exception.Message);Write-Error $_.Exception.Message;exit 1}
finally{if($tmp -and (Test-Path -LiteralPath $tmp)){Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue};if($own){$mutex.ReleaseMutex()};$mutex.Dispose()}
