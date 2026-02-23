# Production Deployment Guide for NeuroTech Application

## Overview
This guide explains how to deploy the NeuroTech application to production with minimal logging while preserving development capabilities.

## Configuration-Based Logging

The application now uses environment-based configuration to control logging behavior:

### Development Environment
- **Console Logging**: Enabled with detailed output
- **File Logging**: Enabled with Debug level
- **Log Level**: Debug and above
- **Console Window**: Visible for debugging

### Production Environment
- **Console Logging**: Disabled (no console window)
- **File Logging**: Enabled with Warning level only
- **Log Level**: Warning and above (errors and critical issues only)
- **Log Retention**: 3 days instead of 7

## Deployment Steps

### 1. Build for Production
```bash
# Build in Release mode
dotnet build --configuration Release

# Or publish for deployment
dotnet publish --configuration Release --output ./publish
```

### 2. Set Environment Variable (Optional)
If you want to manually control the environment:
```bash
# Windows
set DOTNET_ENVIRONMENT=Production

# Or via registry/system environment variables
```

### 3. Deploy Files
Copy these files to your production server:
- `NeuroAppp.exe`
- `appsettings.json`
- `appsettings.Production.json`
- All DLL dependencies
- `NeuroApp.db` (if applicable)

### 4. Production Logging Behavior
In production, the application will:
- ✅ Log only Warning, Error, and Fatal messages
- ✅ Write logs to files only (no console spam)
- ✅ Keep only 3 days of log files
- ✅ No debugging console window
- ✅ Minimal performance impact

## What Gets Logged in Production

### Logged (Warning/Error/Fatal):
- Database migration issues
- API failures and network errors
- Authentication problems
- File I/O errors
- Application crashes
- Data validation failures

### NOT Logged (Debug/Info filtered out):
- Detailed database queries
- API request/response bodies
- Patient data processing steps
- UI interaction details
- Successful operations

## Switching Back to Development

To re-enable full development logging:

### Option 1: Change Build Configuration
```bash
dotnet build --configuration Debug
```

### Option 2: Set Environment Variable
```bash
set DOTNET_ENVIRONMENT=Development
```

### Option 3: Modify appsettings.json
Change the Environment value in `appsettings.json`:
```json
{
  "Environment": "Development"
}
```

## Log File Locations

### Development
- **Console**: Real-time output in terminal
- **Files**: `logs/neuroappp-{date}.log` (7 days retention)

### Production
- **Console**: None
- **Files**: `logs/neuroappp-{date}.log` (3 days retention)

## Monitoring Production

Even with reduced logging, you can still monitor:
1. **Log Files**: Check `logs/` directory for error messages
2. **Application Events**: Critical errors are still logged
3. **Database Issues**: Migration and connection problems are logged
4. **API Failures**: Network and authentication issues are logged

## Benefits of This Approach

✅ **Performance**: Minimal logging overhead in production
✅ **Flexibility**: Easy to switch back to development mode
✅ **Maintenance**: Serilog infrastructure remains intact
✅ **Debugging**: Full logging available when needed
✅ **Security**: Sensitive debug information not exposed in production
✅ **Disk Space**: Reduced log file sizes and retention

## Emergency Debugging in Production

If you need to debug an issue in production:

1. **Temporary Debug Mode**:
   ```bash
   set DOTNET_ENVIRONMENT=Development
   # Restart application
   ```

2. **Increase Log Level** in `appsettings.Production.json`:
   ```json
   {
     "Serilog": {
       "MinimumLevel": {
         "Default": "Debug"
       }
     }
   }
   ```

3. **Check Log Files**: Look in `logs/` directory for detailed information

## Alternative Approaches (Not Recommended)

If you prefer to completely remove Serilog (not recommended):
- Remove all Serilog NuGet packages
- Replace all logging calls with empty methods
- Create stub Logger classes

**Why not recommended**: Removing Serilog entirely makes future debugging very difficult and requires significant code changes.
