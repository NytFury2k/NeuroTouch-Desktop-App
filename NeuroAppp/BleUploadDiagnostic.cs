using System;
using NeuroAppp;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public static class BleUploadDiagnostic
    {
        public static void RunDiagnostics()
        {
            var logger = LoggerConfig.Logger.ForContext(typeof(BleUploadDiagnostic));
            
            try 
            {
                logger.Information("=== BLE Upload Diagnostics START ===");
                
                // Test 1: Database initialization
                logger.Information("1. Testing database initialization...");
                DatabaseHelper.InitializeDatabase();
                logger.Information("✓ Database initialized successfully");
                
                // Test 1.5: Connection string verification
                logger.Information("1.5. Testing connection string generation...");
                string connString = DatabaseHelper.GetConnectionString();
                logger.Information("Connection string: '{ConnString}'", connString);
                
                // Test what GetDbPath returns too
                string dbPath = DatabaseHelper.GetDatabasePath();
                logger.Information("Database path: '{DbPath}'", dbPath);
                
                // Test 2: Delegate setup (simplified - only DeviceData storage)
                logger.Information("2. Testing simplified delegate setup...");
                DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;
                BleDataHandler.InsertDeviceDataDelegate = DatabaseHelperShim.InsertDeviceData;
                
                // Verify delegates are set
                if (BleDataHandler.InsertDeviceDataDelegate != null)
                {
                    logger.Information("✓ BleDataHandler delegate set successfully");
                }
                else
                {
                    logger.Error("✗ BleDataHandler delegate is null");
                }
                
                if (DatabaseHelperShim.InsertDeviceDataImpl != null)
                {
                    logger.Information("✓ DatabaseHelperShim delegate set successfully");
                }
                else
                {
                    logger.Error("✗ DatabaseHelperShim delegate is null");
                }
                
                // Test 3: Simplified device data insertion (only DeviceData table)
                logger.Information("3. Testing simplified device data insertion (DeviceData table only)...");
                string testHeader = "{\"SoftwareVersion\":\"2.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                string testFooter = "{\"SoftwareVersion\":\"2.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                string testError = "{\"DeviceErrors\":[]}";
                string testTests = "[{\"TestID\":1,\"TestResult\":[{\"TestPt\":1,\"TestVal\":25}]}]";
                
                int directResult = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testTests, 0);
                if (directResult > 0)
                {
                    logger.Information("✓ Simplified device data insertion completed successfully with ID: {Id}", directResult);
                }
                else
                {
                    logger.Error("✗ Simplified device data insertion failed");
                }
                
                // Test 4: Updated InsertDeviceData (now uses direct insertion)
                logger.Information("4. Testing updated InsertDeviceData (should use direct insertion)...");
                int insertedId = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testTests, 0);
                if (insertedId == -1)
                {
                    logger.Information("✓ Device data processed successfully using direct insertion mode (ID: -1)");
                }
                else if (insertedId > 0)
                {
                    logger.Information("✓ Device data inserted successfully with ID: {InsertedId}", insertedId);
                }
                else
                {
                    logger.Error("✗ Device data insertion failed");
                }
                
                // Test 5: Test via DatabaseHelperShim
                logger.Information("5. Testing device data insert via DatabaseHelperShim...");
                int shimInsertedId = DatabaseHelperShim.InsertDeviceData(testHeader, testFooter, testError, testTests, 1);
                if (shimInsertedId == -1)
                {
                    logger.Information("✓ Device data processed via shim using direct insertion mode (ID: -1)");
                }
                else if (shimInsertedId > 0)
                {
                    logger.Information("✓ Device data inserted via shim with ID: {ShimInsertedId}", shimInsertedId);
                }
                else
                {
                    logger.Error("✗ Device data insertion via shim failed");
                }
                
                // Test 6: Test last inserted ID tracking
                logger.Information("6. Testing last inserted ID tracking...");
                int lastId = DatabaseHelper.LastInsertedDeviceDataId;
                logger.Information("Last inserted ID: {LastId}", lastId);
                
                if (shimInsertedId == lastId)
                {
                    logger.Information("✓ ID tracking working correctly");
                }
                else
                {
                    logger.Warning("ID mismatch: shimInserted={ShimInsertedId}, tracked={LastId}", shimInsertedId, lastId);
                }
                
                // Test 6: Test data retrieval by ID
                logger.Information("6. Testing data retrieval by ID...");
                var (header, footer, error, tests) = DatabaseHelper.GetDeviceDataById(shimInsertedId);
                if (header != null && tests != null)
                {
                    logger.Information("✓ Data retrieved successfully by ID");
                }
                else
                {
                    logger.Error("✗ Failed to retrieve data by ID");
                }
                
                // Test 7: Test BLE data handler delegate invocation
                logger.Information("7. Testing BLE delegate invocation...");
                try
                {
                    var delegateResult = BleDataHandler.InsertDeviceDataDelegate?.Invoke(testHeader, testFooter, testError, testTests, 2);
                    logger.Information("✓ BLE delegate invoked successfully, returned ID: {DelegateResult}", delegateResult);
                }
                catch (Exception delegateEx)
                {
                    logger.Error(delegateEx, "✗ BLE delegate invocation failed: {ErrorMessage}", delegateEx.Message);
                }
                
                logger.Information("=== BLE Upload Diagnostics COMPLETE ===");
                logger.Information("All core components tested. If all tests passed, BLE upload should work.");
                
            } 
            catch (Exception ex) 
            {
                logger.Error(ex, "✗ Critical error during diagnostics: {ErrorMessage}", ex.Message);
                logger.Error("Stack trace: {StackTrace}", ex.StackTrace);
            }
        }
    }
}
