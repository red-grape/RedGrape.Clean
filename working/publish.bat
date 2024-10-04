@echo off  
dotnet pack


setlocal enabledelayedexpansion  

set "folderPath=.\bin\Release" 
set "latestPackage="  
set "latestVersion="  

REM Loop through .nupkg files matching the pattern  
for %%f in ("%folderPath%\RedGrape.Templates.*.nupkg") do (  
    REM Extract version number from the filename  
    for /f "tokens=2 delims=." %%v in ("%%~nf") do (  
        set "version=%%~nf"  
        set "version=!version:~15!"  REM Removes the prefix 'RedGrape.Templates.'  
        
        REM Check if the current version is greater than the latest version found  
        if "!latestVersion!"=="" (  
            set "latestVersion=!version!"  
            set "latestPackage=%%f"  
        ) else (  
            call :CompareVersions "!latestVersion!" "!version!"  
            if errorlevel 1 (  
                set "latestVersion=!version!"  
                set "latestPackage=%%f"  
            )  
        )  
    )  
)  

dotnet nuget push %latestPackage% -k %NUGET_API_KEY% -s https://api.nuget.org/v3/index.json --skip-duplicate

pause