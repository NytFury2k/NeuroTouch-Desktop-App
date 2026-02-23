using System;

namespace NeuroAppp.Shared
{
    public static class DatabaseHelperShim
    {
        // This will be set by the main app (WinForms or WinUI) to point to the real InsertDeviceData implementation
        public static Func<string, string, string, string, int, int>? InsertDeviceDataImpl;

        public static int InsertDeviceData(string header, string footer, string error, string tests, int cloudTransmitted)
        {
            return InsertDeviceDataImpl?.Invoke(header, footer, error, tests, cloudTransmitted) ?? 0;
        }
    }
}
