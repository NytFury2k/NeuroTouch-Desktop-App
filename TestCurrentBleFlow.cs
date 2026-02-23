using System;
using NeuroAppp.Shared;

class TestCurrentBleFlow
{
    static void Main()
    {
        Console.WriteLine("=== Testing Current BLE Data Flow ===");
        
        try
        {
            // 1. Simulate what main app does on startup
            Console.WriteLine("1. Setting up like main app...");
            DatabaseHelper.InitializeDatabase();
            NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertTestDataDirectlyWrapper;
            NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
            Console.WriteLine("✅ Main app setup complete");
            
            // 2. Simulate what BluetoothLowEnergy app does
            Console.WriteLine("2. Simulating BluetoothLowEnergy app override...");
            NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
            Console.WriteLine("✅ BluetoothLowEnergy override complete");
            
            // 3. Verify delegate is not null
            if (NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate == null)
            {
                Console.WriteLine("❌ PROBLEM: InsertDeviceDataDelegate is null!");
                return;
            }
            Console.WriteLine("✅ InsertDeviceDataDelegate is set");
            
            // 4. Simulate BLE data reception with real test data
            Console.WriteLine("4. Testing with real device data...");
            string testJson = @"[{""TestID"":1,""TestResult"":[{""TestPt"":1,""TestVal"":17},{""TestPt"":2,""TestVal"":21},{""TestPt"":3,""TestVal"":8},{""TestPt"":4,""TestVal"":37},{""TestPt"":5,""TestVal"":50},{""TestPt"":6,""TestVal"":17},{""TestPt"":7,""TestVal"":9},{""TestPt"":8,""TestVal"":9},{""TestPt"":9,""TestVal"":12},{""TestPt"":10,""TestVal"":50},{""TestPt"":11,""TestVal"":41},{""TestPt"":12,""TestVal"":11}]},{""TestID"":2,""TestResult"":[{""TestPt"":1,""TestVal"":6},{""TestPt"":2,""TestVal"":6},{""TestPt"":3,""TestVal"":10},{""TestPt"":4,""TestVal"":14},{""TestPt"":5,""TestVal"":0},{""TestPt"":6,""TestVal"":0},{""TestPt"":7,""TestVal"":0},{""TestPt"":8,""TestVal"":16},{""TestPt"":9,""TestVal"":22},{""TestPt"":10,""TestVal"":24},{""TestPt"":11,""TestVal"":24},{""TestPt"":12,""TestVal"":24}]}]";
            
            int result = NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate("test_header", "test_footer", "test_error", testJson, 0);
            Console.WriteLine($"✅ Delegate call returned: {result}");
            
            if (result == -1)
            {
                Console.WriteLine("✅ SUCCESS: Data inserted via direct insertion (expected return value -1)");
            }
            else if (result == 0)
            {
                Console.WriteLine("❌ FAILURE: Data insertion failed (return value 0)");
            }
            else
            {
                Console.WriteLine($"✅ Data inserted with ID: {result}");
            }
            
            Console.WriteLine("5. Checking database...");
            string dbPath = DatabaseHelper.GetDatabasePath();
            Console.WriteLine($"Database path: {dbPath}");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Exception: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        
        Console.WriteLine("Test complete. Press any key to exit...");
        Console.ReadKey();
    }
}
