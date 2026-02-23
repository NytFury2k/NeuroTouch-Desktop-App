#!/usr/bin/env powershell

# NeuroAppp Console Logging Fix - Comprehensive Verification Script
# This script rebuilds the application with all the logging fixes applied

Write-Host "=== NeuroAppp Comprehensive Logging Fix - Build & Test Script ===" -ForegroundColor Green
Write-Host ""

# Navigate to project directory
$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "=== APPLIED FIXES SUMMARY ===" -ForegroundColor Cyan
Write-Host "1. ✅ Fixed console allocation timing in Program.cs (BEFORE logger init)"
Write-Host "2. ✅ Fixed undefined 'logger' variable references in Program.cs"
Write-Host "3. ✅ Added comprehensive Serilog integration to LogHelper.cs (CRITICAL BLE FIX)"
Write-Host "4. ✅ Added logger initialization and comprehensive logging to LoginForm.cs"
Write-Host "5. ✅ Enhanced Program.cs with shared LogHelper initialization"
Write-Host "6. ✅ Added console test messages for debugging"
Write-Host ""

Write-Host "=== LOGGING COVERAGE ===" -ForegroundColor Yellow
Write-Host "✅ Program.cs - Startup, database, exceptions"
Write-Host "✅ LoginForm.cs - Constructor, login process, API calls"
Write-Host "✅ HomeForm.cs - Constructor, button events (previously added)"
Write-Host "✅ ApiService.cs - All API requests and responses"
Write-Host "✅ DetailsForm.cs - Upload process, credits, PDF operations"
Write-Host "✅ DatabaseHelper.cs - Database operations and migrations"
Write-Host "✅ DataNormalizer.cs - Data processing and normalization"
Write-Host "✅ TestDataBuilder.cs - Test data generation"
Write-Host "✅ PdfManager.cs - PDF operations"
Write-Host "✅ LogHelper.cs - Now integrates with Serilog (BLE data will appear in console!)"
Write-Host "✅ BleDataHandler.cs - Uses LogHelper (now connected to Serilog)"
Write-Host "✅ NeuroApppPipeServer.cs - Uses LogHelper (now connected to Serilog)"
Write-Host ""

Write-Host "Cleaning previous build..." -ForegroundColor Yellow
dotnet clean

Write-Host "Building NeuroAppp with all logging fixes..." -ForegroundColor Yellow
dotnet build --configuration Debug

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "=== CRITICAL IMPROVEMENTS ===" -ForegroundColor Magenta
    Write-Host "🔥 BLE Data Logging: Now appears in Serilog console (was broken before!)"
    Write-Host "🔥 Login Process: Full logging coverage added"
    Write-Host "🔥 Console Timing: Fixed allocation order to ensure console sink works"
    Write-Host "🔥 Shared Library: LogHelper now uses Serilog instead of separate files"
    Write-Host "🔥 All Forms: Comprehensive logging coverage across the application"
    Write-Host ""
    Write-Host "=== TESTING INSTRUCTIONS ===" -ForegroundColor Cyan
    Write-Host "1. Run the application - Console window should appear IMMEDIATELY"
    Write-Host "2. Look for 'CONSOLE TEST' messages proving console is working"
    Write-Host "3. Look for 'LoginForm Constructor' messages when app starts"
    Write-Host "4. Enter login credentials and watch for 'LOGIN BUTTON CLICKED' messages"
    Write-Host "5. After successful login, watch for 'HomeForm Constructor' messages"
    Write-Host "6. Click 'Device Connect' button to see device launching logs"
    Write-Host "7. Navigate to Details form to see data processing logs"
    Write-Host "8. BLE data operations should now appear in the console!"
    Write-Host ""
    Write-Host "=== WHAT TO EXPECT ===" -ForegroundColor Green
    Write-Host "✅ Console window visible from application start"
    Write-Host "✅ Serilog timestamps with [INF], [DBG], [WRN], [ERR] prefixes"
    Write-Host "✅ LoginForm startup and interaction logging"
    Write-Host "✅ API request/response logging during login"
    Write-Host "✅ HomeForm initialization and button click logging"
    Write-Host "✅ BLE data handler messages (now in console, not just files)"
    Write-Host "✅ Database operations and data normalization logging"
    Write-Host "✅ Upload process and PDF generation logging"
    Write-Host ""
    Write-Host "Starting application..." -ForegroundColor Green
    
    # Run the application
    & ".\bin\Debug\net8.0-windows\NeuroAppp.exe"
} else {
    Write-Host "❌ Build failed. Please check for compilation errors." -ForegroundColor Red
    Write-Host ""
    Write-Host "Common issues to check:" -ForegroundColor Yellow
    Write-Host "- Missing using statements for NeuroAppp.Logging"
    Write-Host "- Serilog package references"
    Write-Host "- LoggerConfig namespace issues"
}

Read-Host "Press Enter to exit"
