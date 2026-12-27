param([string]$Project=(Join-Path $PSScriptRoot 'Game'),[string]$Log=(Join-Path $PSScriptRoot 'Builds\Breakout-Islands\Android\v1.3.5-release.log'),[switch]$ApkOnly)
$ErrorActionPreference='Stop'
$previousMode=$env:BREAKOUT_APK_ONLY
$editor='C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor'
$keyDir=Join-Path $env:LOCALAPPDATA 'BreakoutSigning'
$vault=Join-Path $keyDir 'unlock.dpapi'
$keyFile=Join-Path $keyDir 'breakout-upload.p12'
if(!(Test-Path $keyFile) -or !(Test-Path $vault)){throw 'Restore the original release key and its encrypted password before building.'}
$unlock=Join-Path $keyDir ([Guid]::NewGuid().ToString('N')+'.tmp')
try{
    $secret=Get-Content -LiteralPath $vault -Raw | ForEach-Object {ConvertTo-SecureString $_.Trim()}
    [IO.File]::WriteAllText($unlock,[Net.NetworkCredential]::new('',$secret).Password)
    $env:BREAKOUT_UNLOCK_FILE=$unlock
    $env:DHAKA_ANDROID_BUILD=Join-Path $PSScriptRoot 'Builds\Breakout-Islands\Android\Breakout-v1.3.5.apk'
    $env:BREAKOUT_APK_ONLY=if($ApkOnly){"1"}else{"0"}
    $expected=if($ApkOnly){1}else{2}
    New-Item -ItemType Directory -Path (Split-Path -Parent $Log) -Force | Out-Null
    $process=Start-Process "$editor\Unity.exe" -ArgumentList ('-batchmode -nographics -quit -buildTarget Android -projectPath "'+$Project+'" -executeMethod PolishReleaseCheck.BuildAndroid -logFile "'+$Log+'"') -WindowStyle Hidden -PassThru -Wait
    if($process.ExitCode -ne 0 -or @(Select-String -LiteralPath $Log -Pattern '^CHAPTER_RELEASE_PASSED ').Count -ne $expected){throw "Check $Log"}
}finally{
    $env:BREAKOUT_APK_ONLY=$previousMode
    if(Test-Path -LiteralPath $unlock){Remove-Item -LiteralPath $unlock}
    Remove-Item Env:BREAKOUT_UNLOCK_FILE -ErrorAction SilentlyContinue
    Remove-Item Env:DHAKA_ANDROID_BUILD -ErrorAction SilentlyContinue
}
