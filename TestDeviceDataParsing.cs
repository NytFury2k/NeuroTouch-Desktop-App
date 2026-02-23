using System;
using System.Text.Json;
using NeuroAppp;
using NeuroAppp.Logging;

public class TestDeviceDataParsing
{
    public static void Main()
    {
        Console.WriteLine("=== Testing Device Test Data Parsing ===");
        
        try
        {
            // Initialize logging
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
            var logger = LoggerConfig.Logger;
            NeuroAppp.Shared.LogHelper.SetSerilogLogger(logger);
            
            // Initialize database
            DatabaseHelper.InitializeDatabase();
            Console.WriteLine("✅ Database initialized");
            
            // Test data from user's example
            string testJson = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":17},{""TestPt"":2,""TestVal"":21},{""TestPt"":3,""TestVal"":8},{""TestPt"":4,""TestVal"":37},{""TestPt"":5,""TestVal"":50},{""TestPt"":6,""TestVal"":17},{""TestPt"":7,""TestVal"":9},{""TestPt"":8,""TestVal"":9},{""TestPt"":9,""TestVal"":12},{""TestPt"":10,""TestVal"":50},{""TestPt"":11,""TestVal"":41},{""TestPt"":12,""TestVal"":11}]},{""TestID"":2,""TestResult"":[{""TestPt"":1,""TestVal"":6},{""TestPt"":2,""TestVal"":6},{""TestPt"":3,""TestVal"":10},{""TestPt"":4,""TestVal"":14},{""TestPt"":5,""TestVal"":0},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":16},{""TestPt"":9,""TestVal"":22},{""TestPt"":10,""TestVal"":24},{""TestPt"":11,""TestVal"":24},{""TestPt"":12,""TestVal"":24}]},{""TestID"":3,""TestResult"":[{""TestPt"":1,""TestVal"":22},{""TestPt"":2,""TestVal"":0},{""TestPt"":3,""TestVal"":22},{""TestPt"":4,""TestVal"":22},{""TestPt"":5,""TestVal"":22},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":0},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":22},{""TestPt"":11,""TestVal"":22},{""TestPt"":12,""TestVal"":22}]},{""TestID"":4,""TestResult"":[{""TestPt"":1,""TestVal"":0},{""TestPt"":2,""TestVal"":23},{""TestPt"":3,""TestVal"":22},{""TestPt"":4,""TestVal"":21},{""TestPt"":5,""TestVal"":21},{""TestPt"":6,""TestVal"":21},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":21},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":21},{""TestPt"":11,""TestVal"":21},{""TestPt"":12,""TestVal"":21}]},{""TestID"":5,""TestResult"":[{""TestPt"":1,""TestVal"":0},{""TestPt"":2,""TestVal"":0},{""TestPt"":3,""TestVal"":0},{""TestPt"":4,""TestVal"":0},{""TestPt"":5,""TestVal"":0},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":0},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":0},{""TestPt"":11,""TestVal"":0},{""TestPt"":12,""TestVal"":0}]}]";
            
            Console.WriteLine("\n🧪 Inserting test device data...");
            
            // Insert device data - this should trigger the device_test parsing
            DatabaseHelper.InsertDeviceData("test_header", "test_footer", "test_error", testJson, 0);
            
            Console.WriteLine("✅ Device data inserted");
            
            // Verify the results
            Console.WriteLine("\n📊 Checking device_test table...");
            
            string dbPath = DatabaseHelper.GetDatabasePath();
            using (var conn = new System.Data.SQLite.SQLiteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                
                var cmd = new System.Data.SQLite.SQLiteCommand("SELECT COUNT(*) FROM device_test", conn);
                var count = cmd.ExecuteScalar();
                
                Console.WriteLine($"Records in device_test table: {count}");
                
                if (Convert.ToInt32(count) > 0)
                {
                    var selectCmd = new System.Data.SQLite.SQLiteCommand("SELECT TYPE, Tpoint_r1, Tpoint_r2, Tpoint_r3, Tpoint_r4, Tpoint_r5, Tpoint_r6, Tpoint_l1, Tpoint_l2, Tpoint_l3, Tpoint_l4, Tpoint_l5, Tpoint_l6 FROM device_test ORDER BY TYPE", conn);
                    using (var reader = selectCmd.ExecuteReader())
                    {
                        Console.WriteLine("\nParsed data in device_test table:");
                        Console.WriteLine("TYPE | R1  R2  R3  R4  R5  R6 | L1  L2  L3  L4  L5  L6");
                        Console.WriteLine("-----|---------------------|--------------------");
                        
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["TYPE"],4} | {reader["Tpoint_r1"],2} {reader["Tpoint_r2"],2} {reader["Tpoint_r3"],2} {reader["Tpoint_r4"],2} {reader["Tpoint_r5"],2} {reader["Tpoint_r6"],2} | {reader["Tpoint_l1"],2} {reader["Tpoint_l2"],2} {reader["Tpoint_l3"],2} {reader["Tpoint_l4"],2} {reader["Tpoint_l5"],2} {reader["Tpoint_l6"],2}");
                        }
                    }
                    
                    Console.WriteLine("\n✅ device_test table populated successfully!");
                    Console.WriteLine("\nExpected vs Actual:");
                    Console.WriteLine("TestID 1: Expected R[17,21,8,37,50,17] L[9,9,12,50,41,11]");
                    Console.WriteLine("TestID 2: Expected R[6,6,10,14,0,0] L[0,16,22,24,24,24]");
                }
                else
                {
                    Console.WriteLine("❌ No records found in device_test table");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
