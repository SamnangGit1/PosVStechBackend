@echo off
title BACKEND AUTO UPDATE

echo ================================
echo BACKEND AUTO UPDATE STARTED
echo ================================

cd /d %~dp0

echo [1/6] Stashing local changes...
git stash push -u -m "auto-update-stash"

echo [2/6] Pulling latest backend code...
git pull origin main
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERROR] Git pull failed!
    echo Please check your internet connection and Git configuration.
    pause
    exit /b 1
)

echo [3/6] Stopping backend containers...
docker compose down
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Docker compose down failed!
    pause
    exit /b 1
)

echo [4/6] Rebuilding backend containers...
docker compose build
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Docker build failed!
    pause
    exit /b 1
)

echo [5/6] Starting backend containers...
docker compose up -d
if %ERRORLEVEL% NEQ 0 (
    echo [ERROR] Docker compose up failed!
    pause
    exit /b 1
)

echo [6/6] Backend status...
docker compose ps

echo ================================
echo BACKEND UPDATE COMPLETE
echo ================================
echo ASP.NET API has been updated and restarted.
pause
exit /b 0
