# How Serilog Works in the NeuroTech Project

## Overview
Serilog is implemented as a centralized, structured logging framework in this project, replacing legacy Console.WriteLine and DebugWindow.Log calls with professional logging capabilities.

## 1. **Serilog Configuration (`LoggerConfig.cs`)**

### Core Setup
```csharp
// Centralized singleton logger configuration
public static class LoggerConfig
{
    private static ILogger? _logger;
    private static readonly object _lock = new object();

    public static ILogger Logger
    {
        get
        {
            // Thread-safe lazy initialization
            if (_logger == null)
            {
                lock (_lock)
                {
                    if (_logger == null)
                    {
                        InitializeLogger();
                    }
                }
            }
            return _logger!;
        }
    }
}
```

### Logger Configuration
```csharp
private static void InitializeLogger()
{
    var logDirectory = Path.Combine(Environment.CurrentDirectory, "logs");
    Directory.CreateDirectory(logDirectory);
    var logFilePath = Path.Combine(logDirectory, "neuroappp-.log");

    _logger = new LoggerConfiguration()
        .MinimumLevel.Debug()                                    // Log everything from Debug level up
        .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)  // Reduce Microsoft noise
        .MinimumLevel.Override("System", LogEventLevel.Warning)     // Reduce System noise
        .Enrich.FromLogContext()                                 // Add contextual information
        .WriteTo.Console(                                        // Console output
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
        .WriteTo.File(                                           // File output
            logFilePath,
            rollingInterval: RollingInterval.Day,                // New file each day
            retainedFileCountLimit: 7,                          // Keep 7 days of logs
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
        .CreateLogger();
}
```

## 2. **Serilog Packages Used**

From `NeuroAppp.csproj`:
```xml
<PackageReference Include="Serilog" Version="4.3.0" />                    <!-- Core Serilog -->
<PackageReference Include="Serilog.Extensions.Logging" Version="9.0.2" /> <!-- Extensions -->
<PackageReference Include="Serilog.Sinks.Console" Version="6.0.0" />      <!-- Console output -->
<PackageReference Include="Serilog.Sinks.File" Version="7.0.0" />         <!-- File output -->
```

## 3. **Application Lifecycle Integration (`Program.cs`)**

### Initialization
```csharp
static void Main()
{
    // Initialize Serilog logging FIRST
    var logger = LoggerConfig.Logger;
    logger.Information("Application starting up");
    
    // Use logger throughout application lifecycle
    try
    {
        DatabaseHelper.InitializeDatabase();
        logger.Information("Database initialized successfully");
        Application.Run(new LoginForm());
    }
    catch (Exception ex)
    {
        logger.Fatal(ex, "Unhandled exception in application");  // Fatal level for crashes
    }
    finally
    {
        logger.Information("Application shutting down");
        LoggerConfig.CloseAndFlush();  // IMPORTANT: Flush logs on exit
    }
}
```

## 4. **Per-Class Logger Pattern**

### Logger Declaration
Each class gets its own contextual logger:
```csharp
// Pattern 1: Using class type
private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<ApiService>();

// Pattern 2: Using typeof
private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext(typeof(DatabaseHelper));
```

### Classes Using Serilog
- **DatabaseHelper.cs**: Database operations and migrations
- **ApiService.cs**: HTTP API calls and authentication
- **PatientDetails.cs**: Patient form operations
- **DetailsForm.cs**: Main form operations
- **HomeForm.cs**: Home screen operations
- **TestDataBuilder.cs**: Data construction and validation
- **DataNormalizer.cs**: Data processing
- **PdfManager.cs**: PDF generation

## 5. **Structured Logging Examples**

### Information Logging
```csharp
// Simple message
_logger.Information("Database initialized successfully");

// With parameters (structured)
_logger.Information("Patient Name: {PatientName}, UHID: {UHID}, Doctor: {DoctorName}", 
    name, uhid, doctorName);

// With object properties
_logger.Information("Loading {ClinicianCount} clinicians", response.Clinician.Count);
```

### Error Logging
```csharp
// Exception with context
_logger.Error(ex, "Error loading patient details: {ErrorMessage}", ex.Message);

// Multiple error details
_logger.Error("Upload exception: {Exception}", ex.Message);
_logger.Error("Upload stack trace: {StackTrace}", ex.StackTrace);
```

### Debug Logging
```csharp
// Debug information
_logger.Debug("Database connection opened successfully");
_logger.Debug("Executing device data query: {Query}", deviceSql);
```

### Warning Logging
```csharp
// Non-fatal issues
_logger.Warning("Database Migration Warning: Could not add Name column: {ErrorMessage}", ex.Message);
_logger.Warning("User not logged in, skipping server data fetch");
```

## 6. **Legacy Compatibility (`DebugWindow.cs`)**

### Backward Compatibility
```csharp
public static void Log(string message)
{
    // Redirect legacy calls to Serilog
    LoggerConfig.Logger.Debug("[DebugWindow] {Message}", message);
    
    // Keep old functionality during transition
    if (instance != null && !instance.IsDisposed)
    {
        instance.AppendLog(message);
    }
    Console.WriteLine(message);  // Also maintain console output
}
```

## 7. **Log Output Locations**

### Console Output
```
[14:32:15 INF] ApiService: Login successful for user doctor@example.com
[14:32:16 DBG] DatabaseHelper: Database connection opened successfully
[14:32:16 ERR] PatientDetails: Error loading patient details: Connection timeout
```

### File Output
```
Location: ./logs/neuroappp-20250121.log

[2025-01-21 14:32:15.123 +00:00 INF] ApiService: Login successful for user doctor@example.com
[2025-01-21 14:32:16.456 +00:00 DBG] DatabaseHelper: Database connection opened successfully
[2025-01-21 14:32:16.789 +00:00 ERR] PatientDetails: Error loading patient details: Connection timeout
System.TimeoutException: The operation has timed out.
   at System.Net.Http.HttpClient.SendAsync(...)
```

## 8. **Key Benefits Achieved**

### 1. **Structured Logging**
- Parameters are strongly-typed and searchable
- JSON-friendly format for log analysis tools
- Rich context information automatically included

### 2. **Centralized Configuration**
- Single point to control all logging behavior
- Easy to change log levels, outputs, and formats
- Consistent logging across entire application

### 3. **Multiple Outputs**
- Console for development debugging
- Files for production analysis
- Rolling files to manage disk space
- Easy to add new sinks (email, database, etc.)

### 4. **Performance**
- Lazy evaluation of log messages
- Configurable log levels to reduce overhead
- Structured parameters avoid string concatenation

### 5. **Context Awareness**
- Each class has its own logger context
- Source context automatically included in logs
- Easy to filter logs by component

## 9. **Usage Patterns in the Project**

### Database Operations
```csharp
_logger.Information("=== InsertPatientDetails Start ===");
_logger.Information("Patient Name: {PatientName}, UHID: {UHID}", name, uhid);
// ... database work ...
_logger.Information("=== InsertPatientDetails Complete ===");
```

### API Operations
```csharp
_logger.Information("Login attempt for user: {Username}", username);
try {
    // API call
    _logger.Information("Login successful for user {Username}", username);
} catch (Exception ex) {
    _logger.Error(ex, "Login failed for user {Username}: {ErrorMessage}", username, ex.Message);
}
```

### Migration Management
```csharp
_logger.Information("Database Migration: Adding missing '{ColumnName}' column", "Mobile");
// ... migration work ...
_logger.Information("Database Migration: Successfully added '{ColumnName}' column", "Mobile");
```

## 10. **Best Practices Followed**

1. **Static readonly loggers** per class for performance
2. **Structured parameters** instead of string interpolation
3. **Contextual loggers** using ForContext<T>()
4. **Appropriate log levels** (Debug, Info, Warning, Error, Fatal)
5. **Exception logging** with full context
6. **Lifecycle management** with proper cleanup
7. **Legacy compatibility** during migration period

This implementation provides a professional, maintainable, and scalable logging solution that replaced the previous ad-hoc Console.WriteLine and DebugWindow.Log approaches throughout the codebase.
