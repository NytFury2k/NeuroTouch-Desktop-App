# Simple test to verify device_test table implementation
Write-Host "=== Testing device_test Implementation ===" -ForegroundColor Green

$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

# Find database
$dbFiles = Get-ChildItem -Recurse -Name "NeuroApp.db" | Select-Object -First 1
if ($dbFiles) {
    $dbPath = (Get-ChildItem -Recurse -Name "NeuroApp.db" | Get-Item | Select-Object -First 1).FullName
    Write-Host "✅ Found database: $dbPath" -ForegroundColor Green
    
    # Check if we can use SQLite command
    try {
        $sqliteCmd = Get-Command sqlite3 -ErrorAction Stop
        Write-Host "✅ SQLite3 available" -ForegroundColor Green
        
        Write-Host "`n📋 Checking tables..." -ForegroundColor Cyan
        $tables = & sqlite3 $dbPath "SELECT name FROM sqlite_master WHERE type='table';"
        Write-Host "Tables in database:"
        $tables | ForEach-Object { Write-Host "  - $_" -ForegroundColor Yellow }
        
        if ($tables -contains "device_test") {
            Write-Host "`n✅ device_test table exists!" -ForegroundColor Green
            
            Write-Host "`n📊 Table schema:" -ForegroundColor Cyan
            & sqlite3 $dbPath "PRAGMA table_info(device_test);" | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
            
            Write-Host "`n📈 Record count:" -ForegroundColor Cyan
            $count = & sqlite3 $dbPath "SELECT COUNT(*) FROM device_test;"
            Write-Host "  Records: $count" -ForegroundColor White
            
            if ([int]$count -gt 0) {
                Write-Host "`n📋 Sample records:" -ForegroundColor Cyan
                Write-Host "  TYPE | R1-R6          | L1-L6" -ForegroundColor Gray
                & sqlite3 $dbPath "SELECT TYPE, Tpoint_r1||'-'||Tpoint_r2||'-'||Tpoint_r3||'-'||Tpoint_r4||'-'||Tpoint_r5||'-'||Tpoint_r6 as R_Values, Tpoint_l1||'-'||Tpoint_l2||'-'||Tpoint_l3||'-'||Tpoint_l4||'-'||Tpoint_l5||'-'||Tpoint_l6 as L_Values FROM device_test ORDER BY TYPE;" | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
            } else {
                Write-Host "⚠️  No records in device_test table yet" -ForegroundColor Yellow
            }
            
            # Check DeviceData table for comparison
            Write-Host "`n📊 DeviceData table:" -ForegroundColor Cyan
            $deviceCount = & sqlite3 $dbPath "SELECT COUNT(*) FROM DeviceData;"
            Write-Host "  DeviceData records: $deviceCount" -ForegroundColor White
            
            if ([int]$deviceCount -gt 0) {
                Write-Host "`n📋 Recent DeviceData (tests column length):" -ForegroundColor Cyan
                & sqlite3 $dbPath "SELECT Id, LENGTH(Tests) as TestsLength, SUBSTR(Tests, 1, 50)||'...' as TestsPreview FROM DeviceData ORDER BY Id DESC LIMIT 3;" | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
            }
        } else {
            Write-Host "❌ device_test table not found!" -ForegroundColor Red
        }
        
    } catch {
        Write-Host "⚠️  SQLite3 not available. Cannot inspect database directly." -ForegroundColor Yellow
        Write-Host "Database exists at: $dbPath" -ForegroundColor White
    }
} else {
    Write-Host "❌ No database file found. Run the application first." -ForegroundColor Red
}

Write-Host "`n🔍 DEBUGGING STEPS:" -ForegroundColor Magenta
Write-Host "1. Run the main application and send device data"
Write-Host "2. Check console logs for:"
Write-Host "   - 'InsertDeviceTestData START'"
Write-Host "   - 'Raw tests JSON:'"
Write-Host "   - 'Parsed X test objects from JSON'"
Write-Host "   - 'Processing TestID: X'"
Write-Host "   - 'Inserted test record'"
Write-Host "3. If logs show parsing but no database records, check connection string"

Read-Host "`nPress Enter to exit"
