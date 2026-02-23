using System;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public static class BleDataFlowTest
    {
        public static void TestBleDataFlow()
        {
            var logger = LoggerConfig.Logger;
            logger.Information("=== BLE Data Flow Test START ===");
            
            try
            {
                // Initialize database first
                DatabaseHelper.InitializeDatabase();
                logger.Information("✓ Database initialized");
                
                // Set up delegate chain as done in Program.cs
                NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;
                NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
                logger.Information("✓ Delegate chain configured");
                
                // Create test data matching the BleDataHandler output format
                string testHeader = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":5}";
                string testFooter = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":5}";
                string testError = "{\"DeviceId\":\"TEST001\",\"DeviceErrors\":[]}";
                
                // Create test data that matches the BleDataHandler format: array of objects with TestID and TestResult
                string testData = "[" +
                    "{\"TestID\":1,\"TestResult\":[" +
                        "{\"TestPt\":1,\"TestVal\":50},{\"TestPt\":2,\"TestVal\":51},{\"TestPt\":3,\"TestVal\":52}," +
                        "{\"TestPt\":4,\"TestVal\":53},{\"TestPt\":5,\"TestVal\":54},{\"TestPt\":6,\"TestVal\":55}," +
                        "{\"TestPt\":7,\"TestVal\":60},{\"TestPt\":8,\"TestVal\":61},{\"TestPt\":9,\"TestVal\":62}," +
                        "{\"TestPt\":10,\"TestVal\":63},{\"TestPt\":11,\"TestVal\":64},{\"TestPt\":12,\"TestVal\":65}" +
                    "]}," +
                    "{\"TestID\":2,\"TestResult\":[" +
                        "{\"TestPt\":1,\"TestVal\":40},{\"TestPt\":2,\"TestVal\":41},{\"TestPt\":3,\"TestVal\":42}," +
                        "{\"TestPt\":4,\"TestVal\":43},{\"TestPt\":5,\"TestVal\":44},{\"TestPt\":6,\"TestVal\":45}," +
                        "{\"TestPt\":7,\"TestVal\":70},{\"TestPt\":8,\"TestVal\":71},{\"TestPt\":9,\"TestVal\":72}," +
                        "{\"TestPt\":10,\"TestVal\":73},{\"TestPt\":11,\"TestVal\":74},{\"TestPt\":12,\"TestVal\":75}" +
                    "]}" +
                "]";
                
                logger.Information("Test data created - JSON length: {Length}", testData.Length);
                logger.Information("Test data preview: {Preview}", testData.Substring(0, Math.Min(testData.Length, 150)) + "...");
                
                // Test 1: Direct DatabaseHelper.InsertDeviceData call
                logger.Information("=== TEST 1: Direct DatabaseHelper.InsertDeviceData ===");
                int directResult = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testData, 0);
                logger.Information("Direct insertion result: {Result}", directResult);
                
                // Test 2: Through DatabaseHelperShim
                logger.Information("=== TEST 2: Through DatabaseHelperShim ===");
                int shimResult = DatabaseHelperShim.InsertDeviceData(testHeader, testFooter, testError, testData, 0);
                logger.Information("Shim insertion result: {Result}", shimResult);
                
                // Test 3: Through BLE delegate
                logger.Information("=== TEST 3: Through BLE delegate ===");
                int bleResult = BleDataHandler.InsertDeviceDataDelegate?.Invoke(testHeader, testFooter, testError, testData, 0) ?? -1;
                logger.Information("BLE delegate insertion result: {Result}", bleResult);
                
                // Check final database state
                using (var conn = new System.Data.SQLite.SQLiteConnection(DatabaseHelper.GetConnString()))
                {
                    conn.Open();
                    
                    using (var cmd = new System.Data.SQLite.SQLiteCommand("SELECT COUNT(*) FROM DeviceData", conn))
                    {
                        long deviceDataCount = (long)cmd.ExecuteScalar();
                        logger.Information("DeviceData table final count: {Count}", deviceDataCount);
                    }
                    
                    // Show latest entries
                    using (var cmd = new System.Data.SQLite.SQLiteCommand("SELECT Id, Timestamp FROM DeviceData ORDER BY Id DESC LIMIT 3", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        logger.Information("Latest DeviceData entries:");
                        while (reader.Read())
                        {
                            logger.Information("  ID: {Id}, Timestamp: {Timestamp}", reader["Id"], reader["Timestamp"]);
                        }
                    }
                }
                
                logger.Information("=== BLE Data Flow Test COMPLETE ===");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "BLE Data Flow Test failed: {Message}", ex.Message);
            }
        }
    }
}
