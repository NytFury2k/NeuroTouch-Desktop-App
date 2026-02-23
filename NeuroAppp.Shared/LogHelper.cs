using System;
using System.IO;

namespace NeuroAppp.Shared
{
    /// <summary>
    /// Centralized logging helper that integrates with Serilog for unified logging
    /// Falls back to file logging if Serilog is not available
    /// </summary>
    public static class LogHelper
    {
        private static readonly string LogDirectory;
        private static readonly string RawLogsDirectory;
        private static readonly string DebugLogPath;
        private static readonly object LogLock = new object();
        
        // Serilog logger reference - will be set by main application
        private static Serilog.ILogger _serilogLogger;
        
        /// <summary>
        /// Set the Serilog logger instance for unified logging
        /// </summary>
        public static void SetSerilogLogger(Serilog.ILogger logger)
        {
            _serilogLogger = logger;
        }

        static LogHelper()
        {
            // Use application directory as base for all logging
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            
            LogDirectory = baseDir;
            RawLogsDirectory = Path.Combine(baseDir, "ble_raw_logs");
            DebugLogPath = Path.Combine(baseDir, "ble_debug.log");
            
            // Ensure raw logs directory exists
            try
            {
                if (!Directory.Exists(RawLogsDirectory))
                {
                    Directory.CreateDirectory(RawLogsDirectory);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not create raw logs directory: {ex.Message}");
            }
        }

        /// <summary>
        /// Logs a message using Serilog if available, falls back to file logging
        /// </summary>
        public static void LogDebug(string message)
        {
            // Try Serilog first
            if (_serilogLogger != null)
            {
                try
                {
                    _serilogLogger.Debug("[BLE_SHARED] {Message}", message);
                    return;
                }
                catch
                {
                    // Fall through to file logging if Serilog fails
                }
            }
            
            // Fallback to file logging
            lock (LogLock)
            {
                try
                {
                    File.AppendAllText(DebugLogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
                }
                catch (Exception ex)
                {
                    // Fallback to console if file logging fails
                    Console.WriteLine($"[BLE_LOG_FALLBACK] Log failed: {ex.Message}");
                    Console.WriteLine($"[BLE_LOG_FALLBACK] Original message: {message}");
                }
            }
        }

        /// <summary>
        /// Safely logs a message (catches any exceptions) - prefers Serilog
        /// </summary>
        public static void SafeLogDebug(string message)
        {
            try
            {
                LogDebug(message);
            }
            catch
            {
                // Completely silent fallback - but try console as last resort
                try
                {
                    Console.WriteLine($"[BLE_SAFE_LOG] {message}");
                }
                catch
                {
                    // Truly silent now
                }
            }
        }

        /// <summary>
        /// Gets the path for raw logs directory
        /// </summary>
        public static string GetRawLogsDirectory()
        {
            return RawLogsDirectory;
        }

        /// <summary>
        /// Writes raw BLE data to a file in the raw logs directory
        /// </summary>
        public static void WriteRawBleData(byte[] data, string filePrefix = "ble_raw")
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                string fileName = $"{filePrefix}_{timestamp}_{data?.Length ?? 0}_{Guid.NewGuid().ToString("N")[..6]}.bin";
                string filePath = Path.Combine(RawLogsDirectory, fileName);
                
                File.WriteAllBytes(filePath, data ?? Array.Empty<byte>());
                SafeLogDebug($"[RAW FILE] Wrote {filePath} (len={data?.Length})");
            }
            catch (Exception ex)
            {
                SafeLogDebug($"[ERROR] Failed to write raw BLE data: {ex.Message}");
            }
        }

        /// <summary>
        /// Writes partial BLE data to a file in the raw logs directory
        /// </summary>
        public static void WritePartialBleData(byte[] data, string filePrefix = "ble_partial")
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                string fileName = $"{filePrefix}_{timestamp}_{data?.Length ?? 0}_{Guid.NewGuid().ToString("N")[..6]}.bin";
                string filePath = Path.Combine(RawLogsDirectory, fileName);
                
                File.WriteAllBytes(filePath, data ?? Array.Empty<byte>());
                SafeLogDebug($"[RAW PARTIAL] Wrote {filePath} (len={data?.Length})");
            }
            catch (Exception ex)
            {
                SafeLogDebug($"[ERROR] Failed to write partial BLE buffer: {ex.Message}");
            }
        }
    }
}
