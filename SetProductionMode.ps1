# Production Mode Toggle Script
# This script switches between Development and Production logging modes

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Development", "Production")]
    [string]$Mode
)

$configFile = "appsettings.json"
$currentDir = Get-Location

Write-Host "Setting NeuroTech Application to $Mode mode..." -ForegroundColor Yellow

if ($Mode -eq "Production") {
    # Create production configuration
    $prodConfig = @{
        "Serilog" = @{
            "MinimumLevel" = @{
                "Default" = "Warning"
                "Override" = @{
                    "Microsoft" = "Error"
                    "System" = "Error"
                    "NeuroAppp" = "Warning"
                }
            }
            "WriteTo" = @(
                @{
                    "Name" = "File"
                    "Args" = @{
                        "path" = "logs/neuroappp-.log"
                        "rollingInterval" = "Day"
                        "retainedFileCountLimit" = 3
                        "outputTemplate" = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
                    }
                }
            )
        }
        "Environment" = "Production"
    }
    
    $prodConfig | ConvertTo-Json -Depth 10 | Set-Content $configFile
    Write-Host "✅ Production mode enabled - Minimal logging active" -ForegroundColor Green
    Write-Host "   - Console logging: DISABLED" -ForegroundColor Gray
    Write-Host "   - File logging: WARNING level and above only" -ForegroundColor Gray
    Write-Host "   - Log retention: 3 days" -ForegroundColor Gray
} 
else {
    # Create development configuration
    $devConfig = @{
        "Serilog" = @{
            "MinimumLevel" = @{
                "Default" = "Debug"
                "Override" = @{
                    "Microsoft" = "Warning"
                    "System" = "Warning"
                    "NeuroAppp" = "Debug"
                }
            }
            "WriteTo" = @(
                @{
                    "Name" = "Console"
                    "Args" = @{
                        "outputTemplate" = "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
                    }
                },
                @{
                    "Name" = "File"
                    "Args" = @{
                        "path" = "logs/neuroappp-.log"
                        "rollingInterval" = "Day"
                        "retainedFileCountLimit" = 7
                        "outputTemplate" = "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}"
                    }
                }
            )
        }
        "Environment" = "Development"
    }
    
    $devConfig | ConvertTo-Json -Depth 10 | Set-Content $configFile
    Write-Host "✅ Development mode enabled - Full logging active" -ForegroundColor Green
    Write-Host "   - Console logging: ENABLED" -ForegroundColor Gray
    Write-Host "   - File logging: DEBUG level and above" -ForegroundColor Gray
    Write-Host "   - Log retention: 7 days" -ForegroundColor Gray
}

Write-Host ""
Write-Host "Configuration updated in: $configFile" -ForegroundColor Cyan
Write-Host "Restart the application for changes to take effect." -ForegroundColor Yellow
