using System;
using System.Text.Json;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

// Simple test to verify the delegate chain is working
class TestDelegateChain
{
    static void Main()
    {
        Console.WriteLine("Testing Delegate Chain...");

        // Initialize logging
        LoggerConfig.Initialize();
        var logger = LoggerConfig.Logger;
        
        // Initialize shared LogHelper
        NeuroAppp.Shared.LogHelper.SetSerilogLogger(logger);
        
        // Set up the delegate chain (same as in Program.cs)
        NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertDeviceData;
        NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
        
        // Initialize database
        DatabaseHelper.InitializeDatabase();
        
        // Test JSON data (sample from the database)
        string testJson = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":50},{""TestPt"":2,""TestVal"":5},{""TestPt"":3,""TestVal"":0},{""TestPt"":4,""TestVal"":41},{""TestPt"":5,""TestVal"":12},{""TestPt"":6,""TestVal"":15},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":15},{""TestPt"":9,""TestVal"":11},{""TestPt"":10,""TestVal"":29},{""TestPt"":11,""TestVal"":14},{""TestPt"":12,""TestVal"":44}]}]";
        
        Console.WriteLine("Testing delegate chain with sample data...");
        
        // Test the delegate chain
        if (NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate != null)
        {
            Console.WriteLine("Delegate is set. Calling InsertDeviceDataDelegate...");
            try
            {
                int result = NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate(
                    "{\"header\":\"test\"}", 
                    "{\"footer\":\"test\"}", 
                    "{\"error\":\"test\"}", 
                    testJson, 
                    0
                );
                Console.WriteLine($"Delegate call result: {result}");
                
                if (result > 0)
                {
                    Console.WriteLine("SUCCESS: Data should be inserted in both DeviceData and deviceTests tables");
                }
                else
                {
                    Console.WriteLine("FAILED: Delegate returned 0 or negative value");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: Exception in delegate call: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }
        else
        {
            Console.WriteLine("ERROR: InsertDeviceDataDelegate is null!");
        }
        
        Console.WriteLine("Test complete. Check database tables for new entries.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
