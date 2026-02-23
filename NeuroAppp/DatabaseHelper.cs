using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

public static class DatabaseHelper
{
    private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext(typeof(DatabaseHelper));
    
    // Store the most recently inserted DeviceData ID for referencing
    private static int _lastInsertedDeviceDataId = 0;
    public static int LastInsertedDeviceDataId => _lastInsertedDeviceDataId;
    
    // Returns the full path to the database in the user's local app data folder
    private static string GetDbPath()
    {
        string localFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(localFolder, "NeuroApp.db");
    }

    // Returns the correct connection string for SQLite
    public static string GetConnString()
    {
        return $"Data Source={GetDbPath()};Version=3;";
    }
    
    // Public method to access the connection string
    public static string GetConnectionString()
    {
        return GetConnString();
    }

    public static void InitializeDatabase()
    {
        string dbPath = GetDbPath();
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);
        }

        using (var conn = new SQLiteConnection(GetConnString()))
        {
            conn.Open();

            // Create DeviceData table
            string createDeviceDataTable = @"
                CREATE TABLE IF NOT EXISTS DeviceData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Header TEXT,
                    Footer TEXT,
                    Error TEXT,
                    Tests TEXT,
                    CloudTransmitted INTEGER,
                    Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP
                );";
            using (var cmd = new SQLiteCommand(createDeviceDataTable, conn))
            {
                cmd.ExecuteNonQuery();
            }            // Create PatientDetails table
            string createPatientDetailsTable = @"
                CREATE TABLE IF NOT EXISTS PatientDetails (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT,
                    Name TEXT,
                    DoctorName TEXT,
                    ConsultationId TEXT,
                    UHID TEXT,
                    Email TEXT,
                    Mobile TEXT,
                    DateOfBirth DATE,
                    Age INTEGER,
                    Gender TEXT,
                    Diabetic TEXT,
                    HbA1c REAL,
                    AmbientTemperature REAL,
                    BrachialIndexLeft REAL,
                    BrachialIndexRight REAL,
                    AnkleIndexLeft REAL,
                    AnkleIndexRight REAL
                );";
            using (var cmd = new SQLiteCommand(createPatientDetailsTable, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Migration: Add Name column if it doesn't exist (for existing databases)
            try
            {
                // Check if Name column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool nameColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "Name")
                        {
                            nameColumnExists = true;
                            break;
                        }
                    }
                }

                // Add Name column if it doesn't exist
                if (!nameColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'Name' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN Name TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'Name' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Database Migration Warning: Could not add Name column: {ErrorMessage}", ex.Message);
                // Continue anyway - the table creation might have handled it
            }            // Migration: Add DoctorId column if it doesn't exist (for existing databases)
            try
            {
                // Check if DoctorId column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool doctorIdColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "DoctorId")
                        {
                            doctorIdColumnExists = true;
                            break;
                        }
                    }                }

                // Add DoctorId column if it doesn't exist
                if (!doctorIdColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'DoctorId' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN DoctorId TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'DoctorId' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not add DoctorId column: {Error}", ex.Message);
            }

            // Migration: Add HbA1c column if it doesn't exist (for existing databases)
            try
            {
                // Check if HbA1c column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool hbA1cColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "HbA1c")
                        {
                            hbA1cColumnExists = true;
                            break;
                        }
                    }
                }

                // Add HbA1c column if it doesn't exist
                if (!hbA1cColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'HbA1c' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN HbA1c REAL";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'HbA1c' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not add HbA1c column: {Error}", ex.Message);
            }

            // Migration: Add Mobile column if it doesn't exist (for existing databases)
            try
            {
                // Check if Mobile column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool mobileColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "Mobile")
                        {
                            mobileColumnExists = true;
                            break;
                        }
                    }
                }

                // Add Mobile column if it doesn't exist
                if (!mobileColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'Mobile' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN Mobile TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'Mobile' column");
                    
                    // Copy data from PhoneNumber to Mobile if PhoneNumber column exists
                    try
                    {
                        string copyDataSql = "UPDATE PatientDetails SET Mobile = PhoneNumber WHERE PhoneNumber IS NOT NULL";
                        using (var cmd = new SQLiteCommand(copyDataSql, conn))
                        {
                            int rowsUpdated = cmd.ExecuteNonQuery();
                            _logger.Information("Database Migration: Copied {RowsUpdated} phone numbers to Mobile column", rowsUpdated);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Warning("Database Migration: Could not copy PhoneNumber data: {Error}", ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not add Mobile column: {Error}", ex.Message);
            }

            // Migration: Add ConsultDocId column if it doesn't exist (for existing databases)
            try
            {
                // Check if ConsultDocId column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool consultDocIdColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "ConsultDocId")
                        {
                            consultDocIdColumnExists = true;
                            break;
                        }
                    }
                }

                // Add ConsultDocId column if it doesn't exist
                if (!consultDocIdColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'ConsultDocId' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN ConsultDocId TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'ConsultDocId' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not add ConsultDocId column: {Error}", ex.Message);
            }

            // Migration: Add Mobile column if it doesn't exist (for existing databases)
            try
            {
                // Check if Mobile column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool mobileColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "Mobile")
                        {
                            mobileColumnExists = true;
                            break;
                        }
                    }
                }

                // Add Mobile column if it doesn't exist
                if (!mobileColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'Mobile' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN Mobile TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'Mobile' column");
                    
                    // Copy data from PhoneNumber to Mobile if PhoneNumber column exists
                    try
                    {
                        string copyDataSql = "UPDATE PatientDetails SET Mobile = PhoneNumber WHERE PhoneNumber IS NOT NULL";
                        using (var cmd = new SQLiteCommand(copyDataSql, conn))
                        {
                            int rowsUpdated = cmd.ExecuteNonQuery();
                            _logger.Information("Database Migration: Copied {RowsUpdated} phone numbers to Mobile column", rowsUpdated);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Warning("Database Migration: Could not copy PhoneNumber data: {Error}", ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not add Mobile column: {Error}", ex.Message);
            }

            // Migration: Add PatientId column if it doesn't exist (for existing databases)
            try
            {
                // Check if PatientId column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool patientIdColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "PatientId")
                        {
                            patientIdColumnExists = true;
                            break;
                        }
                    }
                }

                // Add PatientId column if it doesn't exist
                if (!patientIdColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'PatientId' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN PatientId INTEGER DEFAULT 0";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'PatientId' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Information($"Database Migration Warning: Could not add PatientId column: {ex.Message}");
            }

            // Migration: Add FirstName column if it doesn't exist (for existing databases)
            try
            {
                // Check if FirstName column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool firstNameColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "FirstName")
                        {
                            firstNameColumnExists = true;
                            break;
                        }
                    }
                }

                // Add FirstName column if it doesn't exist
                if (!firstNameColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'FirstName' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN FirstName TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'FirstName' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Information($"Database Migration Warning: Could not add FirstName column: {ex.Message}");
            }

            // Migration: Add LastName column if it doesn't exist (for existing databases)
            try
            {
                // Check if LastName column exists
                string checkColumnSql = "PRAGMA table_info(PatientDetails)";
                bool lastNameColumnExists = false;
                
                using (var cmd = new SQLiteCommand(checkColumnSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        if (columnName == "LastName")
                        {
                            lastNameColumnExists = true;
                            break;
                        }
                    }
                }

                // Add LastName column if it doesn't exist
                if (!lastNameColumnExists)
                {
                    _logger.Information("Database Migration: Adding missing 'LastName' column to PatientDetails table");
                    string addColumnSql = "ALTER TABLE PatientDetails ADD COLUMN LastName TEXT";
                    using (var cmd = new SQLiteCommand(addColumnSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    _logger.Information("Database Migration: Successfully added 'LastName' column");
                }
            }
            catch (Exception ex)
            {
                _logger.Information($"Database Migration Warning: Could not add LastName column: {ex.Message}");
            }

            // Migration: Drop old test tables (deviceTests, device_test) - we now use only DeviceData table
            try
            {
                _logger.Information("Database Migration: Removing old test tables that are no longer needed");
                
                // Check if old tables exist and drop them
                string[] oldTables = { "deviceTests", "device_test" };
                foreach (string tableName in oldTables)
                {
                    // Check if table exists
                    string checkTableSql = "SELECT name FROM sqlite_master WHERE type='table' AND name=@tableName";
                    using (var checkCmd = new SQLiteCommand(checkTableSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@tableName", tableName);
                        object result = checkCmd.ExecuteScalar();
                        
                        if (result != null)
                        {
                            // Get row count before dropping
                            string countSql = $"SELECT COUNT(*) FROM {tableName}";
                            using (var countCmd = new SQLiteCommand(countSql, conn))
                            {
                                long rowCount = (long)countCmd.ExecuteScalar();
                                _logger.Information("Database Migration: Found old table '{TableName}' with {RowCount} rows - dropping", tableName, rowCount);
                            }
                            
                            // Drop the table
                            string dropTableSql = $"DROP TABLE {tableName}";
                            using (var dropCmd = new SQLiteCommand(dropTableSql, conn))
                            {
                                dropCmd.ExecuteNonQuery();
                                _logger.Information("Database Migration: Successfully dropped old table '{TableName}'", tableName);
                            }
                        }
                        else
                        {
                            _logger.Debug("Database Migration: Old table '{TableName}' does not exist - skipping", tableName);
                        }
                    }
                }
                
                _logger.Information("Database Migration: Old table cleanup completed successfully");
            }
            catch (Exception ex)
            {
                _logger.Warning("Database Migration Warning: Could not clean up old tables: {Error}", ex.Message);
                // Continue anyway - this is not critical
            }
        }
    }

    // Simplified InsertDeviceData method - only stores raw data in DeviceData table (following NewFBA approach)
    public static int InsertDeviceData(string header, string footer, string error, string tests, int cloudTransmitted)
    {
        var logger = LoggerConfig.Logger.ForContext(typeof(DatabaseHelper));
        logger.Information("### InsertDeviceData START - SIMPLIFIED APPROACH ###");
        logger.Information("InsertDeviceData called with tests length: {TestsLength}", tests?.Length ?? 0);
        
        // Debug log before DB insert
        try
        {
            LogHelper.SafeLogDebug($"[InsertDeviceData] DB Path: {GetDbPath()} | header={header}, footer={footer}, error={error}, tests={tests}, cloudTransmitted={cloudTransmitted}");
            string dbPath = GetDbPath();
            bool dbExists = File.Exists(dbPath);
            LogHelper.SafeLogDebug($"[InsertDeviceData] DB Exists: {dbExists}");
            logger.Information("Database file exists: {DbExists}, Path: {DbPath}", dbExists, dbPath);
        }
        catch (Exception ex) 
        { 
            logger.Error("Error in initial database checks: {Error}", ex.Message);
        }
        
        int maxRetries = 10;
        int retryDelayMs = 1000;
        int attempt = 0;
        bool success = false;
        int insertedDeviceDataId = 0;
        Exception lastEx = null!;

        while (attempt < maxRetries && !success)
        {
            attempt++;
            logger.Information("DeviceData insertion attempt {Attempt} of {MaxRetries}", attempt, maxRetries);
            
            try
            {
                using (var conn = new SQLiteConnection(GetConnString()))
                {
                    conn.Open();
                    logger.Debug("Database connection opened successfully");
                    
                    // Set busy timeout to 5 seconds to reduce 'database is locked' errors
                    using (var pragmaTimeout = new SQLiteCommand("PRAGMA busy_timeout=5000;", conn))
                    {
                        pragmaTimeout.ExecuteNonQuery();
                    }
                    // Set WAL mode for better concurrency
                    using (var pragma = new SQLiteCommand("PRAGMA journal_mode=WAL;", conn))
                    {
                        pragma.ExecuteNonQuery();
                    }
                    
                    string insertSql = @"INSERT INTO DeviceData (Header, Footer, Error, Tests, CloudTransmitted)
                                         VALUES (@header, @footer, @error, @tests, @cloudTransmitted)";
                    logger.Debug("Executing DeviceData insert SQL");
                    
                    using (var cmd = new SQLiteCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@header", header);
                        cmd.Parameters.AddWithValue("@footer", footer);
                        cmd.Parameters.AddWithValue("@error", error);
                        cmd.Parameters.AddWithValue("@tests", tests);
                        cmd.Parameters.AddWithValue("@cloudTransmitted", cloudTransmitted);
                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        logger.Information("DeviceData INSERT executed - rows affected: {RowsAffected}", rowsAffected);
                        
                        LogHelper.SafeLogDebug($"[InsertDeviceData] Insert SUCCESS on attempt {attempt}");
                        
                        // Get the ID of the inserted record
                        using (var lastIdCmd = new SQLiteCommand("SELECT last_insert_rowid()", conn))
                        {
                            long insertedId = (long)lastIdCmd.ExecuteScalar();
                            insertedDeviceDataId = (int)insertedId;
                            LogHelper.SafeLogDebug($"[InsertDeviceData] Inserted DeviceData ID: {insertedId}");
                            logger.Information("DeviceData inserted with ID: {InsertedId}", insertedId);
                        }
                        
                        // Log row count after insert
                        using (var countCmd = new SQLiteCommand("SELECT COUNT(*) FROM DeviceData", conn))
                        {
                            long rowCount = (long)countCmd.ExecuteScalar();
                            LogHelper.SafeLogDebug($"[InsertDeviceData] DeviceData row count after insert: {rowCount}");
                            logger.Information("DeviceData table now has {RowCount} total rows", rowCount);
                        }
                        
                        // Log last inserted row
                        using (var lastCmd = new SQLiteCommand("SELECT Id, Header, Footer, Error, Tests, CloudTransmitted, Timestamp FROM DeviceData ORDER BY Id DESC LIMIT 1", conn))
                        using (var reader = lastCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                LogHelper.SafeLogDebug($"[InsertDeviceData] Last row: Id={reader["Id"]}, Header={reader["Header"]}, Footer={reader["Footer"]}, Error={reader["Error"]}, Tests={reader["Tests"]}, CloudTransmitted={reader["CloudTransmitted"]}, Timestamp={reader["Timestamp"]}");
                                logger.Debug("Most recent DeviceData entry confirmed: ID={Id}, Timestamp={Timestamp}", reader["Id"], reader["Timestamp"]);
                            }
                        }
                        success = true;
                        logger.Information("DeviceData insertion completed successfully on attempt {Attempt}", attempt);
                    }
                }
            }
            catch (Exception ex)
            {
                lastEx = ex;
                if (ex.Message.Contains("database is locked"))
                {
                    LogHelper.SafeLogDebug($"[InsertDeviceData] Insert RETRY {attempt}: database is locked");
                    logger.Warning("Database locked, retrying attempt {Attempt}", attempt);
                    System.Threading.Thread.Sleep(retryDelayMs);
                }
                else
                {
                    LogHelper.SafeLogDebug($"[InsertDeviceData] Insert FAIL: {ex.Message}");
                    logger.Error("Database insertion failed: {Error}", ex.Message);
                    break;
                }
            }
        }

        if (!success && lastEx != null)
        {
            LogHelper.SafeLogDebug($"[InsertDeviceData] Insert FINAL FAIL after {maxRetries} attempts: {lastEx.Message}");
            logger.Error("Failed to insert device data after {MaxRetries} attempts: {Error}", maxRetries, lastEx.Message);
            throw new Exception($"Failed to insert device data after {maxRetries} attempts: {lastEx.Message}", lastEx);
        }

        // Store the inserted ID for future reference
        _lastInsertedDeviceDataId = insertedDeviceDataId;
        LogHelper.SafeLogDebug($"[InsertDeviceData] Returning inserted DeviceData ID: {insertedDeviceDataId}");
        logger.Information("### InsertDeviceData COMPLETE - ID: {Id} ###", insertedDeviceDataId);
        return insertedDeviceDataId;
    }

    public static void InsertPatientDetails(
        string title, string name, string doctorName, string doctorId, string consultationId, string uhid,
        string email, string mobile, DateTime dob, int age, string gender, string diabetic, double hbA1c,
        double ambientTemp, double brachialLeft, double brachialRight, double ankleLeft, double ankleRight, int patientId = 0)
    {
        _logger.Information("=== InsertPatientDetails Start ===");
        _logger.Information($"Patient Name: {name}, UHID: {uhid}, Doctor: {doctorName}");
        
        try
        {
            using (var conn = new SQLiteConnection(GetConnString()))
            {
                conn.Open();
                
                // First, verify the table structure
                _logger.Information("Checking PatientDetails table structure...");
                
                string checkTableSql = "PRAGMA table_info(PatientDetails)";
                using (var cmd = new SQLiteCommand(checkTableSql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    _logger.Information("PatientDetails table columns:");
                    
                    while (reader.Read())
                    {
                        string columnName = reader["name"]?.ToString() ?? "";
                        string columnType = reader["type"]?.ToString() ?? "";
                        _logger.Information($"  - {columnName} ({columnType})");
                    }
                }

                // Split the full name into first and last name
                string[] nameParts = name.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                string firstName = nameParts.Length > 0 ? nameParts[0] : "";
                string lastName = nameParts.Length > 1 ? nameParts[1] : "";
                
                _logger.Information($"Name split: '{name}' -> FirstName: '{firstName}', LastName: '{lastName}'");

                string sql = @"INSERT INTO PatientDetails
                    (Title, Name, FirstName, LastName, DoctorName, DoctorId, ConsultDocId, ConsultationId, UHID, Email, Mobile, DateOfBirth, Age, Gender, Diabetic, HbA1c, AmbientTemperature, BrachialIndexLeft, BrachialIndexRight, AnkleIndexLeft, AnkleIndexRight, PatientId)
                    VALUES
                    (@Title, @Name, @FirstName, @LastName, @DoctorName, @DoctorId, @ConsultDocId, @ConsultationId, @UHID, @Email, @Mobile, @DateOfBirth, @Age, @Gender, @Diabetic, @HbA1c, @AmbientTemperature, @BrachialIndexLeft, @BrachialIndexRight, @AnkleIndexLeft, @AnkleIndexRight, @PatientId)";
                    
                _logger.Information("Executing INSERT query...");
                
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title ?? "");
                    cmd.Parameters.AddWithValue("@Name", name ?? ""); // Full name in Name column
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@DoctorName", doctorName ?? "");
                    cmd.Parameters.AddWithValue("@DoctorId", doctorId ?? "");
                    cmd.Parameters.AddWithValue("@ConsultDocId", doctorId ?? ""); // ConsultDocId should get the doctor ID
                    cmd.Parameters.AddWithValue("@ConsultationId", consultationId ?? "");
                    cmd.Parameters.AddWithValue("@UHID", uhid ?? "");
                    cmd.Parameters.AddWithValue("@Email", email ?? "");
                    cmd.Parameters.AddWithValue("@Mobile", mobile ?? ""); // mobile parameter maps to Mobile column
                    cmd.Parameters.AddWithValue("@DateOfBirth", dob.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@Gender", gender ?? "");
                    cmd.Parameters.AddWithValue("@Diabetic", diabetic ?? "");
                    cmd.Parameters.AddWithValue("@HbA1c", hbA1c);
                    cmd.Parameters.AddWithValue("@AmbientTemperature", ambientTemp);
                    cmd.Parameters.AddWithValue("@BrachialIndexLeft", brachialLeft);
                    cmd.Parameters.AddWithValue("@BrachialIndexRight", brachialRight);
                    cmd.Parameters.AddWithValue("@AnkleIndexLeft", ankleLeft);
                    cmd.Parameters.AddWithValue("@AnkleIndexRight", ankleRight);
                    cmd.Parameters.AddWithValue("@PatientId", patientId);
                    
                    _logger.Information($"About to execute with {cmd.Parameters.Count} parameters (PatientId: {patientId})");
                    foreach (SQLiteParameter param in cmd.Parameters)
                    {
                        _logger.Information($"Parameter: {param.ParameterName} = {param.Value}");
                    }
                    
                    cmd.ExecuteNonQuery();
                    
                    _logger.Information("Patient details inserted successfully!");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Information($"InsertPatientDetails Error: {ex.Message}");
            _logger.Information($"InsertPatientDetails Stack Trace: {ex.StackTrace}");
            _logger.Information("=== InsertPatientDetails FAILED ===");
            throw; // Re-throw so the UI can show the error
        }
        
        _logger.Information("=== InsertPatientDetails Complete ===");
    }

    // Optional: Expose the DB path for debugging/UI display
    public static string GetDatabasePath() => GetDbPath();

    // Get specific device data by ID instead of most recent
    public static (object? header, object? footer, object? error, object[]? tests) GetDeviceDataById(int deviceDataId)
    {
        var logger = LoggerConfig.Logger.ForContext(typeof(DatabaseHelper));
        logger.Information("Getting device data by ID: {DeviceDataId}", deviceDataId);

        try
        {
            using (var conn = new SQLiteConnection(GetConnString()))
            {
                conn.Open();
                
                string deviceSql = "SELECT Header, Footer, Error, Tests FROM DeviceData WHERE Id = @deviceDataId";
                logger.Debug("Executing device data query: {Query}", deviceSql);
                
                using (var cmd = new SQLiteCommand(deviceSql, conn))
                {
                    cmd.Parameters.AddWithValue("@deviceDataId", deviceDataId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            logger.Information("Device data record found for ID {DeviceDataId} - processing JSON fields", deviceDataId);

                            var headerJson = reader["Header"]?.ToString();
                            var footerJson = reader["Footer"]?.ToString();
                            var errorJson = reader["Error"]?.ToString();
                            var testsJson = reader["Tests"]?.ToString();

                            logger.Debug("Header JSON length: {HeaderJsonLength}", headerJson?.Length ?? 0);
                            logger.Debug("Footer JSON length: {FooterJsonLength}", footerJson?.Length ?? 0);
                            logger.Debug("Error JSON length: {ErrorJsonLength}", errorJson?.Length ?? 0);
                            logger.Debug("Tests JSON length: {TestsJsonLength}", testsJson?.Length ?? 0);

                            var header = !string.IsNullOrEmpty(headerJson) ? JsonSerializer.Deserialize<object>(headerJson) : null;
                            var footer = !string.IsNullOrEmpty(footerJson) ? JsonSerializer.Deserialize<object>(footerJson) : null;
                            var error = !string.IsNullOrEmpty(errorJson) ? JsonSerializer.Deserialize<object>(errorJson) : null;
                            var tests = !string.IsNullOrEmpty(testsJson) ? JsonSerializer.Deserialize<object[]>(testsJson) : null;

                            logger.Information("Parsed device data for ID {DeviceDataId} - Header: {HeaderStatus}, Tests count: {TestsCount}", 
                                deviceDataId, header != null ? "OK" : "NULL", tests?.Length ?? 0);
                            
                            return (header, footer, error, tests);
                        }
                        else
                        {
                            logger.Warning("No device data record found for ID: {DeviceDataId}", deviceDataId);
                            return (null, null, null, null);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Error getting device data by ID {DeviceDataId}: {ErrorMessage}", deviceDataId, ex.Message);
            return (null, null, null, null);
        }
    }
}
