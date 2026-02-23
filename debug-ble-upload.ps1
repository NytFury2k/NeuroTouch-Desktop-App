# Debug BLE Upload Issues
Set-Location "c:\NeuroTechProject\FullBuildApp\NeuroAppp"

Write-Host "=== Debugging BLE Upload Issues ===" -ForegroundColor Cyan
Write-Host ""

# Check if the project builds
Write-Host "1. Building project..." -ForegroundColor Yellow
$buildResult = dotnet build --configuration Debug --verbosity quiet --no-restore 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Build successful" -ForegroundColor Green
} else {
    Write-Host "✗ Build failed:" -ForegroundColor Red
    Write-Host $buildResult -ForegroundColor Red
    exit 1
}

# Check database state
Write-Host ""
Write-Host "2. Checking database..." -ForegroundColor Yellow
if (Test-Path "NeuroApp.db") {
    Write-Host "✓ Database file exists" -ForegroundColor Green
} else {
    Write-Host "✗ Database file missing" -ForegroundColor Red
}

# Run in test mode to check delegates
Write-Host ""
Write-Host "3. Testing delegate setup..." -ForegroundColor Yellow
Write-Host "Starting application briefly to test initialization..." -ForegroundColor Gray

# Start app and capture initial output
$process = Start-Process -FilePath "dotnet" -ArgumentList "run --configuration Debug" -WorkingDirectory (Get-Location) -PassThru -WindowStyle Normal -RedirectStandardOutput -RedirectStandardError

Start-Sleep -Seconds 5

if (!$process.HasExited) {
    Write-Host "✓ Application started successfully" -ForegroundColor Green
    $process.Kill()
    $process.WaitForExit()
} else {
    Write-Host "✗ Application failed to start" -ForegroundColor Red
    Write-Host "Exit code: $($process.ExitCode)" -ForegroundColor Red
}

Write-Host ""
Write-Host "=== Common BLE Upload Issues ===" -ForegroundColor Cyan
Write-Host "1. Check if BLE device is paired and connected" -ForegroundColor White
Write-Host "2. Verify InsertDeviceDataDelegate is properly set" -ForegroundColor White
Write-Host "3. Ensure database is initialized" -ForegroundColor White
Write-Host "4. Check for permission issues with database file" -ForegroundColor White
Write-Host "5. Look for any exception logs in the console" -ForegroundColor White

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "- Run the app: dotnet run --configuration Debug" -ForegroundColor Gray
Write-Host "- Check console for InsertDeviceDataDelegate messages" -ForegroundColor Gray
Write-Host "- Test with sample BLE data" -ForegroundColor Gray

Read-Host "Press Enter to continue"
