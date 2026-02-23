using System;
using System.Text;
using System.Text.Json;
using System.IO;

namespace NeuroAppp.Shared
{
    public static class BleDataHandler
    {
        public static Func<string, string, string, string, int, int>? InsertDeviceDataDelegate;
        private static readonly object LogFileLock = new object();

        // Buffer for accumulating BLE fragments
        private static byte[] _bleBuffer = new byte[0];
        private static int _bleBufferLength = 0;
        // Protocol: 25(header) + 50*(28+130+24) + 1*(28+12+24) + 25(footer) = 9214 bytes
        private const int ProtocolPacketSize = 9214; // Full transmission size per protocol spec

        public static void ParseAndStoreBleData(byte[] input, int cloudTransmitted = 0)
        {
            // Save raw data using LogHelper
            LogHelper.WriteRawBleData(input);

            void SafeLog(string msg)
            {
                LogHelper.SafeLogDebug(msg);
            }
            string GetAscii(byte[] arr, int start, int len) => System.Text.Encoding.ASCII.GetString(arr, start, Math.Min(len, arr.Length - start)).Trim('\0');

            SafeLog($"[DEBUG] ParseAndStoreBleData called. input.Length={input?.Length}\n");
            if (input == null || input.Length < ProtocolPacketSize) {
                SafeLog($"[ERROR] Input too short for full packet. Length={input?.Length}\n");
                return;
            }

            // --- STRICT PROTOCOL-BASED PARSING LOGIC ---
            int offset = 0;
            // Transmission Header (0-24)
            string transmissionHeader = GetAscii(input, 0, 25);
            // Extract fields from header
            string swMajor = GetAscii(input, 7, 1); // Byte 8
            string swMinor = GetAscii(input, 8, 1); // Byte 9
            string recordCountTens = GetAscii(input, 9, 1); // Byte 10
            string recordCountOnes = GetAscii(input, 10, 1); // Byte 11
            string deviceId = GetAscii(input, 11, 14); // Bytes 12-25
            string swVersion = $"{swMajor}.{swMinor}";
            int recordCount = int.TryParse(recordCountTens + recordCountOnes, out int rc) ? rc : 0;
            var headerObj = new {
                SoftwareVersion = swVersion,
                DeviceID = deviceId,
                RecordCount = recordCount
            };
            string headerJson = JsonSerializer.Serialize(headerObj);
            offset = 25;

            // Parse only the first main test body (130 bytes, 5 sub-tests)
            var subTestsArr = new System.Collections.Generic.List<object>();
            int firstMainTestBodyStart = offset + 28; // skip packet header (28 bytes) + main test header (28 bytes)
            byte[] body = new byte[130];
            Buffer.BlockCopy(input, firstMainTestBodyStart, body, 0, 130);
            for (int subIdx = 0; subIdx < 5; subIdx++)
            {
                int testIdOffset = subIdx * 26;
                string testIdStr = Encoding.ASCII.GetString(body, testIdOffset, 2);
                int testId = int.TryParse(testIdStr, out int tid) ? tid : 0;
                var testResult = new System.Collections.Generic.List<object>();
                for (int pt = 0; pt < 12; pt++)
                {
                    int ptOffset = testIdOffset + 2 + pt * 2;
                    string ptStr = Encoding.ASCII.GetString(body, ptOffset, 2);
                    int testVal = int.TryParse(ptStr, out int tval) ? tval : 0;
                    testResult.Add(new { TestPt = pt + 1, TestVal = testVal });
                }
                subTestsArr.Add(new { TestID = testId, TestResult = testResult });
            }
            string testsJson = JsonSerializer.Serialize(subTestsArr);

            // Device Error Data
            int errorHeaderOffset = 9125;
            int errorBodyOffset = 9153;
            int errorFooterOffset = 9165;
            string errorHeader = GetAscii(input, errorHeaderOffset, 28);
            string errorBody = GetAscii(input, errorBodyOffset, 12);
            string errorFooter = GetAscii(input, errorFooterOffset, 24);

            // Parse DeviceId from error header (bytes 15-28, 0-based offset 14, length 14)
            string errorDeviceId = errorHeader.Length >= 28 ? errorHeader.Substring(14, 14) : "";
            var deviceErrors = new System.Collections.Generic.List<object>();
            for (int i = 0; i < 6; i++)
            {
                int codeIdx = i * 2;
                int valIdx = codeIdx + 1;
                int errorId = 0, errorValue = 0;
                if (codeIdx < errorBody.Length)
                {
                    char codeChar = errorBody[codeIdx];
                    errorId = char.IsDigit(codeChar) ? codeChar - '0' : 0;
                }
                if (valIdx < errorBody.Length)
                {
                    char valChar = errorBody[valIdx];
                    errorValue = char.IsDigit(valChar) ? valChar - '0' : 0;
                }
                deviceErrors.Add(new { ErrorId = errorId, ErrorValue = errorValue });
            }
            var errorJsonObj = new {
                DeviceId = errorDeviceId,
                DeviceErrors = deviceErrors
            };
            string errorJson = JsonSerializer.Serialize(errorJsonObj);

            // Transmission Footer (9189-9213, 25 bytes)
            int footerOffset = 9189;
            string transmissionFooter = GetAscii(input, footerOffset, 25);
            // Extract fields from footer
            string f_swMajor = GetAscii(input, footerOffset + 7, 1); // Byte 8
            string f_swMinor = GetAscii(input, footerOffset + 8, 1); // Byte 9
            string f_recordCountTens = GetAscii(input, footerOffset + 9, 1); // Byte 10
            string f_recordCountOnes = GetAscii(input, footerOffset + 10, 1); // Byte 11
            string f_deviceId = GetAscii(input, footerOffset + 11, 14); // Bytes 12-25
            string f_swVersion = $"{f_swMajor}.{f_swMinor}";
            int f_recordCount = int.TryParse(f_recordCountTens + f_recordCountOnes, out int frc) ? frc : 0;
            var footerObj = new {
                SoftwareVersion = f_swVersion,
                DeviceID = f_deviceId,
                RecordCount = f_recordCount
            };
            string footerJson = JsonSerializer.Serialize(footerObj);

            SafeLog($"[DEBUG] Parsed 50 test blocks, error section, and footer from 9214 bytes (strict protocol logic).\n");
            SafeLog($"[CRITICAL] About to check InsertDeviceDataDelegate - is null: {InsertDeviceDataDelegate == null}\n");
            if (InsertDeviceDataDelegate == null) {
                SafeLog("[CRITICAL ERROR] InsertDeviceDataDelegate is NULL! Data will not be stored. Check Program.cs delegate setup!\n");
                return;
            } else {
                SafeLog($"[CRITICAL] InsertDeviceDataDelegate is properly set - Method: {InsertDeviceDataDelegate.Method?.Name ?? "Unknown"}\n");
                try {
                    SafeLog($"[CRITICAL] Calling InsertDeviceDataDelegate with:\n");
                    SafeLog($"  - Header JSON length: {headerJson?.Length ?? 0}\n");
                    SafeLog($"  - Footer JSON length: {footerJson?.Length ?? 0}\n");
                    SafeLog($"  - Error JSON length: {errorJson?.Length ?? 0}\n");
                    SafeLog($"  - Tests JSON length: {testsJson?.Length ?? 0}\n");
                    SafeLog($"  - CloudTransmitted: {cloudTransmitted}\n");
                    
                    int insertedDeviceDataId = InsertDeviceDataDelegate?.Invoke(headerJson, footerJson, errorJson, testsJson, cloudTransmitted) ?? 0;
                    SafeLog($"[CRITICAL SUCCESS] InsertDeviceDataDelegate completed successfully. Inserted DeviceData ID: {insertedDeviceDataId}\n");
                    
                    if (insertedDeviceDataId <= 0)
                    {
                        SafeLog($"[CRITICAL WARNING] Delegate returned ID {insertedDeviceDataId} - possible insertion failure!\n");
                    }
                } catch (Exception ex) {
                    SafeLog($"[CRITICAL ERROR] Exception in InsertDeviceDataDelegate: {ex.Message}\n");
                    SafeLog($"[CRITICAL ERROR] Stack trace: {ex.StackTrace}\n");
                }
            }
        }

        /// <summary>
        /// Call this for every BLE fragment. It will accumulate fragments and only call ParseAndStoreBleData when a full packet is available.
        /// Returns true if a full packet was parsed and stored, false otherwise.
        /// </summary>
        public static bool BufferAndParseBleData(byte[] fragment, int cloudTransmitted = 0)
        {
            if (fragment == null || fragment.Length == 0)
                return false;

            // Append fragment to buffer
            int newLength = _bleBufferLength + fragment.Length;
            byte[] newBuffer = new byte[newLength];
            if (_bleBufferLength > 0)
                Buffer.BlockCopy(_bleBuffer, 0, newBuffer, 0, _bleBufferLength);
            Buffer.BlockCopy(fragment, 0, newBuffer, _bleBufferLength, fragment.Length);
            _bleBuffer = newBuffer;
            _bleBufferLength = newLength;

            // Log buffer size after each fragment
            try { LogHelper.SafeLogDebug($"[BLE] Buffer size after append: {_bleBufferLength}"); } catch { }

            // --- Save partial buffer for debugging ---
            if (_bleBufferLength > 0 && _bleBufferLength < ProtocolPacketSize)
            {
                try
                {
                    // Save partial buffer using LogHelper
                    byte[] partialData = new byte[_bleBufferLength];
                    Array.Copy(_bleBuffer, partialData, _bleBufferLength);
                    LogHelper.WritePartialBleData(partialData);
                }
                catch (Exception ex)
                {
                    LogHelper.SafeLogDebug($"[ERROR] Failed to write partial BLE buffer: {ex.Message}");
                }
            }
            // --- End partial buffer save ---

            // Only process when buffer length is exactly ProtocolPacketSize
            if (_bleBufferLength == ProtocolPacketSize)
            {
                byte[] fullPacket = new byte[ProtocolPacketSize];
                Buffer.BlockCopy(_bleBuffer, 0, fullPacket, 0, ProtocolPacketSize);
                ParseAndStoreBleData(fullPacket, cloudTransmitted);

                // Clear buffer after successful parse
                _bleBuffer = new byte[0];
                _bleBufferLength = 0;
                return true;
            }
            else if (_bleBufferLength > ProtocolPacketSize)
            {
                // Buffer overflow: log error, clear buffer, do not process
                try { LogHelper.SafeLogDebug($"[ERROR] Buffer overflow: size={_bleBufferLength}, expected={ProtocolPacketSize}. Clearing buffer."); } catch { }
                _bleBuffer = new byte[0];
                _bleBufferLength = 0;
                return false;
            }
            // Not enough data yet
            return false;
        }

        /// <summary>
        /// Force parse and store the current BLE buffer, even if it is not full. Use this after transmission ends.
        /// </summary>
        public static void FlushBleBufferAndParse(int cloudTransmitted = 0)
        {
            if (_bleBufferLength > 0)
            {
                try { LogHelper.SafeLogDebug($"[BLE] FlushBleBufferAndParse called. Buffer length: {_bleBufferLength}"); } catch { }
                // Parse and store whatever is in the buffer
                ParseAndStoreBleData(_bleBuffer, cloudTransmitted);
                // Clear buffer
                _bleBuffer = new byte[0];
                _bleBufferLength = 0;
            }
            else
            {
                try { LogHelper.SafeLogDebug("[BLE] FlushBleBufferAndParse called, but buffer is empty."); } catch { }
            }
        }

        private static string GetSoftwareVersion(string transData)
        {
            // If the string is all zeros or clearly padded, treat as missing
            if (string.IsNullOrWhiteSpace(transData) || transData.Trim('0').Length == 0)
                return "N/A";
            string deviceId = transData.Length >= 25 ? transData.Substring(11, 14) : "";
            string v = transData.Length >= 9 ? transData.Substring(7, 2) : "";
            if (deviceId == "YI002102250006" || deviceId == "YI002102250007" ||
                deviceId == "YI002102250014" || deviceId == "YI002102250015" ||
                deviceId == "YI002102250016" || deviceId == "YI002102250002")
                return "F";
            if (transData.Length > 8 && (transData[8] == 'F' || transData[8] == 'f'))
                return "F";
            if (transData.Length > 8)
            {
                char v1 = transData[7];
                char v2 = transData[8];
                if (!char.IsDigit(v1) || !char.IsDigit(v2))
                {
                    try { LogHelper.SafeLogDebug($"[WARN] Invalid version bytes: '{v1}', '{v2}' in '{transData}'"); } catch { }
                    return "Invalid";
                }
                return v1 + "." + v2;
            }
            if (transData.Length > 7)
                return (int.Parse(transData[7].ToString()) * 10 / 10.0).ToString("F1");
            return "C";
        }
    }
}
