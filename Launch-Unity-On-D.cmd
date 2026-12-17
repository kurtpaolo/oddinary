@echo off
setlocal

set "UNITY_DATA=D:\Dream Game\UnityData"
set "TEMP=%UNITY_DATA%\Temp"
set "TMP=%UNITY_DATA%\Temp"
set "UPM_CACHE_ROOT=%UNITY_DATA%\UPM_Cache"
set "ASSETSTORE_CACHE_PATH=%UNITY_DATA%\AssetStore"
set "BEE_CACHE_DIRECTORY=%UNITY_DATA%\BeeCache"

if not exist "%TEMP%" mkdir "%TEMP%"

set "UNITY_EXE=D:\Dream Game\6000.3.30f1\Editor\Unity.exe"
set "UNITY_COM=D:\Dream Game\6000.3.30f1\Editor\Unity.com"

if "%~1"=="" (
    echo Launching Unity 6000.3.30f1 with TEMP and caches on D:\Dream Game\UnityData ...
    start "" "%UNITY_EXE%"
) else (
    "%UNITY_COM%" %*
)
