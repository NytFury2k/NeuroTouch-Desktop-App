using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    /// <summary>
    /// Normalizes test data to match the expected server format, fixing field names and data types
    /// that may differ between our WinForms app and the mobile app format.
    /// </summary>
    public static class DataNormalizer
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext(typeof(DataNormalizer));
        /// <summary>
        /// Normalizes the test data to ensure it matches the mobile app format expected by the server.
        /// This fixes common field name and data type issues that cause upload failures.
        /// </summary>
        /// <param name="testData">The test data object to normalize</param>
        /// <returns>Normalized test data that matches the expected server format</returns>
        public static object NormalizeForServer(object testData)
        {
            try
            {
                _logger.Information("Data Normalization Start");
                
                // Convert to JSON and back to normalize structure
                var json = JsonSerializer.Serialize(testData);
                var jsonNode = JsonNode.Parse(json);
                
                if (jsonNode is JsonObject rootObj)
                {
                    // Normalize Header section
                    if (rootObj["Header"] is JsonObject header)
                    {
                        NormalizeHeader(header);
                    }
                    
                    // Normalize Footer section  
                    if (rootObj["Footer"] is JsonObject footer)
                    {
                        NormalizeFooter(footer);
                    }
                    
                    // Normalize Error section
                    if (rootObj["Error"] is JsonObject error)
                    {
                        NormalizeError(error);
                    }
                    
                    // Normalize Tests section
                    if (rootObj["Tests"] is JsonArray tests)
                    {
                        NormalizeTests(tests);
                    }
                }
                
                // Convert back to object
                var normalizedJson = jsonNode?.ToJsonString();
                var normalizedData = JsonSerializer.Deserialize<object>(normalizedJson!);
                
                _logger.Information("Data Normalization Complete - SUCCESS");
                _logger.Debug("=== Data Normalization Complete - SUCCESS ===");
                
                return normalizedData!;
            }
            catch (Exception ex)
            {
                _logger.Error("Data normalization failed: {Error}", ex.Message);
                _logger.Debug($"Data normalization failed: {ex.Message}");
                
                // Return original data if normalization fails
                return testData;
            }
        }
        
        private static void NormalizeHeader(JsonObject header)
        {
            // Fix DeviceId -> DeviceID
            if (header.ContainsKey("DeviceId"))
            {
                var value = header["DeviceId"];
                header.Remove("DeviceId");
                header["DeviceID"] = value;
                _logger.Debug("Normalized: DeviceId -> DeviceID");
                _logger.Debug("Normalized: DeviceId -> DeviceID");
            }
            
            // Ensure SoftwareVersion is a string with decimal format (e.g., "2.0")
            if (header["SoftwareVersion"] is JsonValue softwareVersion)
            {
                if (softwareVersion.GetValueKind() == JsonValueKind.String)
                {
                    var stringValue = softwareVersion.GetValue<string>();
                    // Ensure it has decimal format if it's a valid number
                    if (decimal.TryParse(stringValue, out decimal numValue))
                    {
                        // Keep as string but ensure decimal format (e.g., "2" -> "2.0")
                        var formattedValue = numValue.ToString("0.0");
                        header["SoftwareVersion"] = formattedValue;
                        _logger.Debug($"Normalized: SoftwareVersion '{stringValue}' -> '{formattedValue}'");
                        _logger.Debug($"Normalized: SoftwareVersion '{stringValue}' -> '{formattedValue}'");
                    }
                }
                else if (softwareVersion.GetValueKind() == JsonValueKind.Number)
                {
                    // Convert number to string with decimal format
                    var numValue = softwareVersion.GetValue<decimal>();
                    var formattedValue = numValue.ToString("0.0");
                    header["SoftwareVersion"] = formattedValue;
                    _logger.Debug($"Normalized: SoftwareVersion {numValue} -> '{formattedValue}'");
                    _logger.Debug($"Normalized: SoftwareVersion {numValue} -> '{formattedValue}'");
                }
            }
            
            // Add missing required fields that the server expects (from working mobile format)
            if (!header.ContainsKey("EpochTime_m"))
            {
                // Use current timestamp in milliseconds (like mobile app)
                long epochTimeMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                header["EpochTime_m"] = epochTimeMs;
                _logger.Debug($"Added missing EpochTime_m: {epochTimeMs}");
                _logger.Debug($"Added missing EpochTime_m: {epochTimeMs}");
            }
            
            if (!header.ContainsKey("LoginID"))
            {
                // Use a default LoginID (from working mobile format)
                header["LoginID"] = "c0001";
                _logger.Debug("Added missing LoginID: c0001");
                _logger.Debug("Added missing LoginID: c0001");
            }
        }
        
        private static void NormalizeFooter(JsonObject footer)
        {
            // Fix DeviceId -> DeviceID  
            if (footer.ContainsKey("DeviceId"))
            {
                var value = footer["DeviceId"];
                footer.Remove("DeviceId");
                footer["DeviceID"] = value;
                _logger.Debug("Normalized: Footer DeviceId -> DeviceID");
                _logger.Debug("Normalized: Footer DeviceId -> DeviceID");
            }
            
            // Ensure SoftwareVersion is a string with decimal format (e.g., "2.0")
            if (footer["SoftwareVersion"] is JsonValue softwareVersion)
            {
                if (softwareVersion.GetValueKind() == JsonValueKind.String)
                {
                    var stringValue = softwareVersion.GetValue<string>();
                    // Ensure it has decimal format if it's a valid number
                    if (decimal.TryParse(stringValue, out decimal numValue))
                    {
                        // Keep as string but ensure decimal format (e.g., "2" -> "2.0")
                        var formattedValue = numValue.ToString("0.0");
                        footer["SoftwareVersion"] = formattedValue;
                        _logger.Debug($"Normalized: Footer SoftwareVersion '{stringValue}' -> '{formattedValue}'");
                        _logger.Debug($"Normalized: Footer SoftwareVersion '{stringValue}' -> '{formattedValue}'");
                    }
                }
                else if (softwareVersion.GetValueKind() == JsonValueKind.Number)
                {
                    // Convert number to string with decimal format
                    var numValue = softwareVersion.GetValue<decimal>();
                    var formattedValue = numValue.ToString("0.0");
                    footer["SoftwareVersion"] = formattedValue;
                    _logger.Debug($"Normalized: Footer SoftwareVersion {numValue} -> '{formattedValue}'");
                    _logger.Debug($"Normalized: Footer SoftwareVersion {numValue} -> '{formattedValue}'");
                }
            }
        }
        
        private static void NormalizeError(JsonObject error)
        {
            // Fix DeviceId -> DeviceID
            if (error.ContainsKey("DeviceId"))
            {
                var value = error["DeviceId"];
                error.Remove("DeviceId");
                error["DeviceID"] = value;
                _logger.Debug("Normalized: Error DeviceId -> DeviceID");
                _logger.Debug("Normalized: Error DeviceId -> DeviceID");
            }
            
            // Fix DeviceErrors array - ErrorId -> ErrorID
            if (error["DeviceErrors"] is JsonArray deviceErrors)
            {
                foreach (var errorItem in deviceErrors)
                {
                    if (errorItem is JsonObject errorObj)
                    {
                        // Fix ErrorId -> ErrorID
                        if (errorObj.ContainsKey("ErrorId"))
                        {
                            var value = errorObj["ErrorId"];
                            errorObj.Remove("ErrorId");
                            errorObj["ErrorID"] = value;
                            _logger.Debug("Normalized: ErrorId -> ErrorID");
                            _logger.Debug("Normalized: ErrorId -> ErrorID");
                        }
                    }
                }
            }
        }
        
        private static void NormalizeTests(JsonArray tests)
        {
            _logger.Debug($"Normalizing {tests.Count} test records");
            _logger.Debug($"Normalizing {tests.Count} test records");
            
            foreach (var test in tests)
            {
                if (test is JsonObject testObj)
                {
                    // Add any test-specific normalizations here if needed
                    // For example, ensure numeric fields are numbers, not strings
                    
                    // Ensure AmbientTemperature is a number
                    if (testObj["AmbientTemperature"] is JsonValue ambientTemp && 
                        ambientTemp.GetValueKind() == JsonValueKind.String)
                    {
                        var stringValue = ambientTemp.GetValue<string>();
                        if (double.TryParse(stringValue, out double numValue))
                        {
                            testObj["AmbientTemperature"] = numValue;
                            _logger.Debug($"Normalized: AmbientTemperature '{stringValue}' -> {numValue}");
                            _logger.Debug($"Normalized: AmbientTemperature '{stringValue}' -> {numValue}");
                        }
                    }
                }
            }
        }
    }
}
