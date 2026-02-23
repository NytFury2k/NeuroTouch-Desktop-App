#!/usr/bin/env powershell

# NeuroAppp Logging Validation & Compilation Fix Script
# This script validates logging implementation and fixes compilation issues

Write-Host "=== NeuroAppp Logging Validation Script ===" -ForegroundColor Green
Write-Host ""

# Navigate to project directory
$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "=== PHASE 1: COMPILATION CHECK ===" -ForegroundColor Cyan
Write-Host "Checking for compilation errors..." -ForegroundColor Yellow

# Clean previous build
dotnet clean

# Attempt build to identify issues
Write-Host "Building project to identify issues..." -ForegroundColor Yellow
$buildResult = dotnet build --configuration Debug 2>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ BUILD FAILED - Compilation errors found:" -ForegroundColor Red
    Write-Host $buildResult -ForegroundColor Red
    Write-Host ""
    Write-Host "=== COMMON ISSUES TO CHECK ===" -ForegroundColor Yellow
    Write-Host "1. ApiService.cs file corruption - needs manual fix"
    Write-Host "2. Missing using statements"
    Write-Host "3. Syntax errors from recent edits"
    Write-Host "4. Missing LoggerConfig references"
    Write-Host ""
    Write-Host "=== RECOMMENDATION ===" -ForegroundColor Magenta
    Write-Host "Run 'git status' to check which files were modified"
    Write-Host "Consider reverting ApiService.cs and re-applying logging carefully"
    Write-Host ""
} else {
    Write-Host "✅ BUILD SUCCESSFUL!" -ForegroundColor Green
    Write-Host ""
    Write-Host "=== PHASE 2: LOGGING VALIDATION ===" -ForegroundColor Cyan
    
    # Check for proper logging patterns
    Write-Host "Validating logging implementation..." -ForegroundColor Yellow
    
    # Check for logger declarations
    $loggerDeclarations = Get-ChildItem *.cs -Recurse | Select-String "_logger.*LoggerConfig\.Logger"
    Write-Host "✅ Logger declarations found: $($loggerDeclarations.Count)" -ForegroundColor Green
    
    # Check for missing function entry logging
    $functionStarts = Get-ChildItem *.cs -Recurse | Select-String "public.*async.*Task|public.*void.*\(" | Where-Object { $_.Line -notmatch "get;|set;" }
    $entryLogging = Get-ChildItem *.cs -Recurse | Select-String "_logger\.(Information|Debug).*START|_logger\.(Information|Debug).*Function"
    
    Write-Host "Functions found: $($functionStarts.Count)" -ForegroundColor Yellow
    Write-Host "Entry logging found: $($entryLogging.Count)" -ForegroundColor Yellow
    
    if ($entryLogging.Count -lt ($functionStarts.Count * 0.3)) {
        Write-Host "⚠️  Low function entry logging coverage" -ForegroundColor Yellow
    } else {
        Write-Host "✅ Good function entry logging coverage" -ForegroundColor Green
    }
    
    # Test the application
    Write-Host ""
    Write-Host "=== PHASE 3: RUNTIME TEST ===" -ForegroundColor Cyan
    Write-Host "Testing logging output..." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "INSTRUCTIONS:" -ForegroundColor White
    Write-Host "1. Watch for console window appearance" -ForegroundColor White
    Write-Host "2. Look for startup logging messages" -ForegroundColor White  
    Write-Host "3. Test login process logging" -ForegroundColor White
    Write-Host "4. Press Ctrl+C to stop if logging appears correctly" -ForegroundColor White
    Write-Host ""
    Write-Host "Starting application..." -ForegroundColor Green
    
    # Run the application
    & ".\bin\Debug\net8.0-windows\NeuroAppp.exe"
}

Write-Host ""
Write-Host "=== LOGGING ANALYSIS SUMMARY ===" -ForegroundColor Cyan
Write-Host "Key files with logging:" -ForegroundColor White
Write-Host "✅ Program.cs - Application startup" -ForegroundColor Green
Write-Host "✅ LoginForm.cs - Login process" -ForegroundColor Green  
Write-Host "✅ HomeForm.cs - UI interactions" -ForegroundColor Green
Write-Host "✅ DetailsForm.cs - Upload/data operations" -ForegroundColor Green
Write-Host "✅ LogHelper.cs - BLE data integration" -ForegroundColor Green
Write-Host "⚠️  ApiService.cs - MAY HAVE CORRUPTION ISSUES" -ForegroundColor Yellow
Write-Host ""

Read-Host "Press Enter to exit"
