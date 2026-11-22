@echo off
echo ========================================================
echo   Launching Recon Media Player v0.1.0 (Alpha Build)
echo ========================================================
echo.
dotnet run --project src\ReconMediaPlayer.App\ReconMediaPlayer.App.csproj
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Build or execution failed. Ensure .NET 8 SDK is installed.
    pause
)
