# Test BLE Upload Step by Step
Set-Location "c:\NeuroTechProject\FullBuildApp\NeuroAppp"

Write-Host "=== BLE Upload Step-by-Step Test ===" -ForegroundColor Cyan

# Check critical components
Write-Host ""
Write-Host "1. Testing Database Access..." -ForegroundColor Yellow

# Create a simple test program to verify database operations
$testCode = @'
using System;
using NeuroAppp;
using NeuroAppp.Shared;

try 
{
    Console.WriteLine("=== Testing BLE Upload Components ===");
    
    // Test 1: Database initialization
    Console.WriteLine("1. Testing database initialization...");
    DatabaseHelper.InitializeDatabase();
    Console.WriteLine("✓ Database initialized successfully");
    
    // Test 2: Delegate setup
    Console.WriteLine("2. Testing delegate setup...");
    BleDataHandler.InsertDeviceDataDelegate = DatabaseHelper.InsertDeviceData;
    DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;
    Console.WriteLine("✓ Delegates set up successfully");
    
    // Test 3: Simple device data insert
    Console.WriteLine("3. Testing device data insert...");
    string testHeader = "{\"SoftwareVersion\":\"2.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
    string testFooter = "{\"SoftwareVersion\":\"2.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
    string testError = "{\"DeviceErrors\":[]}";
    string testTests = "[{\"TestID\":1,\"TestResult\":[{\"TestPt\":1,\"TestVal\":25}]}]";
    
    int insertedId = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testTests, 0);
    Console.WriteLine($"✓ Device data inserted successfully with ID: {insertedId}");
    
    // Test 4: Test last inserted ID tracking
    Console.WriteLine("4. Testing last inserted ID tracking...");
    int lastId = DatabaseHelper.LastInsertedDeviceDataId;
    Console.WriteLine($"✓ Last inserted ID: {lastId}");
    
    if (insertedId == lastId)
    {
        Console.WriteLine("✓ ID tracking working correctly");
    }
    else
    {
        Console.WriteLine($"✗ ID mismatch: inserted={insertedId}, tracked={lastId}");
    }
    
    // Test 5: Test data retrieval by ID
    Console.WriteLine("5. Testing data retrieval by ID...");
    var (header, footer, error, tests) = DatabaseHelper.GetDeviceDataById(insertedId);
    if (header != null && tests != null)
    {
        Console.WriteLine("✓ Data retrieved successfully by ID");
    }
    else
    {
        Console.WriteLine("✗ Failed to retrieve data by ID");
    }
    
    Console.WriteLine("");
    Console.WriteLine("=== All Tests Completed ===");
    Console.WriteLine("If all tests passed, BLE upload should work correctly.");
    Console.WriteLine("If any test failed, that indicates the problem area.");
    
} 
catch (Exception ex) 
{
    Console.WriteLine($"✗ Error during testing: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}

Console.WriteLine("\nPress any key to continue...");
Console.ReadKey();
'@

$testCode | Out-File -FilePath "BleUploadTest.cs" -Encoding UTF8

Write-Host "Created test program. Compiling..." -ForegroundColor Yellow

# Compile the test
$compileArgs = @(
    "BleUploadTest.cs"
    "-reference:bin\Debug\net8.0-windows10.0.22621.0\NeuroAppp.dll"
    "-reference:bin\Debug\net8.0-windows10.0.22621.0\NeuroAppp.Shared.dll"
    "-reference:bin\Debug\net8.0-windows10.0.22621.0\*.dll"
    "-target:exe"
    "-out:BleUploadTest.exe"
)

# Find csc.exe
$cscPath = Get-ChildItem -Path "${env:ProgramFiles}\Microsoft Visual Studio" -Recurse -Filter "csc.exe" | Select-Object -First 1 -ExpandProperty FullName

if ($cscPath) {
    Write-Host "Found compiler at: $cscPath" -ForegroundColor Green
    & "$cscPath" @compileArgs
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Test compiled successfully" -ForegroundColor Green
        Write-Host "Running test..." -ForegroundColor Yellow
        .\BleUploadTest.exe
    } else {
        Write-Host "✗ Compilation failed" -ForegroundColor Red
    }
} else {
    Write-Host "Could not find C# compiler. Running via dotnet instead..." -ForegroundColor Yellow
    Write-Host "Starting application for manual testing..." -ForegroundColor Gray
    dotnet run --configuration Debug
}

# Cleanup
Remove-Item "BleUploadTest.cs" -ErrorAction SilentlyContinue
Remove-Item "BleUploadTest.exe" -ErrorAction SilentlyContinue
