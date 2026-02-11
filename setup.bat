@echo off
echo ============================================
echo  Personal Finance Tracker - Setup Script
echo ============================================
echo.

echo Checking .NET SDK...
dotnet --version
if %errorlevel% neq 0 (
    echo ERROR: .NET SDK not found!
    echo Please install .NET 10 SDK from https://dotnet.microsoft.com/
    pause
    exit /b 1
)
echo ✓ .NET SDK found
echo.

echo Checking SQL Server LocalDB...
sqllocaldb info
if %errorlevel% neq 0 (
    echo ERROR: SQL Server LocalDB not found!
    echo Please install SQL Server LocalDB
    echo Download from: https://aka.ms/sqllocaldb
    pause
    exit /b 1
)
echo ✓ SQL Server LocalDB found
echo.

echo Starting LocalDB instance...
sqllocaldb start MSSQLLocalDB
if %errorlevel% neq 0 (
    echo Creating LocalDB instance...
    sqllocaldb create MSSQLLocalDB
    sqllocaldb start MSSQLLocalDB
)
echo ✓ LocalDB is running
echo.

echo Restoring NuGet packages...
dotnet restore
if %errorlevel% neq 0 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)
echo ✓ Packages restored
echo.

echo Building solution...
dotnet build --configuration Release
if %errorlevel% neq 0 (
    echo ERROR: Build failed
    pause
    exit /b 1
)
echo ✓ Build successful
echo.

echo ============================================
echo  Setup Complete!
echo ============================================
echo.
echo To run the application:
echo   1. Open solution in Visual Studio
echo   2. Press F5 to run
echo.
echo Or run from command line:
echo   dotnet run
echo.
pause
