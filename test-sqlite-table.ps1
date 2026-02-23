# PowerShell script to test SQLite database directly
Write-Host "=== Testing device_test Table Creation ===" -ForegroundColor Green

$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

# Find the database file
$dbFile = Get-ChildItem -Recurse -Name "NeuroApp.db" | Select-Object -First 1
if (-not $dbFile) {
    Write-Host "❌ Database file not found. Running the application first..." -ForegroundColor Red
    # Build and run briefly to create database
    dotnet build --configuration Debug
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Starting application briefly to create database..." -ForegroundColor Yellow
        $process = Start-Process -FilePath "dotnet" -ArgumentList "run --no-build" -WorkingDirectory $projectPath -PassThru
        Start-Sleep -Seconds 3
        Stop-Process -InputObject $process -Force -ErrorAction SilentlyContinue
        
        $dbFile = Get-ChildItem -Recurse -Name "NeuroApp.db" | Select-Object -First 1
    }
}

if ($dbFile) {
    $dbPath = (Get-ChildItem -Recurse -Name "NeuroApp.db" | Get-Item | Select-Object -First 1).FullName
    Write-Host "✅ Found database at: $dbPath" -ForegroundColor Green
    
    # Check if sqlite3 is available
    try {
        $sqliteCommand = Get-Command sqlite3 -ErrorAction Stop
        Write-Host "✅ SQLite3 command line tool found" -ForegroundColor Green
        
        Write-Host "`n=== Checking device_test table schema ===" -ForegroundColor Cyan
        & sqlite3 $dbPath ".schema device_test"
        
        Write-Host "`n=== Checking if device_test table exists ===" -ForegroundColor Cyan
        $tableExists = & sqlite3 $dbPath "SELECT name FROM sqlite_master WHERE type='table' AND name='device_test';"
        if ($tableExists) {
            Write-Host "✅ device_test table exists!" -ForegroundColor Green
            
            Write-Host "`n=== Table structure ===" -ForegroundColor Cyan
            & sqlite3 $dbPath "PRAGMA table_info(device_test);"
            
            Write-Host "`n=== Sample data count ===" -ForegroundColor Cyan
            $count = & sqlite3 $dbPath "SELECT COUNT(*) FROM device_test;"
            Write-Host "Records in device_test: $count" -ForegroundColor White
            
            if ($count -gt 0) {
                Write-Host "`n=== Sample records ===" -ForegroundColor Cyan
                & sqlite3 $dbPath "SELECT * FROM device_test LIMIT 5;"
            }
        } else {
            Write-Host "❌ device_test table does not exist yet" -ForegroundColor Red
        }
        
    } catch {
        Write-Host "⚠️  SQLite3 command line tool not found. Using alternative method..." -ForegroundColor Yellow
        
        # Alternative: Check file size and modification time
        $dbInfo = Get-Item $dbPath
        Write-Host "Database file size: $($dbInfo.Length) bytes" -ForegroundColor White
        Write-Host "Last modified: $($dbInfo.LastWriteTime)" -ForegroundColor White
        
        # Try to use PowerShell SQLite if available
        try {
            Add-Type -Path "System.Data.SQLite.dll" -ErrorAction Stop
            Write-Host "✅ SQLite .NET library available" -ForegroundColor Green
        } catch {
            Write-Host "⚠️  SQLite .NET library not available. Manual verification needed." -ForegroundColor Yellow
        }
    }
} else {
    Write-Host "❌ Could not find or create database file" -ForegroundColor Red
}

Write-Host "`n=== Manual Test Instructions ===" -ForegroundColor Magenta
Write-Host "1. Run the main application: dotnet run"
Write-Host "2. The application should create the device_test table automatically"
Write-Host "3. When device data is inserted, it should also populate device_test table"
Write-Host "4. Check logs for 'InsertDeviceTestData' messages"

Read-Host "`nPress Enter to exit"
