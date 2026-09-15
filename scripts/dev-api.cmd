@echo off
setlocal
cd /d "%~dp0.."
set "ASPNETCORE_ENVIRONMENT=Development"
set "DOTNET_ENVIRONMENT=Development"
if exist "TestGenerator\.env" for /f "usebackq eol=# delims=" %%A in ("TestGenerator\.env") do set "%%A"
if /i "%~1"=="--check-config" (
  if not defined Database__ServerName (
    echo ERROR: Database__ServerName is missing.
    exit /b 1
  )
  if not defined Database__Name (
    echo ERROR: Database__Name is missing.
    exit /b 1
  )
  if not defined Database__User (
    echo ERROR: Database__User is missing.
    exit /b 1
  )
  if not defined Database__Password (
    echo ERROR: Database__Password is missing.
    exit /b 1
  )
  if /i not "%MockAuth__Enabled%"=="true" (
    if not defined Keycloak__Authority (
      echo ERROR: Keycloak__Authority is missing.
      exit /b 1
    )
    if not defined Keycloak__ClientId (
      echo ERROR: Keycloak__ClientId is missing.
      exit /b 1
    )
    if not defined Keycloak__ClientSecret (
      echo ERROR: Keycloak__ClientSecret is missing.
      exit /b 1
    )
  )
  echo Backend configuration loaded successfully.
  exit /b 0
)
dotnet build "TestGenerator\TestGenerator.csproj" --configuration Debug -p:UseAppHost=false -p:UseLocalDataCoreAssemblyName=true
if errorlevel 1 exit /b %errorlevel%
dotnet "TestGenerator\bin\Debug\net10.0\DATA_CORE.dll" --urls http://127.0.0.1:5001
