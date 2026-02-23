# Script to check database table status and recent data
param(
    [switch]$ShowData = $false
)

$dbPath = "$env:LOCALAPPDATA\NeuroApp.db"
Write-Host "Database Status Check" -ForegroundColor Green
Write-Host "====================" -ForegroundColor Green
Write-Host "Database path: $dbPath" -ForegroundColor Cyan

if (-not (Test-Path $dbPath)) {
    Write-Host "Database file does not exist!" -ForegroundColor Red
    exit 1
}

Write-Host "Database file exists ($(Get-Item $dbPath | Select-Object -ExpandProperty Length) bytes)" -ForegroundColor Yellow

# Check if we have sqlite3 available
$sqliteAvailable = $false
try {
    sqlite3 -version | Out-Null
    $sqliteAvailable = $true
} catch {
    Write-Host "SQLite3 command not available - trying PowerShell SQLite module..." -ForegroundColor Yellow
}

if ($sqliteAvailable) {
    Write-Host "`nTable Counts:" -ForegroundColor Magenta
    Write-Host "=============" -ForegroundColor Magenta
    
    try {
        $deviceDataCount = sqlite3 $dbPath "SELECT COUNT(*) FROM DeviceData;"
        $deviceTestsCount = sqlite3 $dbPath "SELECT COUNT(*) FROM deviceTests;"
        $patientDetailsCount = sqlite3 $dbPath "SELECT COUNT(*) FROM PatientDetails;"
        
        Write-Host "DeviceData: $deviceDataCount rows" -ForegroundColor White
        Write-Host "deviceTests: $deviceTestsCount rows" -ForegroundColor White
        Write-Host "PatientDetails: $patientDetailsCount rows" -ForegroundColor White
        
        if ($ShowData -and $deviceDataCount -gt 0) {
            Write-Host "`nRecent DeviceData entries:" -ForegroundColor Magenta
            sqlite3 -header -column $dbPath "SELECT Id, CloudTransmitted, substr(Tests,1,50) as TestsPreview, Timestamp FROM DeviceData ORDER BY Id DESC LIMIT 3;"
        }
        
        if ($ShowData -and $deviceTestsCount -gt 0) {
            Write-Host "`nRecent deviceTests entries:" -ForegroundColor Magenta
            sqlite3 -header -column $dbPath "SELECT Test_Id, Type, tpoint_r1, tpoint_r2, tpoint_r3, tpoint_l1, tpoint_l2, tpoint_l3, Timestamp FROM deviceTests ORDER BY Test_Id DESC LIMIT 5;"
        }
        
    } catch {
        Write-Host "Error querying database: $($_.Exception.Message)" -ForegroundColor Red
    }
} else {
    Write-Host "SQLite3 not available - install it to check table contents" -ForegroundColor Yellow
    Write-Host "Alternative: Use a SQLite browser tool to examine: $dbPath" -ForegroundColor Yellow
}

Write-Host "`nUsage:" -ForegroundColor Green
Write-Host "  .\check-database-status.ps1           # Show table counts only" -ForegroundColor White
Write-Host "  .\check-database-status.ps1 -ShowData # Show table counts and recent data" -ForegroundColor White
