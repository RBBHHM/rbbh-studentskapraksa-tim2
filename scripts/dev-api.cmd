@echo off
setlocal
cd /d "%~dp0.."
set "ASPNETCORE_ENVIRONMENT=Development"
set "DOTNET_ENVIRONMENT=Development"
dotnet build "TestGenerator\TestGenerator.csproj" --configuration Debug -p:UseAppHost=false
if errorlevel 1 exit /b %errorlevel%
dotnet "TestGenerator\bin\Debug\net10.0\TestGenerator.dll" --urls http://127.0.0.1:5001
