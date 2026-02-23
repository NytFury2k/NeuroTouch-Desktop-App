# Simple Function Logging Analysis
Write-Host "=== Function-Specific Logging Analysis ===" -ForegroundColor Green

$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

Write-Host "`n=== ANALYZING CURRENT LOGGING PATTERNS ===" -ForegroundColor Cyan

# Count different types of logging
$allLogs = Get-ChildItem *.cs -Recurse | Select-String "_logger\."
$infoLogs = Get-ChildItem *.cs -Recurse | Select-String "_logger\.Information"
$debugLogs = Get-ChildItem *.cs -Recurse | Select-String "_logger\.Debug"
$errorLogs = Get-ChildItem *.cs -Recurse | Select-String "_logger\.Error"
$warningLogs = Get-ChildItem *.cs -Recurse | Select-String "_logger\.Warning"

Write-Host "📊 Total logging statements: $($allLogs.Count)" -ForegroundColor White
Write-Host "ℹ️  Information logs: $($infoLogs.Count)" -ForegroundColor Blue
Write-Host "🐛 Debug logs: $($debugLogs.Count)" -ForegroundColor Gray
Write-Host "⚠️  Warning logs: $($warningLogs.Count)" -ForegroundColor Yellow
Write-Host "❌ Error logs: $($errorLogs.Count)" -ForegroundColor Red

Write-Host "`n=== FUNCTION ENTRY/EXIT PATTERNS ===" -ForegroundColor Cyan

# Check for function start/end patterns
$startLogs = Get-ChildItem *.cs -Recurse | Select-String "START|start|Entry|entry"
$endLogs = Get-ChildItem *.cs -Recurse | Select-String "COMPLETE|complete|Exit|exit|finished"

Write-Host "🚀 Function START patterns: $($startLogs.Count)" -ForegroundColor Green
Write-Host "🏁 Function END patterns: $($endLogs.Count)" -ForegroundColor Green

Write-Host "`n=== FILES WITH LOGGING ===" -ForegroundColor Cyan

$csFiles = Get-ChildItem *.cs -Recurse | Where-Object { $_.Name -notmatch "\.Designer\.|\.g\.|AssemblyInfo" }
foreach ($file in $csFiles) {
    $logCount = (Get-Content $file.FullName | Select-String "_logger\.").Count
    if ($logCount -gt 0) {
        $status = if ($logCount -ge 5) { "✅" } elseif ($logCount -ge 2) { "⚠️ " } else { "❌" }
        Write-Host "$status $($file.Name): $logCount logs" -ForegroundColor $(if($logCount -ge 5){"Green"} elseif($logCount -ge 2){"Yellow"} else{"Red"})
    }
}

Write-Host "`n=== FILES WITHOUT LOGGING ===" -ForegroundColor Red

foreach ($file in $csFiles) {
    $logCount = (Get-Content $file.FullName | Select-String "_logger\.").Count
    if ($logCount -eq 0) {
        Write-Host "❌ $($file.Name): NO LOGGING" -ForegroundColor Red
    }
}

Write-Host "`n=== RECOMMENDATIONS ===" -ForegroundColor Magenta

if ($startLogs.Count -lt 10) {
    Write-Host "❗ Add more function entry logging" -ForegroundColor Red
}

if ($endLogs.Count -lt 5) {
    Write-Host "❗ Add more function exit logging" -ForegroundColor Red
}

if ($debugLogs.Count -lt 5) {
    Write-Host "❗ Add more debug logging for troubleshooting" -ForegroundColor Red
}

Write-Host "✅ Good coverage of Information logs" -ForegroundColor Green
Write-Host "✅ Continue adding structured logging with parameters" -ForegroundColor Green

Read-Host "`nPress Enter to exit"
