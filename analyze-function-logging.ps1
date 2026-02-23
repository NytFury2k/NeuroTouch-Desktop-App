#!/usr/bin/env powershell

# Function-Specific Logging Analysis Script
# Analyzes whether each function has appropriate logging for its purpose

Write-Host "=== Function-Specific Logging Analysis ===" -ForegroundColor Green
Write-Host ""

$projectPath = "c:\NeuroTechProject\FullBuildApp\NeuroAppp"
Set-Location $projectPath

# Define function patterns and their expected logging
$functionAnalysis = @{
    "Constructors" = @{
        "Pattern" = "public.*\(\s*\)"
        "ExpectedLogs" = @("Constructor", "START", "Initializing", "initialized")
        "Files" = @()
    }
    "Event Handlers" = @{
        "Pattern" = "private.*_Click|private.*_Load|private.*_Changed"
        "ExpectedLogs" = @("CLICKED", "Button", "Event", "Handler")
        "Files" = @()
    }
    "API Methods" = @{
        "Pattern" = "public static async Task.*Async"
        "ExpectedLogs" = @("API", "Request", "Response", "START", "COMPLETE")
        "Files" = @()
    }
    "Database Methods" = @{
        "Pattern" = "public.*Database|public.*Migration|private.*Database"
        "ExpectedLogs" = @("Database", "Migration", "Query", "Table")
        "Files" = @()
    }
    "Data Processing" = @{
        "Pattern" = "public.*Normalize|public.*Process|public.*Build"
        "ExpectedLogs" = @("Normalization", "Processing", "Building", "Data")
        "Files" = @()
    }
}

Write-Host "=== ANALYZING FUNCTION LOGGING COVERAGE ===" -ForegroundColor Cyan
Write-Host ""

# Analyze each category
foreach ($category in $functionAnalysis.Keys) {
    Write-Host "📂 $category" -ForegroundColor Yellow
    $pattern = $functionAnalysis[$category].Pattern
    # Analysis pattern for this category
    
    # Find functions matching pattern
    $functions = Get-ChildItem *.cs -Recurse | Select-String $pattern | 
                 Where-Object { $_.Line -notmatch "get;|set;|//.*" }
    
    Write-Host "   Functions found: $($functions.Count)" -ForegroundColor White
    
    if ($functions.Count -gt 0) {
        # Check for appropriate logging in each file
        $functionsWithLogging = 0
        
        foreach ($func in $functions) {
            $file = $func.Filename
            $lineNum = $func.LineNumber
            
            # Read surrounding lines to check for logging
            $content = Get-Content $func.Path
            $startCheck = [Math]::Max(0, $lineNum - 1)
            $endCheck = [Math]::Min($content.Length - 1, $lineNum + 10)
            
            $hasLogging = $false
            for ($i = $startCheck; $i -le $endCheck; $i++) {
                if ($content[$i] -match "_logger\.(Information|Debug|Warning|Error)") {
                    $hasLogging = $true
                    break
                }
            }
            
            if ($hasLogging) {
                $functionsWithLogging++
            } else {
                Write-Host "   ⚠️  Missing logging: ${file}:${lineNum}" -ForegroundColor Red
            }
        }
        
        $coverage = ($functionsWithLogging / $functions.Count) * 100
        if ($coverage -ge 80) {
            Write-Host "   ✅ Coverage: $($coverage.ToString("F0"))% ($functionsWithLogging/$($functions.Count))" -ForegroundColor Green
        } elseif ($coverage -ge 50) {
            Write-Host "   ⚠️  Coverage: $($coverage.ToString("F0"))% ($functionsWithLogging/$($functions.Count))" -ForegroundColor Yellow
        } else {
            Write-Host "   ❌ Coverage: $($coverage.ToString("F0"))% ($functionsWithLogging/$($functions.Count))" -ForegroundColor Red
        }
    }
    Write-Host ""
}

Write-Host "=== SPECIFIC LOGGING PATTERNS ANALYSIS ===" -ForegroundColor Cyan
Write-Host ""

# Check for function start/end patterns
$startPatterns = Get-ChildItem *.cs -Recurse | Select-String "_logger\.(Information|Debug).*START|_logger\.(Information|Debug).*Function.*START"
$endPatterns = Get-ChildItem *.cs -Recurse | Select-String "_logger\.(Information|Debug).*COMPLETE|_logger\.(Information|Debug).*Function.*COMPLETE"

Write-Host "🚀 Function START logging: $($startPatterns.Count) instances" -ForegroundColor $(if($startPatterns.Count -gt 5) {"Green"} else {"Yellow"})
Write-Host "🏁 Function COMPLETE logging: $($endPatterns.Count) instances" -ForegroundColor $(if($endPatterns.Count -gt 5) {"Green"} else {"Yellow"})

# Check for error handling logging
$errorHandling = Get-ChildItem *.cs -Recurse | Select-String "catch.*Exception|catch\s*\(" 
$errorLogging = Get-ChildItem *.cs -Recurse | Select-String "_logger\.(Error|Warning).*ex\.|_logger\.(Error|Warning).*Exception"

Write-Host "🔥 Exception handlers: $($errorHandling.Count)" -ForegroundColor White
Write-Host "📝 Error logging: $($errorLogging.Count)" -ForegroundColor $(if($errorLogging.Count -gt ($errorHandling.Count * 0.7)) {"Green"} else {"Yellow"})

# Check for parameter logging
$parameterLogging = Get-ChildItem *.cs -Recurse | Select-String "_logger\.(Information|Debug).*\{.*\}"
Write-Host "📊 Parameter logging: $($parameterLogging.Count) instances" -ForegroundColor $(if($parameterLogging.Count -gt 10) {"Green"} else {"Yellow"})

Write-Host ""
Write-Host "=== RECOMMENDATIONS ===" -ForegroundColor Magenta
Write-Host ""

if ($startPatterns.Count -lt 10) {
    Write-Host "❗ Add more function entry logging with START patterns" -ForegroundColor Red
}

if ($errorLogging.Count -lt ($errorHandling.Count * 0.8)) {
    Write-Host "❗ Add logging to exception handlers for better debugging" -ForegroundColor Red
}

if ($parameterLogging.Count -lt 15) {
    Write-Host "❗ Add parameter logging to critical functions for debugging" -ForegroundColor Red
}

Write-Host "✅ Consider using structured logging with parameters" -ForegroundColor Green
Write-Host "✅ Ensure each user action has corresponding log messages" -ForegroundColor Green
Write-Host "✅ Add timing information for performance-critical operations" -ForegroundColor Green

Write-Host ""
Write-Host "=== FILES NEEDING ATTENTION ===" -ForegroundColor Red

# Find files with minimal logging
$allCsFiles = Get-ChildItem *.cs -Recurse | Where-Object { $_.Name -notmatch "\.Designer\.|\.g\.|AssemblyInfo" }
foreach ($file in $allCsFiles) {
    $logCount = (Get-Content $file.FullName | Select-String "_logger\.").Count
    $functionCount = (Get-Content $file.FullName | Select-String "public.*\(|private.*\(" | Where-Object { $_ -notmatch "get;|set;" }).Count
    
    if ($functionCount -gt 2 -and $logCount -eq 0) {
        Write-Host "❌ NO LOGGING: $($file.Name) ($functionCount functions)" -ForegroundColor Red
    } elseif ($functionCount -gt 5 -and $logCount -lt 3) {
        Write-Host "⚠️  LOW LOGGING: $($file.Name) ($logCount logs, $functionCount functions)" -ForegroundColor Yellow
    }
}

Read-Host "`nPress Enter to exit"
