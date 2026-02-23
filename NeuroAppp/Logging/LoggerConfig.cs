using Serilog;
using Serilog.Events;
using System;
using System.IO;

namespace NeuroAppp.Logging
{
    /// <summary>
    /// Centralized logging configuration using Serilog with environment-based settings
    /// </summary>
    public static class LoggerConfig
    {
        private static ILogger? _logger;
        private static readonly object _lock = new object();

        /// <summary>
        /// Get the configured logger instance
        /// </summary>
        public static ILogger Logger
        {
            get
            {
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

        /// <summary>
        /// Initialize the logger with environment-based configuration
        /// </summary>
        private static void InitializeLogger()
        {
            // Get environment (default to Development if not set)
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
            
            var logDirectory = Path.Combine(Environment.CurrentDirectory, "logs");
            Directory.CreateDirectory(logDirectory);
            var logFilePath = Path.Combine(logDirectory, "neuroappp-.log");

            // Create logger configuration
            var loggerConfiguration = new LoggerConfiguration()
                .Enrich.FromLogContext();

            // Configure based on environment
            if (environment == "Production")
            {
                // Production: Only file logging, Warning level and above
                loggerConfiguration
                    .MinimumLevel.Warning()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                    .MinimumLevel.Override("System", LogEventLevel.Error)
                    .WriteTo.File(
                        logFilePath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 3,
                        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
            }
            else
            {
                // Development: Console + File logging, Debug level and above
                loggerConfiguration
                    .MinimumLevel.Debug()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("System", LogEventLevel.Warning)
                    .WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
                    .WriteTo.File(
                        logFilePath,
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7,
                        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}");
                        
                // Test console output to verify console is working
                Console.WriteLine("=== CONSOLE TEST: LoggerConfig Development mode - Console should be working ===");
            }

            _logger = loggerConfiguration.CreateLogger();

            // Log initialization
            _logger.Information("Logger initialized for NeuroAppp - Environment: {Environment}", environment);
        }

        /// <summary>
        /// Close and flush the logger
        /// </summary>
        public static void CloseAndFlush()
        {
            _logger?.Information("Closing logger");
            Log.CloseAndFlush();
        }
    }
}
