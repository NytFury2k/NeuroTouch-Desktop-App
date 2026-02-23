# Complete Data Flow Analysis and Verification Script
Write-Host "=== Device Data to device_test Table Flow Analysis ===" -ForegroundColor Green
Write-Host ""

Write-Host "📋 COMPLETE DATA FLOW AFTER IMPLEMENTATION:" -ForegroundColor Cyan
Write-Host ""

Write-Host "1️⃣  DEVICE DATA RECEPTION (BLE)" -ForegroundColor Yellow
Write-Host "   📄 File: NeuroAppp.Shared\BleDataHandler.cs"
Write-Host "   🔧 Function: ParseAndStoreBleData()"
Write-Host "   📝 Action: Receives raw BLE data from device, parses JSON structure"
Write-Host "   ➡️  Calls: InsertDeviceDataDelegate (if set)"

Write-Host ""
Write-Host "2️⃣  DELEGATE SETUP (CRITICAL FIX)" -ForegroundColor Yellow
Write-Host "   📄 File: NeuroAppp\Program.cs (NEWLY ADDED)"
Write-Host "   🔧 Function: Main() - Startup initialization"
Write-Host "   📝 Action: Sets up delegates to connect Shared library to main app"
Write-Host "   🔗 Code Added:"
Write-Host "      NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = DatabaseHelper.InsertDeviceData;" -ForegroundColor Green
Write-Host "      NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;" -ForegroundColor Green

Write-Host ""
Write-Host "3️⃣  DATABASE INSERTION" -ForegroundColor Yellow
Write-Host "   📄 File: NeuroAppp\DatabaseHelper.cs"
Write-Host "   🔧 Function: InsertDeviceData()"
Write-Host "   📝 Action: Inserts into DeviceData table AND calls InsertDeviceTestData()"
Write-Host "   ➡️  Flow: DeviceData insertion → Get inserted ID → Parse test JSON → Insert to device_test"

Write-Host ""
Write-Host "4️⃣  TEST DATA PARSING (NEW IMPLEMENTATION)" -ForegroundColor Yellow
Write-Host "   📄 File: NeuroAppp\DatabaseHelper.cs"
Write-Host "   🔧 Function: InsertDeviceTestData()"
Write-Host "   📝 Action: Parses JSON test data and inserts structured data into device_test table"
Write-Host "   🗃️  Table: device_test (TYPE, Tpoint_r1-r6, Tpoint_l1-l6)"

Write-Host ""
Write-Host "5️⃣  TABLE STRUCTURE" -ForegroundColor Yellow
Write-Host "   📄 File: NeuroAppp\DatabaseHelper.cs"
Write-Host "   🔧 Function: InitializeDatabase()"
Write-Host "   📝 Schema: device_test table with 15 columns:"
Write-Host "      - Id (Primary Key)"
Write-Host "      - DeviceDataId (Foreign Key to DeviceData.Id)"
Write-Host "      - TYPE (TestID from JSON: 1-5)"
Write-Host "      - Tpoint_r1 to Tpoint_r6 (TestPt 1-6 values)"
Write-Host "      - Tpoint_l1 to Tpoint_l6 (TestPt 7-12 values)"
Write-Host "      - Timestamp"

Write-Host ""
Write-Host "🔍 ISSUE ANALYSIS:" -ForegroundColor Red
Write-Host "❌ BEFORE FIX: InsertDeviceDataDelegate was NULL in NeuroAppp (WinForms)"
Write-Host "   - Delegate was only set in BluetoothLowEnergy (WPF) project"
Write-Host "   - NeuroAppp.Shared.BleDataHandler couldn't call main app's database function"
Write-Host "   - Data received from device was NOT being stored in any database table"

Write-Host ""
Write-Host "✅ AFTER FIX: Delegates properly initialized in Program.cs"
Write-Host "   - BleDataHandler.InsertDeviceDataDelegate → DatabaseHelper.InsertDeviceData"
Write-Host "   - DatabaseHelperShim.InsertDeviceDataImpl → DatabaseHelper.InsertDeviceData"
Write-Host "   - InsertDeviceData now calls InsertDeviceTestData automatically"
Write-Host "   - JSON test data parsed and structured into device_test table"

Write-Host ""
Write-Host "📊 JSON DATA MAPPING:" -ForegroundColor Magenta
Write-Host "Input JSON Structure:"
Write-Host '[{"TestID":1,"TestResult":[{"TestPt":1,"TestVal":17},...]}]' -ForegroundColor Gray
Write-Host ""
Write-Host "Database Mapping:"
Write-Host "TestID → TYPE column"
Write-Host "TestPt 1-6 → Tpoint_r1 to Tpoint_r6 (Right side measurements)"
Write-Host "TestPt 7-12 → Tpoint_l1 to Tpoint_l6 (Left side measurements)"

$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host ""
Write-Host "🧪 TESTING VERIFICATION:" -ForegroundColor Cyan

# Check if database exists
$dbFiles = Get-ChildItem -Recurse -Name "NeuroApp.db"
if ($dbFiles) {
    Write-Host "✅ Database file found: $($dbFiles[0])" -ForegroundColor Green
    
    # Try to use SQLite to check table
    try {
        $dbPath = (Get-ChildItem -Recurse -Name "NeuroApp.db" | Get-Item | Select-Object -First 1).FullName
        
        # Check if we can run sqlite3
        $sqliteTest = Get-Command sqlite3 -ErrorAction SilentlyContinue
        if ($sqliteTest) {
            Write-Host "📋 Checking device_test table..." -ForegroundColor Yellow
            $tableCheck = & sqlite3 $dbPath "SELECT name FROM sqlite_master WHERE type='table' AND name='device_test';"
            if ($tableCheck -eq "device_test") {
                Write-Host "✅ device_test table exists!" -ForegroundColor Green
                
                Write-Host "📊 Table schema:" -ForegroundColor Yellow
                & sqlite3 $dbPath "PRAGMA table_info(device_test);"
                
                Write-Host "📈 Record count:" -ForegroundColor Yellow
                $count = & sqlite3 $dbPath "SELECT COUNT(*) FROM device_test;"
                Write-Host "Records: $count" -ForegroundColor White
                
                if ([int]$count -gt 0) {
                    Write-Host "📋 Sample data:" -ForegroundColor Yellow
                    & sqlite3 $dbPath "SELECT TYPE, Tpoint_r1, Tpoint_r2, Tpoint_r3, Tpoint_l1, Tpoint_l2, Tpoint_l3 FROM device_test LIMIT 3;"
                }
            } else {
                Write-Host "⚠️  device_test table not found - may need to receive device data first" -ForegroundColor Yellow
            }
        } else {
            Write-Host "⚠️  SQLite3 command not available for direct table inspection" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "⚠️  Could not inspect database directly: $($_.Exception.Message)" -ForegroundColor Yellow
    }
} else {
    Write-Host "⚠️  Database file not found - run application first to create it" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "🔬 NEXT STEPS TO VERIFY:" -ForegroundColor Green
Write-Host "1. Run the NeuroAppp application: dotnet run"
Write-Host "2. Connect to a device and receive BLE data"
Write-Host "3. Check console logs for 'InsertDeviceTestData' messages"
Write-Host "4. Verify device_test table has records matching your test data"
Write-Host "5. Each TestID should create one row with structured Tpoint data"

Write-Host ""
Write-Host "🐛 DEBUG LOGGING TO WATCH FOR:" -ForegroundColor Blue
Write-Host "✅ '[InsertDeviceData] Parsing test data for device_test table'"
Write-Host "✅ 'InsertDeviceTestData START'"
Write-Host "✅ 'Parsed X test objects from JSON'"
Write-Host "✅ 'Processing TestID: X with Y test results'"
Write-Host "✅ 'Inserted test record - TYPE: X'"
Write-Host "✅ 'Device test data inserted successfully'"

Read-Host "`nPress Enter to exit"
