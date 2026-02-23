# Manual test of device_test functionality
$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "Building project..." -ForegroundColor Yellow
dotnet build --configuration Debug --verbosity quiet

Write-Host "Starting manual test..." -ForegroundColor Green

# Create a simple C# snippet to test
$testCode = @'
using System;
using NeuroAppp;
using NeuroAppp.Logging;

public class Program {
    public static void Main() {
        try {
            Console.WriteLine("Initializing database...");
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
            DatabaseHelper.InitializeDatabase();
            
            string testJson = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":17},{""TestPt"":2,""TestVal"":21}]}]";
            
            Console.WriteLine("Inserting test data...");
            Console.WriteLine("JSON: " + testJson);
            
            // Call InsertDeviceData which should trigger InsertDeviceTestData
            DatabaseHelper.InsertDeviceData("header", "footer", "error", testJson, 0);
            
            Console.WriteLine("Test completed!");
        } catch (Exception ex) {
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }
}
'@

# Save and compile
$testCode | Out-File -FilePath "ManualTest.cs" -Encoding UTF8

Write-Host "Compiling test..." -ForegroundColor Yellow
csc ManualTest.cs -reference:bin\Debug\net8.0-windows10.0.22621.0\*.dll -target:exe

if ($LASTEXITCODE -eq 0) {
    Write-Host "Running test..." -ForegroundColor Green
    .\ManualTest.exe
} else {
    Write-Host "Compilation failed" -ForegroundColor Red
}

Read-Host "Press Enter to continue"
