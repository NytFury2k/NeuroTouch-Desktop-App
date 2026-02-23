using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
using System.Windows.Forms;
using NeuroAppp.Shared;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public class NeuroApppPipeServer
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<NeuroApppPipeServer>();
        private const int MaxInstances = 10;
        private const string BlePipeName = "NeuroApppBlePipe";
        private const string DataPipeName = "NeuroApppDataPipe";

        public static event Action<string>? OnBleMessageReceived;
        public static event Action<string>? OnDataMessageReceived;

        public static void Start()
        {
            _logger.Information("=== NeuroApppPipeServer START ===");
            _logger.Information("Starting pipe servers with MaxInstances: {MaxInstances}", MaxInstances);
            _logger.Information("BLE Pipe Name: {BlePipeName}, Data Pipe Name: {DataPipeName}", BlePipeName, DataPipeName);
            
            // Start servers for both BLE connection and data messages
            try
            {
                for (int i = 0; i < MaxInstances; i++)
                {
                    _logger.Debug("Starting listener instance {Instance}", i + 1);
                    StartBleListener();
                    StartDataListener();
                }
                _logger.Information("All pipe server instances started successfully");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to start pipe servers: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        private static void StartBleListener()
        {
            _logger.Debug("=== StartBleListener Function START ===");
            var server = new NamedPipeServerStream(BlePipeName, PipeDirection.In, MaxInstances, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            try
            {
                _logger.Debug("BLE Pipe server created, waiting for connections");
                server.BeginWaitForConnection(asyncResult =>
                {
                    if (asyncResult.AsyncState is not NamedPipeServerStream pipeServer || pipeServer == null)
                    {
                        Log("[BLE PIPE ERROR] PipeServer is null.");
                        return;
                    }
                    try
                    {
                        pipeServer.EndWaitForConnection(asyncResult);
                        Log("[BLE PIPE] Client connected.");
                        using (var reader = new StreamReader(pipeServer))
                        {
                            string message = reader.ReadLine();
                            if (message != null)
                            {
                                Log($"[BLE PIPE] Received: {message}");
                                Log($"[BLE PIPE] OnBleMessageReceived has {OnBleMessageReceived?.GetInvocationList()?.Length ?? 0} subscribers");
                                OnBleMessageReceived?.Invoke(message);
                                HandleBleMessage(message);
                            }
                            else
                            {
                                Log("[BLE PIPE] Received null or empty message.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"[BLE PIPE ERROR] {ex.Message}");
                    }
                    finally
                    {
                        if (pipeServer != null && pipeServer.IsConnected)
                            pipeServer.Disconnect();
                        pipeServer?.Dispose();
                        Log("[BLE PIPE] Disconnected.");
                        StartBleListener();
                    }
                }, server);
                Log("[BLE PIPE] Waiting for connection...");
            }
            catch (Exception ex)
            {
                Log($"[BLE PIPE ERROR] {ex.Message}");
                server.Dispose();
                StartBleListener();
            }
        }

        private static void StartDataListener()
        {
            var server = new NamedPipeServerStream(DataPipeName, PipeDirection.In, MaxInstances, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            try
            {
                server.BeginWaitForConnection(asyncResult =>
                {
                    if (asyncResult.AsyncState is not NamedPipeServerStream pipeServer || pipeServer == null)
                    {
                        Log("[DATA PIPE ERROR] PipeServer is null.");
                        return;
                    }
                    try
                    {
                        pipeServer.EndWaitForConnection(asyncResult);
                        Log("[DATA PIPE] Client connected.");
                        using (var reader = new StreamReader(pipeServer))
                        {
                            string message = reader.ReadLine();
                            if (message != null)
                            {
                                Log($"[DATA PIPE] Received: {message}");
                                OnDataMessageReceived?.Invoke(message);
                                HandleDataMessage(message);
                            }
                            else
                            {
                                Log("[DATA PIPE] Received null or empty message.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Log($"[DATA PIPE ERROR] {ex.Message}");
                    }
                    finally
                    {
                        if (pipeServer != null && pipeServer.IsConnected)
                            pipeServer.Disconnect();
                        pipeServer?.Dispose();
                        Log("[DATA PIPE] Disconnected.");
                        StartDataListener();
                    }
                }, server);
                Log("[DATA PIPE] Waiting for connection...");
            }
            catch (Exception ex)
            {
                Log($"[DATA PIPE ERROR] {ex.Message}");
                server.Dispose();
                StartDataListener();
            }
        }

        private static void HandleBleMessage(string message)
        {
            switch (message?.ToLower())
            {
                case "connected":
                    // Device connected - HomeForm will handle showing DetailsForm
                    Log("[BLE PIPE] Device connected - delegating to HomeForm");
                    break;
                case "open_homeform":
                    // BLE app closed - show HomeForm
                    InvokeOnUIThread(() => ShowHomeForm());
                    break;
                default:
                    Log($"[BLE PIPE] Unknown message: {message}");
                    break;
            }
        }

        private static void HandleDataMessage(string message)
        {
            switch (message?.ToLower())
            {
                case "data_received":
                    // Data received from device and processed by BluetoothLowEnergy app
                    Log("[DATA PIPE] BLE data received and processed by external app");
                    Log("[DATA PIPE] Data should now be available in device_test table via direct insertion");
                    break;
                default:
                    Log($"[DATA PIPE] Unknown message: {message}");
                    break;
            }
        }

        private static void ShowHomeForm()
        {
            try
            {
                Log("[PIPE] Attempting to show HomeForm");
                
                // Find any open HomeForm
                foreach (Form form in Application.OpenForms)
                {
                    if (form is HomeForm homeForm)
                    {
                        homeForm.Show();
                        homeForm.BringToFront();
                        Log("[PIPE] HomeForm shown successfully");
                        return;
                    }
                }

                // If no HomeForm exists, create one
                var newHomeForm = new HomeForm();
                newHomeForm.Show();
                newHomeForm.BringToFront();
                Log("[PIPE] New HomeForm created and shown");
            }
            catch (Exception ex)
            {
                Log($"[PIPE ERROR] ShowHomeForm: {ex.Message}");
            }
        }

        private static void Log(string msg)
        {
            LogHelper.SafeLogDebug(msg);
        }

        private static void InvokeOnUIThread(Action action)
        {
            try
            {
                // Find any open form to use for invoking on UI thread
                Form? mainForm = null;
                foreach (Form form in Application.OpenForms)
                {
                    mainForm = form;
                    break;
                }

                if (mainForm != null && mainForm.InvokeRequired)
                {
                    mainForm.Invoke(action);
                }
                else
                {
                    action();
                }
            }
            catch (Exception ex)
            {
                Log($"[PIPE ERROR] InvokeOnUIThread: {ex.Message}");
            }
        }
    }
}
