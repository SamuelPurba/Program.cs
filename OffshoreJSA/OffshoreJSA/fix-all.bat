@echo off
echo ========================================
echo FIXING OFFSHORE JSA PROJECT ERRORS
echo ========================================

echo [1] Cleaning up...
dotnet clean
rmdir /s /q bin 2>nul
rmdir /s /q obj 2>nul

echo [2] Creating minimal project...
(
echo ^<Project Sdk="Microsoft.NET.Sdk"^>
echo   ^<PropertyGroup^>
echo     ^<OutputType^>Exe^</OutputType^>
echo     ^<TargetFramework^>net8.0^</TargetFramework^>
echo     ^<Nullable^>enable^</Nullable^>
echo     ^<ImplicitUsings^>enable^</ImplicitUsings^>
echo   ^</PropertyGroup^>
echo ^</Project^>
) > OffshoreJSA.csproj

echo [3] Installing only essential packages...
dotnet add package Newtonsoft.Json --version 13.0.3
dotnet add package Spectre.Console --version 0.48.0

echo [4] Building...
dotnet build

echo [5] Running...
echo ========================================
echo IF NO ERRORS ABOVE, TRY: dotnet run
echo ========================================
pause