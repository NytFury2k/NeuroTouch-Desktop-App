#!/usr/bin/env powershell

# Rebuild and Test NeuroAppp with Fixed Console Logging
# This script rebuilds the application and provides guidance for testing the console logging

Write-Host "=== NeuroAppp Console Logging Fix - Rebuild Script ===" -ForegroundColor Green
Write-Host ""

# Navigate to project directory
$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "Cleaning previous build..." -ForegroundColor Yellow
dotnet clean

Write-Host "Building NeuroAppp with console logging fixes..." -ForegroundColor Yellow
dotnet build --configuration Debug

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "=== TESTING INSTRUCTIONS ===" -ForegroundColor Cyan
    Write-Host "1. Run the application from the Debug folder"
    Write-Host "2. Watch for the console window to appear immediately on startup"
    Write-Host "3. You should see these test messages:"
    Write-Host "   - Console allocation message in Program.cs"
    Write-Host "   - LoggerConfig initialization test message"
    Write-Host "   - Serilog initialization message"
    Write-Host "4. After logging in, navigate to HomeForm"
    Write-Host "5. You should see HomeForm constructor logging"
    Write-Host "6. Click any button to see button click logging"
    Write-Host ""
    Write-Host "=== WHAT TO LOOK FOR ===" -ForegroundColor Yellow
    Write-Host "✅ Console window appears immediately"
    Write-Host "✅ 'CONSOLE TEST' messages appear"
    Write-Host "✅ Serilog timestamp messages with [INFO] or [DBG] prefixes"
    Write-Host "✅ HomeForm constructor message when main window loads"
    Write-Host "✅ Button click messages when you interact with the UI"
    Write-Host ""
    Write-Host "Starting application..." -ForegroundColor Green
    
    # Run the application
    & ".\bin\Debug\net8.0-windows\NeuroAppp.exe"
} else {
    Write-Host "❌ Build failed. Please check for compilation errors." -ForegroundColor Red
}

Read-Host "Press Enter to exit"
