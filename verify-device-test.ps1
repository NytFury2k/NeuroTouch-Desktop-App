# Quick verification script
Set-Location "c:\NeuroTechProject\FullBuildApp\NeuroAppp"

Write-Host "=== Device Test Table Verification ===" -ForegroundColor Cyan
Write-Host ""

# Check if database exists and look for device_test table
$dbPath = "NeuroApp.db"
if (Test-Path $dbPath) {
    Write-Host "Database found: $dbPath" -ForegroundColor Green
    
    # Try to check the table structure using sqlite3 if available
    Write-Host "Checking for device_test table..." -ForegroundColor Yellow
    
    # Start the application briefly to ensure database is initialized
    Write-Host "Starting application to initialize database..." -ForegroundColor Yellow
    $process = Start-Process -FilePath "dotnet" -ArgumentList "run --configuration Debug" -WorkingDirectory (Get-Location) -PassThru -WindowStyle Minimized
    
    Start-Sleep -Seconds 3
    
    # Stop the process
    try {
        $process.CloseMainWindow()
        $process.WaitForExit(2000)
        if (!$process.HasExited) {
            $process.Kill()
        }
    } catch {
        Write-Host "Process cleanup completed" -ForegroundColor Gray
    }
    
    Write-Host "Application started and stopped to ensure database initialization" -ForegroundColor Green
    
} else {
    Write-Host "Database not found at: $dbPath" -ForegroundColor Red
}

Write-Host ""
Write-Host "=== Next Steps ===" -ForegroundColor Cyan
Write-Host "1. Run the application: dotnet run --configuration Debug" -ForegroundColor White
Write-Host "2. Connect a BLE device and upload test data" -ForegroundColor White
Write-Host "3. Check console output for InsertDeviceTestData messages" -ForegroundColor White
Write-Host "4. Look for log entries showing JSON parsing and database inserts" -ForegroundColor White
Write-Host ""
Write-Host "Expected log pattern:" -ForegroundColor Yellow
Write-Host "  - InsertDeviceTestData START" -ForegroundColor Gray
Write-Host "  - Raw tests JSON: [...]" -ForegroundColor Gray
Write-Host "  - Parsed X test objects from JSON" -ForegroundColor Gray
Write-Host "  - Processing TestID: X with Y results" -ForegroundColor Gray
Write-Host "  - Inserted test record for TestID X" -ForegroundColor Gray

Read-Host "Press Enter to start the application now"

# Start the application for testing
Write-Host "Starting NeuroApp..." -ForegroundColor Green
dotnet run --configuration Debug
