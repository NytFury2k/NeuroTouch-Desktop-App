# Check device_test table status
$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "Building project..." -ForegroundColor Yellow
dotnet build --configuration Debug

# Test if app runs with sample data
Write-Host "Starting NeuroAppp with test data..." -ForegroundColor Green
Write-Host "The application should open. Please test with sample BLE data." -ForegroundColor Cyan
Write-Host "Watch the console for any InsertDeviceTestData log messages." -ForegroundColor Cyan

# Start the app in background to monitor logs
Start-Process -FilePath "dotnet" -ArgumentList "run --configuration Debug" -WorkingDirectory $projectPath -WindowStyle Normal

Write-Host "App started. Check the console window for logs." -ForegroundColor Green
Write-Host "Look for messages containing 'InsertDeviceTestData' or 'device_test'" -ForegroundColor Yellow

Read-Host "Press Enter when done testing"
