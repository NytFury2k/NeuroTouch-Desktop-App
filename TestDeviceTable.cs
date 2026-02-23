using System;
using System.Data.SQLite;
using System.Text.Json;
using NeuroAppp;
using NeuroAppp.Logging;

class TestDeviceTable
{
    static void Main()
    {
        try
        {
            Console.WriteLine("=== Testing device_test Table Implementation ===");
            
            // Initialize logging for testing
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Development");
            var logger = LoggerConfig.Logger;
            
            Console.WriteLine("Initializing database...");
            
            // Initialize database (this will create tables)
            DatabaseHelper.InitializeDatabase();
            Console.WriteLine("✅ Database initialized successfully");
            
            // Check if device_test table exists
            string dbPath = DatabaseHelper.GetDatabasePath();
            Console.WriteLine($"Database path: {dbPath}");
            
            using (var conn = new SQLiteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                
                // Check table schema
                var cmd = new SQLiteCommand("PRAGMA table_info(device_test)", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n📋 device_test table schema:");
                    while (reader.Read())
                    {
                        Console.WriteLine($"  {reader["name"]} - {reader["type"]}");
                    }
                }
                
                // Test sample data insertion
                string sampleTestData = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":17},{""TestPt"":2,""TestVal"":21},{""TestPt"":3,""TestVal"":8},{""TestPt"":4,""TestVal"":37},{""TestPt"":5,""TestVal"":50},{""TestPt"":6,""TestVal"":17},{""TestPt"":7,""TestVal"":9},{""TestPt"":8,""TestVal"":9},{""TestPt"":9,""TestVal"":12},{""TestPt"":10,""TestVal"":50},{""TestPt"":11,""TestVal"":41},{""TestPt"":12,""TestVal"":11}]},{""TestID"":2,""TestResult"":[{""TestPt"":1,""TestVal"":6},{""TestPt"":2,""TestVal"":6},{""TestPt"":3,""TestVal"":10},{""TestPt"":4,""TestVal"":14},{""TestPt"":5,""TestVal"":0},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":16},{""TestPt"":9,""TestVal"":22},{""TestPt"":10,""TestVal"":24},{""TestPt"":11,""TestVal"":24},{""TestPt"":12,""TestVal"":24}]},{""TestID"":3,""TestResult"":[{""TestPt"":1,""TestVal"":22},{""TestPt"":2,""TestVal"":0},{""TestPt"":3,""TestVal"":22},{""TestPt"":4,""TestVal"":22},{""TestPt"":5,""TestVal"":22},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":0},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":22},{""TestPt"":11,""TestVal"":22},{""TestPt"":12,""TestVal"":22}]},{""TestID"":4,""TestResult"":[{""TestPt"":1,""TestVal"":0},{""TestPt"":2,""TestVal"":23},{""TestPt"":3,""TestVal"":22},{""TestPt"":4,""TestVal"":21},{""TestPt"":5,""TestVal"":21},{""TestPt"":6,""TestVal"":21},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":21},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":21},{""TestPt"":11,""TestVal"":21},{""TestPt"":12,""TestVal"":21}]},{""TestID"":5,""TestResult"":[{""TestPt"":1,""TestVal"":0},{""TestPt"":2,""TestVal"":0},{""TestPt"":3,""TestVal"":0},{""TestPt"":4,""TestVal"":0},{""TestPt"":5,""TestVal"":0},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":0},{""TestPt"":9,""TestVal"":0},{""TestPt"":10,""TestVal"":0},{""TestPt"":11,""TestVal"":0},{""TestPt"":12,""TestVal"":0}]}]";
                
                Console.WriteLine("\n🧪 Testing sample data insertion...");
                
                // Insert sample device data first
                DatabaseHelper.InsertDeviceData("test_header", "test_footer", "test_error", sampleTestData, 0);
                Console.WriteLine("✅ Sample device data inserted with test parsing");
                
                // Query the device_test table to verify data
                var queryCmd = new SQLiteCommand("SELECT * FROM device_test ORDER BY TYPE", conn);
                using (var queryReader = queryCmd.ExecuteReader())
                {
                    Console.WriteLine("\n📊 Inserted test data:");
                    Console.WriteLine("TYPE | R1  R2  R3  R4  R5  R6 | L1  L2  L3  L4  L5  L6");
                    Console.WriteLine("-----|---------------------|--------------------");
                    
                    while (queryReader.Read())
                    {
                        Console.WriteLine($"{queryReader["TYPE"],4} | {queryReader["Tpoint_r1"],2} {queryReader["Tpoint_r2"],2} {queryReader["Tpoint_r3"],2} {queryReader["Tpoint_r4"],2} {queryReader["Tpoint_r5"],2} {queryReader["Tpoint_r6"],2} | {queryReader["Tpoint_l1"],2} {queryReader["Tpoint_l2"],2} {queryReader["Tpoint_l3"],2} {queryReader["Tpoint_l4"],2} {queryReader["Tpoint_l5"],2} {queryReader["Tpoint_l6"],2}");
                    }
                }
                
                Console.WriteLine("\n✅ Test completed successfully!");
                Console.WriteLine("\nExpected data mapping:");
                Console.WriteLine("TestID 1: R1-R6 = [17,21,8,37,50,17], L1-L6 = [9,9,12,50,41,11]");
                Console.WriteLine("TestID 2: R1-R6 = [6,6,10,14,0,0], L1-L6 = [0,16,22,24,24,24]");
                Console.WriteLine("TestID 3: R1-R6 = [22,0,22,22,22,0], L1-L6 = [0,0,0,22,22,22]");
                Console.WriteLine("TestID 4: R1-R6 = [0,23,22,21,21,21], L1-L6 = [0,21,0,21,21,21]");
                Console.WriteLine("TestID 5: R1-R6 = [0,0,0,0,0,0], L1-L6 = [0,0,0,0,0,0]");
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
