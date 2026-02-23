# Test script to verify the data flow from BLE to both DeviceData and deviceTests tables
Write-Host "Testing BLE data flow..." -ForegroundColor Green

# Build the application
Write-Host "Building application..." -ForegroundColor Yellow
dotnet build NeuroAppp/NeuroAppp.sln
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

# Check if database exists and show table counts before test
$dbPath = "$env:LOCALAPPDATA\NeuroApp.db"
Write-Host "Database path: $dbPath" -ForegroundColor Cyan

if (Test-Path $dbPath) {
    Write-Host "Database exists. Checking table counts before test..." -ForegroundColor Yellow
    
    # Use sqlite3 to check table counts (if available)
    try {
        $deviceDataCount = sqlite3 $dbPath "SELECT COUNT(*) FROM DeviceData;"
        $deviceTestsCount = sqlite3 $dbPath "SELECT COUNT(*) FROM deviceTests;"
        Write-Host "DeviceData table: $deviceDataCount rows" -ForegroundColor Cyan
        Write-Host "deviceTests table: $deviceTestsCount rows" -ForegroundColor Cyan
    } catch {
        Write-Host "SQLite3 not available - will check after running app" -ForegroundColor Yellow
    }
} else {
    Write-Host "Database does not exist yet - will be created on first run" -ForegroundColor Yellow
}

Write-Host "`nNow run the application and connect your BLE device to test the data flow." -ForegroundColor Green
Write-Host "After receiving data, check the logs and database tables." -ForegroundColor Green

# Suggest next steps
Write-Host "`nTo check results after testing:" -ForegroundColor Magenta
Write-Host "1. Check logs in logs/ folder" -ForegroundColor White
Write-Host "2. Run: sqlite3 '$dbPath' 'SELECT COUNT(*) FROM DeviceData;'" -ForegroundColor White
Write-Host "3. Run: sqlite3 '$dbPath' 'SELECT COUNT(*) FROM deviceTests;'" -ForegroundColor White
Write-Host "4. Run: sqlite3 '$dbPath' 'SELECT * FROM deviceTests ORDER BY Test_Id DESC LIMIT 5;'" -ForegroundColor White
