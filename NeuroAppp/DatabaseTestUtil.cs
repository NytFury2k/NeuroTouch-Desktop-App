using System;
using System.Data.SQLite;
using System.IO;
using System.Threading;
using Serilog;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public static class DatabaseTestUtil
    {
        public static void TestDatabaseConnection()
        {
            var logger = LoggerConfig.Logger;
            logger.Information("=== Database Connection and Delegate Test START ===");
            
            try
            {
                // Test basic database operations
                DatabaseHelper.InitializeDatabase();
                logger.Information("✓ Database initialization successful");
                
                // Test direct database insertion
                string testHeader = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                string testFooter = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                string testError = "{\"DeviceId\":\"TEST001\",\"DeviceErrors\":[]}";
                string testData = "[{\"TestID\":1,\"TestResult\":[{\"TestPt\":1,\"TestVal\":50}]}]";
                
                logger.Information("Testing direct DatabaseHelper.InsertDeviceData call");
                int result = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testData, 0);
                
                if (result > 0)
                {
                    logger.Information("✓ SUCCESS: Direct database insertion returned ID: {Id}", result);
                }
                else
                {
                    logger.Error("✗ FAILURE: Direct database insertion returned: {Result}", result);
                }
                
                // Test delegate chain
                logger.Information("Testing delegate chain - DatabaseHelperShim.InsertDeviceData");
                if (DatabaseHelperShim.InsertDeviceDataImpl != null)
                {
                    int shimResult = DatabaseHelperShim.InsertDeviceData(testHeader, testFooter, testError, testData, 0);
                    if (shimResult > 0)
                    {
                        logger.Information("✓ SUCCESS: Delegate chain insertion returned ID: {Id}", shimResult);
                    }
                    else
                    {
                        logger.Error("✗ FAILURE: Delegate chain insertion returned: {Result}", shimResult);
                    }
                }
                else
                {
                    logger.Error("✗ CRITICAL ERROR: DatabaseHelperShim.InsertDeviceDataImpl is NULL");
                }
                
                // Test BLE data handler delegate
                logger.Information("Testing BLE data handler delegate");
                if (BleDataHandler.InsertDeviceDataDelegate != null)
                {
                    int bleResult = BleDataHandler.InsertDeviceDataDelegate(testHeader, testFooter, testError, testData, 0);
                    if (bleResult > 0)
                    {
                        logger.Information("✓ SUCCESS: BLE delegate insertion returned ID: {Id}", bleResult);
                    }
                    else
                    {
                        logger.Error("✗ FAILURE: BLE delegate insertion returned: {Result}", bleResult);
                    }
                }
                else
                {
                    logger.Error("✗ CRITICAL ERROR: BleDataHandler.InsertDeviceDataDelegate is NULL");
                }
                
                // Query final row counts
                using (var conn = new SQLiteConnection(DatabaseHelper.GetConnString()))
                {
                    conn.Open();
                    
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM DeviceData", conn))
                    {
                        long deviceDataCount = (long)cmd.ExecuteScalar();
                        logger.Information("DeviceData table now has {Count} rows", deviceDataCount);
                    }
                    
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM deviceTests", conn))
                    {
                        long deviceTestsCount = (long)cmd.ExecuteScalar();
                        logger.Information("deviceTests table now has {Count} rows", deviceTestsCount);
                    }
                }
                
                logger.Information("=== Database Connection and Delegate Test COMPLETE ===");
            }
            catch (Exception ex)
            {
                logger.Error(ex, "Database test failed: {Message}", ex.Message);
            }
        }
        
        public static void TestOriginalDatabaseConnection()
        {
            string dbPath = @"C:\Users\vaish\AppData\Local\NeuroApp.db";
            string connString = $"Data Source={dbPath};Version=3;";
            
            Log.Information("=== Database Connection Test START ===");
            Log.Information($"Database path: {dbPath}");
            Log.Information($"Database exists: {File.Exists(dbPath)}");
            
            try
            {
                // First, try to create a new database if the current one is locked
                string tempDbPath = @"C:\Users\vaish\AppData\Local\NeuroApp_temp.db";
                string tempConnString = $"Data Source={tempDbPath};Version=3;";
                
                // Remove temp database if it exists
                if (File.Exists(tempDbPath))
                {
                    File.Delete(tempDbPath);
                }
                
                Log.Information($"Creating temp database: {tempDbPath}");
                
                using (var conn = new SQLiteConnection(tempConnString))
                {
                    conn.Open();
                    Log.Information("✓ Successfully connected to temp database");
                    
                    // Create device_test table
                    string createTableSql = @"
                        CREATE TABLE IF NOT EXISTS device_test (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            DeviceDataId INTEGER NULL,
                            TYPE INTEGER NOT NULL,
                            Tpoint_r1 REAL NULL,
                            Tpoint_r2 REAL NULL,
                            Tpoint_r3 REAL NULL,
                            Tpoint_r4 REAL NULL,
                            Tpoint_r5 REAL NULL,
                            Tpoint_r6 REAL NULL,
                            Tpoint_l1 REAL NULL,
                            Tpoint_l2 REAL NULL,
                            Tpoint_l3 REAL NULL,
                            Tpoint_l4 REAL NULL,
                            Tpoint_l5 REAL NULL,
                            Tpoint_l6 REAL NULL,
                            CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                        )";
                    
                    using (var cmd = new SQLiteCommand(createTableSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                        Log.Information("✓ Created device_test table");
                    }
                    
                    // Test insert
                    string insertSql = @"
                        INSERT INTO device_test (TYPE, Tpoint_r1, Tpoint_l1, DeviceDataId) 
                        VALUES (@type, @r1, @l1, @deviceDataId)";
                    
                    using (var cmd = new SQLiteCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@type", 1);
                        cmd.Parameters.AddWithValue("@r1", 25.5);
                        cmd.Parameters.AddWithValue("@l1", 30.0);
                        cmd.Parameters.AddWithValue("@deviceDataId", DBNull.Value);
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        Log.Information($"✓ Test insert successful - {rowsAffected} rows affected");
                    }
                    
                    // Test select
                    string selectSql = "SELECT COUNT(*) FROM device_test";
                    using (var cmd = new SQLiteCommand(selectSql, conn))
                    {
                        long count = (long)cmd.ExecuteScalar();
                        Log.Information($"✓ Table contains {count} records");
                    }
                }
                
                Log.Information("=== Temp database test completed successfully ===");
                
                // Now test the actual database with a robust retry mechanism
                Log.Information("=== Testing actual database with retry mechanism ===");
                TestActualDatabaseWithRetry(connString);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database test failed: {ErrorMessage}", ex.Message);
            }
        }
        
        private static void TestActualDatabaseWithRetry(string connString)
        {
            const int maxRetries = 5;
            const int delayMs = 3000; // 3 seconds
            
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    Log.Information($"Attempt {attempt}/{maxRetries} to connect to actual database");
                    
                    using (var conn = new SQLiteConnection(connString))
                    {
                        conn.Open();
                        Log.Information("✓ Connected to actual database");
                        
                        // Set WAL mode and busy timeout
                        using (var walCmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", conn))
                        {
                            string walResult = walCmd.ExecuteScalar()?.ToString();
                            Log.Information($"✓ WAL mode set: {walResult}");
                        }
                        
                        using (var timeoutCmd = new SQLiteCommand("PRAGMA busy_timeout=60000;", conn))
                        {
                            timeoutCmd.ExecuteNonQuery();
                            Log.Information("✓ Busy timeout set to 60 seconds");
                        }
                        
                        // Test actual data insertion
                        string testDataJson = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":25},{""TestPt"":7,""TestVal"":30}]}]";
                        bool success = TestDirectInsertion(conn, testDataJson);
                        
                        if (success)
                        {
                            Log.Information("✓ Direct insertion test successful!");
                            return; // Success!
                        }
                        else
                        {
                            Log.Warning("Direct insertion test failed, will retry");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning($"Attempt {attempt} failed: {ex.Message}");
                    
                    if (attempt < maxRetries)
                    {
                        Log.Information($"Waiting {delayMs}ms before retry...");
                        Thread.Sleep(delayMs);
                    }
                    else
                    {
                        Log.Error($"All {maxRetries} attempts failed");
                        throw;
                    }
                }
            }
        }
        
        private static bool TestDirectInsertion(SQLiteConnection conn, string testDataJson)
        {
            try
            {
                // Simple direct insertion test
                string insertSql = @"
                    INSERT INTO device_test (TYPE, Tpoint_r1, Tpoint_l1, DeviceDataId, CreatedAt) 
                    VALUES (@type, @r1, @l1, @deviceDataId, @createdAt)";
                
                using (var cmd = new SQLiteCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@type", 1);
                    cmd.Parameters.AddWithValue("@r1", 25.0);
                    cmd.Parameters.AddWithValue("@l1", 30.0);
                    cmd.Parameters.AddWithValue("@deviceDataId", DBNull.Value);
                    cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);
                    
                    int rowsAffected = cmd.ExecuteNonQuery();
                    Log.Information($"✓ Test insertion completed - {rowsAffected} rows affected");
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Test insertion failed: {ErrorMessage}", ex.Message);
                return false;
            }
        }
    }
}
