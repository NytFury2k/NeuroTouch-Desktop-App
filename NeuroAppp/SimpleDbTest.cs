using System;
using System.Data.SQLite;
using System.IO;
using NeuroAppp;
using NeuroAppp.Logging;
using NeuroAppp.Shared;

namespace NeuroAppp
{
    public class SimpleDbTest
    {
        public static void TestCurrentDatabase()
        {
            Console.WriteLine("=== DATABASE STRUCTURE VERIFICATION ===");
            
            try
            {
                // Initialize database
                DatabaseHelper.InitializeDatabase();
                Console.WriteLine("✓ Database initialized");
                
                // Check table structure
                string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NeuroApp.db");
                Console.WriteLine($"Database path: {dbPath}");
                Console.WriteLine($"Database exists: {File.Exists(dbPath)}");
                
                using (var conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    conn.Open();
                    
                    // List all tables
                    Console.WriteLine("\n=== EXISTING TABLES ===");
                    using (var cmd = new SQLiteCommand("SELECT name FROM sqlite_master WHERE type='table'", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string tableName = reader["name"].ToString();
                            Console.WriteLine($"Table: {tableName}");
                        }
                    }
                    
                    // Check DeviceData table structure
                    Console.WriteLine("\n=== DEVICEDATA TABLE STRUCTURE ===");
                    using (var cmd = new SQLiteCommand("PRAGMA table_info(DeviceData)", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Column: {reader["name"]} ({reader["type"]})");
                        }
                    }
                    
                    // Check for any deviceTests or device_test tables
                    Console.WriteLine("\n=== CHECKING FOR OLD TEST TABLES ===");
                    string[] oldTables = { "deviceTests", "device_test", "test_results" };
                    foreach (string table in oldTables)
                    {
                        using (var cmd = new SQLiteCommand($"SELECT name FROM sqlite_master WHERE type='table' AND name='{table}'", conn))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                Console.WriteLine($"⚠ WARNING: Old table '{table}' still exists!");
                            }
                            else
                            {
                                Console.WriteLine($"✓ Old table '{table}' does not exist");
                            }
                        }
                    }
                    
                    // Test data insertion
                    Console.WriteLine("\n=== TESTING DATA INSERTION ===");
                    string testHeader = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                    string testFooter = "{\"SoftwareVersion\":\"1.0\",\"DeviceID\":\"TEST001\",\"RecordCount\":1}";
                    string testError = "{\"DeviceId\":\"TEST001\",\"DeviceErrors\":[]}";
                    string testData = "[{\"TestID\":1,\"TestResult\":[{\"TestPt\":1,\"TestVal\":50}]}]";
                    
                    int insertResult = DatabaseHelper.InsertDeviceData(testHeader, testFooter, testError, testData, 0);
                    Console.WriteLine($"Insert result: {insertResult}");
                    
                    if (insertResult > 0)
                    {
                        Console.WriteLine("✓ Data insertion successful");
                        
                        // Verify the inserted data
                        using (var cmd = new SQLiteCommand("SELECT * FROM DeviceData WHERE Id = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", insertResult);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    Console.WriteLine($"Inserted data verified:");
                                    Console.WriteLine($"  ID: {reader["Id"]}");
                                    Console.WriteLine($"  Header: {reader["Header"]}");
                                    Console.WriteLine($"  Tests: {reader["Tests"]}");
                                    Console.WriteLine($"  Timestamp: {reader["Timestamp"]}");
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("✗ Data insertion failed");
                    }
                    
                    // Show total row count
                    using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM DeviceData", conn))
                    {
                        long count = (long)cmd.ExecuteScalar();
                        Console.WriteLine($"Total DeviceData rows: {count}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
    }
}
