using System;
using System.Data.SQLite;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NeuroApp.db");
        Console.WriteLine($"Database path: {dbPath}");
        Console.WriteLine($"Database exists: {File.Exists(dbPath)}");
        
        if (File.Exists(dbPath))
        {
            using (var conn = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                conn.Open();
                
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
                
                Console.WriteLine("\n=== DEVICEDATA TABLE STRUCTURE ===");
                using (var cmd = new SQLiteCommand("PRAGMA table_info(DeviceData)", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"Column: {reader["name"]} ({reader["type"]})");
                    }
                }
                
                Console.WriteLine("\n=== DEVICEDATA ROW COUNT ===");
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM DeviceData", conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    Console.WriteLine($"Total rows: {count}");
                    
                    if (count > 0)
                    {
                        Console.WriteLine("\n=== LAST 3 ROWS ===");
                        using (var cmd2 = new SQLiteCommand("SELECT Id, Header, Tests, CloudTransmitted, Timestamp FROM DeviceData ORDER BY Id DESC LIMIT 3", conn))
                        using (var reader2 = cmd2.ExecuteReader())
                        {
                            while (reader2.Read())
                            {
                                Console.WriteLine($"ID: {reader2["Id"]}");
                                string header = reader2["Header"]?.ToString() ?? "";
                                Console.WriteLine($"  Header: {(header.Length > 50 ? header.Substring(0, 50) + "..." : header)}");
                                string tests = reader2["Tests"]?.ToString() ?? "";
                                Console.WriteLine($"  Tests: {(tests.Length > 100 ? tests.Substring(0, 100) + "..." : tests)}");
                                Console.WriteLine($"  Timestamp: {reader2["Timestamp"]}");
                                Console.WriteLine();
                            }
                        }
                    }
                }
                
                // Check for old test tables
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
                            
                            // Show row count
                            using (var countCmd = new SQLiteCommand($"SELECT COUNT(*) FROM {table}", conn))
                            {
                                long oldCount = (long)countCmd.ExecuteScalar();
                                Console.WriteLine($"  Rows in {table}: {oldCount}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"✓ Old table '{table}' does not exist");
                        }
                    }
                }
            }
        }
    }
}
