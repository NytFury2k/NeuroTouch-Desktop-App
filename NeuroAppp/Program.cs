using System.Windows.Forms; // Add this using directive
using System.Runtime.InteropServices;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    internal static class Program
    {
        // Import AllocConsole function from kernel32.dll
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // Check for test mode
            if (args.Length > 0 && args[0] == "--test-device-table")
            {
                // Run in console mode for testing
                AllocConsole();
                var testLogger = LoggerConfig.Logger;
                NeuroAppp.Shared.LogHelper.SetSerilogLogger(testLogger);
                DeviceTestTableTester.TestDeviceTestTable();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }
            
            // Check for BLE diagnostics mode
            if (args.Length > 0 && args[0] == "--test-ble-upload")
            {
                // Run in console mode for BLE diagnostics
                AllocConsole();
                var testLogger = LoggerConfig.Logger;
                NeuroAppp.Shared.LogHelper.SetSerilogLogger(testLogger);
                BleUploadDiagnostic.RunDiagnostics();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }
            
            // Check for BLE data flow test mode
            if (args.Length > 0 && args[0] == "--test-ble-flow")
            {
                // Run in console mode for BLE data flow testing
                AllocConsole();
                var testLogger = LoggerConfig.Logger;
                NeuroAppp.Shared.LogHelper.SetSerilogLogger(testLogger);
                BleDataFlowTest.TestBleDataFlow();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }
            
            // Check for database test mode
            if (args.Length > 0 && args[0] == "--test-database")
            {
                // Run in console mode for database testing
                AllocConsole();
                var testLogger = LoggerConfig.Logger;
                NeuroAppp.Shared.LogHelper.SetSerilogLogger(testLogger);
                DatabaseTestUtil.TestDatabaseConnection();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }
            
            // Check for simple database test mode
            if (args.Length > 0 && args[0] == "--test-simple-db")
            {
                // Run in console mode for simple database testing
                AllocConsole();
                var testLogger = LoggerConfig.Logger;
                NeuroAppp.Shared.LogHelper.SetSerilogLogger(testLogger);
                SimpleDbTest.TestCurrentDatabase();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
                return;
            }

            // Set environment for production deployment
            // In production, this should be set via environment variables or deployment configuration
            #if DEBUG
                Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
                // Allocate a console for this Windows Forms app (for debugging) - MUST be before logger init
                AllocConsole();
            #else
                Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Production");
            #endif

            // Initialize Serilog logging AFTER console allocation
            var logger = LoggerConfig.Logger;
            
            // Initialize shared LogHelper with Serilog logger for BLE data logging
            NeuroAppp.Shared.LogHelper.SetSerilogLogger(logger);
            
            // CRITICAL: Set up DatabaseHelperShim delegate FIRST, before setting up BleDataHandler
            LoggerConfig.Logger.Information("Setting up database delegate for BLE data handling with DeviceData + deviceTests approach");
            NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;
            LoggerConfig.Logger.Information("Database delegate set successfully to InsertDeviceData method: {MethodName}", nameof(DatabaseHelper.InsertDeviceData));
            
            // Setup BLE data handler delegate to use the shim (consistent with BluetoothLowEnergy app)
            NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
            LoggerConfig.Logger.Information("BLE data handler delegate configured to use DatabaseHelperShim.InsertDeviceData");
            
            // Verify delegate chain is properly configured
            if (NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate != null)
            {
                LoggerConfig.Logger.Information("DELEGATE VERIFICATION: BleDataHandler.InsertDeviceDataDelegate is properly set");
                if (NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl != null)
                {
                    LoggerConfig.Logger.Information("DELEGATE VERIFICATION: DatabaseHelperShim.InsertDeviceDataImpl is properly set");
                }
                else
                {
                    LoggerConfig.Logger.Error("DELEGATE ERROR: DatabaseHelperShim.InsertDeviceDataImpl is NULL!");
                }
            }
            else
            {
                LoggerConfig.Logger.Error("DELEGATE ERROR: BleDataHandler.InsertDeviceDataDelegate is NULL!");
            }
            
            // Only log startup in Development
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
            if (environment == "Development")
            {
                LoggerConfig.Logger.Information("Application starting up - Console should now be visible");
                LoggerConfig.Logger.Information("Console allocated and logger initialized successfully");
                LoggerConfig.Logger.Information("Shared LogHelper configured with Serilog integration");
            }
            
            // Start the robust pipe server for BLE communication
            LoggerConfig.Logger.Information("Starting NeuroAppp pipe server for BLE communication");
            NeuroApppPipeServer.Start();
            LoggerConfig.Logger.Information("Pipe server started successfully");
            
            // Ensure DatabaseHelper static constructor runs
            LoggerConfig.Logger.Information("Initializing database system");
            var _ = typeof(DatabaseHelper);
            
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            try
            {
                DatabaseHelper.InitializeDatabase();
                if (environment == "Development")
                {
                    LoggerConfig.Logger.Information("Database initialized successfully");
                }
            }
            catch (Exception ex)
            {
                LoggerConfig.Logger.Error(ex, "Failed to initialize database");
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            // Choose your startup form:
            // For production with authentication:
            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                LoggerConfig.Logger.Fatal(ex, "Unhandled exception in application");
                MessageBox.Show($"Application error: {ex.Message}", "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (environment == "Development")
                {
                    LoggerConfig.Logger.Information("Application shutting down");
                }
                LoggerConfig.CloseAndFlush();
            }
            
            // For development/testing - running DetailsForm directly (commented out):
            // SetupDevelopmentSession();
            // Application.Run(new DetailsForm());
        }
          // Helper method for development mode
        private static void SetupDevelopmentSession()
        {
            // Set up a fake session for development/testing
            SessionManager.SessionId = "dev_session_123";
            SessionManager.SessionToken = "dev_token_456";
            SessionManager.UserId = "dev_user_789";
            SessionManager.Username = "Developer";
            LoggerConfig.Logger.Information("Development session established");
        }
    }
}

