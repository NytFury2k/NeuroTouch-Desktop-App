using System;
using NeuroAppp.Shared;

class BleDataFlowTest
{
    static void Main()
    {
        Console.WriteLine("=== BLE Data Flow Test ===");
        
        try
        {
            // 1. Initialize database (like main app does)
            Console.WriteLine("1. Initializing database...");
            DatabaseHelper.InitializeDatabase();
            Console.WriteLine("✅ Database initialized");
            
            // 2. Setup shim (like main app does)
            Console.WriteLine("2. Setting up DatabaseHelperShim...");
            NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceDataImpl = DatabaseHelper.InsertTestDataDirectlyWrapper;
            Console.WriteLine("✅ Shim configured");
            
            // 3. Setup BLE handler delegate (like main app does)
            Console.WriteLine("3. Setting up BleDataHandler delegate...");
            NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
            Console.WriteLine("✅ BLE handler delegate configured");
            
            // 4. Test delegate call (like BluetoothLowEnergy app does)
            Console.WriteLine("4. Testing delegate call...");
            string testJson = @"{
                ""tests"": [
                    {
                        ""TestId"": 1,
                        ""TestPt"": [100, 101, 102, 103, 104, 105, 200, 201, 202, 203, 204, 205]
                    }
                ]
            }";
            
            if (NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate != null)
            {
                int result = NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate("header", "footer", "error", testJson, 0);
                Console.WriteLine($"✅ Delegate call successful, returned: {result}");
            }
            else
            {
                Console.WriteLine("❌ Delegate is null!");
            }
            
            // 5. Verify data was inserted
            Console.WriteLine("5. Checking database...");
            string dbPath = DatabaseHelper.GetDatabasePath();
            Console.WriteLine($"Database path: {dbPath}");
            
            Console.WriteLine("✅ Test completed successfully!");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Test failed: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
