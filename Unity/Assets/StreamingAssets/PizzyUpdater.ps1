param([int]$ProcessId,[string]$InstallDir,[string]$ExePath,[string]$DownloadUrl,[string]$ExpectedSha256)
$ErrorActionPreference='Stop'
$work=Join-Path $env:TEMP ('PizzyUpdate_'+[guid]::NewGuid().ToString('N'))
$zip=Join-Path $work 'update.zip'
$extract=Join-Path $work 'files'
try {
 New-Item -ItemType Directory -Force -Path $work,$extract | Out-Null
 try { Wait-Process -Id $ProcessId -Timeout 120 -ErrorAction Stop } catch { }
 if (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue) { throw 'Game is still running; update cancelled.' }
 [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12
 Invoke-WebRequest -Uri $DownloadUrl -OutFile $zip -UseBasicParsing
 $actual=(Get-FileHash -Path $zip -Algorithm SHA256).Hash.ToLowerInvariant()
 if ($actual -ne $ExpectedSha256.ToLowerInvariant()) { throw 'SHA256 verification failed. Existing game files were not changed.' }
 Expand-Archive -LiteralPath $zip -DestinationPath $extract -Force
 $newExe=Get-ChildItem -LiteralPath $extract -Filter 'Pizzy Anomaly.exe' -File -Recurse | Select-Object -First 1
 if (-not $newExe) { throw 'Pizzy Anomaly.exe was not found inside the update archive.' }
 $source=$newExe.Directory.FullName
 Get-ChildItem -LiteralPath $source -Force | ForEach-Object {
  $dest=Join-Path $InstallDir $_.Name
  if ($_.PSIsContainer) { Copy-Item -LiteralPath $_.FullName -Destination $dest -Recurse -Force }
  else { Copy-Item -LiteralPath $_.FullName -Destination $dest -Force }
 }
 Start-Process -FilePath $ExePath -WorkingDirectory $InstallDir
} catch {
 $msg=$_.Exception.Message
 try { Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.MessageBox]::Show(('Pizzy Anomaly update failed: ' + $msg + '. Your current game files were kept. Start the game again after checking your connection.'),'Pizzy Anomaly Update') | Out-Null } catch { }
 if (Test-Path $ExePath) { Start-Process -FilePath $ExePath -WorkingDirectory $InstallDir }
} finally {
 Remove-Item -LiteralPath $work -Recurse -Force -ErrorAction SilentlyContinue
}

[executed on device: DESKTOP-J3FNV3N (ff5513bb-4770-469b-87dc-d37be3ad160a)]