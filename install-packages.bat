@echo off
echo ====================================
echo  INSTALLING OFFSHORE JSA PACKAGES
echo ====================================

echo [1] Creating project file...
if exist JSAMonitoringOffshore.csproj (
    echo Project file already exists.
) else (
    copy con JSAMonitoringOffshore.csproj
)

echo [2] Restoring NuGet packages...
dotnet restore

echo [3] Installing specific packages...
REM Core packages
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0

REM AI/ML packages
dotnet add package Microsoft.ML --version 3.0.0
dotnet add package Microsoft.ML.Vision --version 3.0.0

REM IoT packages
dotnet add package MQTTnet --version 4.3.6.4

REM Computer Vision packages
dotnet add package OpenCvSharp4 --version 4.10.0.20241108
dotnet add package OpenCvSharp4.runtime.win --version 4.10.0.20241108

REM Other packages
dotnet add package Newtonsoft.Json --version 13.0.3
dotnet add package Spectre.Console --version 0.48.0

echo [4] Building solution...
dotnet build

echo [5] Downloading OpenCV Haar Cascade file...
powershell -Command "Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml' -OutFile 'haarcascade_frontalface_default.xml'"

echo ====================================
echo  INSTALLATION COMPLETE!
echo  Run: dotnet run
echo ====================================
pause