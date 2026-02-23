using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Linq;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Advertisement;
using System.Text;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;
using Microsoft.UI.Dispatching; // Add this namespace for DispatcherQueue extensions
using System.IO.Pipes;
using System.IO;
using NeuroAppp;
using NeuroAppp.Shared;
// If DatabaseHelper is in a namespace, use that namespace here, e.g.:
// using NeuroAppp;
// NOTE: DatabaseHelper is now accessed via the shim pattern, not directly included
using Windows.Storage; // For ApplicationData.Current.LocalFolder
using System.Text.Json;

namespace BluetoothLowEnergy
{
    public sealed partial class MainWindow : Window
    {
        /// <summary>
        /// Event raised after a successful BLE device connection and notification subscription.
        /// Subscribe to this event in your main WinForms UI to show DetailsForm.
        /// </summary>
        public event Action? DeviceConnectedSuccessfully;

        private BluetoothLEAdvertisementWatcher? watcher;
        private ulong selectedAddress;
        private BluetoothLEDevice? connectedDevice;

        public MainWindow()
        {
            this.InitializeComponent();
            // Ensure BLE data is stored in DB when running this app - use the shim which will be set by main app
            NeuroAppp.Shared.BleDataHandler.InsertDeviceDataDelegate = NeuroAppp.Shared.DatabaseHelperShim.InsertDeviceData;
            ConnectButton.IsEnabled = false;
            ScanButton.Content = "Scan for NEUROTOUCH devices";

            // Reduce window size by 25% and center on screen
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            if (hwnd != IntPtr.Zero)
            {
                // Get current window size
                var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
                var currentSize = appWindow?.Size ?? new Windows.Graphics.SizeInt32 { Width = 800, Height = 600 };
                int newWidth = (int)(currentSize.Width * 0.75);
                int newHeight = (int)(currentSize.Height * 0.75);
                appWindow?.Resize(new Windows.Graphics.SizeInt32 { Width = newWidth, Height = newHeight });

                // Center the window on the screen
                var displayArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Primary);
                if (displayArea != null)
                {
                    int x = displayArea.WorkArea.X + (displayArea.WorkArea.Width - newWidth) / 2;
                    int y = displayArea.WorkArea.Y + (displayArea.WorkArea.Height - newHeight) / 2;
                    appWindow?.Move(new Windows.Graphics.PointInt32(x, y));
                }
            }

            // Subscribe to window closed event
            this.Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object sender, WindowEventArgs e)
        {
            // Flush BLE buffer and parse any remaining data before closing
            try
            {
                NeuroAppp.Shared.BleDataHandler.FlushBleBufferAndParse();
            }
            catch (Exception ex)
            {
                LogHelper.SafeLogDebug($"[ERROR] Exception in FlushBleBufferAndParse on close: {ex.Message}");
            }
            // Notify WinForms app to open HomeForm via named pipe
            try
            {
                using (var pipeClient = new NamedPipeClientStream(".", "NeuroApppBlePipe", PipeDirection.Out))
                {
                    LogHelper.SafeLogDebug("[PIPE] Attempting to connect to NeuroApppBlePipe in MainWindow_Closed");
                    pipeClient.Connect(1000); // Wait up to 1 second
                    using (var writer = new StreamWriter(pipeClient))
                    {
                        writer.AutoFlush = true;
                        writer.WriteLine("open_homeform");
                        LogHelper.SafeLogDebug("[PIPE] Sent 'open_homeform' to NeuroApppBlePipe");
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.SafeLogDebug($"[PIPE ERROR] MainWindow_Closed: {ex.Message}");
            }
        }

        private void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            DevicesList.Items.Clear();
            StatusText.Text = "Status: Scanning for BLE devices...";

            watcher = new BluetoothLEAdvertisementWatcher();
            watcher.Received += (w, btAdv) =>
            {
                var name = btAdv.Advertisement.LocalName;
                if (!string.IsNullOrEmpty(name) && name.StartsWith("NT"))
                {
                    // Avoid duplicates
                    var deviceInfo = $"{name} ({btAdv.BluetoothAddress})";
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        if (!DevicesList.Items.Contains(deviceInfo))
                            DevicesList.Items.Add(deviceInfo);
                    });
                }
            };
            watcher.Start();
        }

        private void DevicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DevicesList.SelectedItem != null)
            {
                var selected = DevicesList.SelectedItem.ToString();
                var addressPart = selected.Split('(')[1].TrimEnd(')');
                selectedAddress = ulong.Parse(addressPart);
                ConnectButton.IsEnabled = true;
            }
            else
            {
                ConnectButton.IsEnabled = false;
            }
        }

        private async void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            StatusText.Text = "Status: Connecting...";
            connectedDevice = await BluetoothLEDevice.FromBluetoothAddressAsync(selectedAddress);
            if (connectedDevice != null)
            {
                // Try to discover GATT services
                var servicesResult = await connectedDevice.GetGattServicesAsync();
                if (servicesResult.Status != GattCommunicationStatus.Success || servicesResult.Services.Count == 0)
                {
                    StatusText.Text = $"Failed to discover GATT services ({servicesResult.Status})! Device may not be connected.";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }
                var service = servicesResult.Services.FirstOrDefault(s => s.Uuid == new Guid("49535343-fe7d-4ae5-8fa9-9fafd205e455"));
                if (service == null)
                {
                    StatusText.Text = "Service not found! Connection incomplete.";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }

                // Try to discover RX characteristic
                var characteristicsResult = await service.GetCharacteristicsAsync();
                if (characteristicsResult.Status != GattCommunicationStatus.Success || characteristicsResult.Characteristics.Count == 0)
                {
                    StatusText.Text = $"Failed to discover characteristics ({characteristicsResult.Status})! Connection incomplete.";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }

                // Log all characteristics and their properties for debugging
                var log = new StringBuilder();
                log.AppendLine("Discovered Characteristics:");
                foreach (var characteristic in characteristicsResult.Characteristics)
                {
                    log.AppendLine($"UUID: {characteristic.Uuid}");
                    log.AppendLine($"Properties: {characteristic.CharacteristicProperties}");
                }
                StatusText.Text = log.ToString();

                // Try TX characteristic for notifications (UUID: 49535343-1e4d-4bd9-ba61-23c647249616)
                var txCharacteristic = characteristicsResult.Characteristics.FirstOrDefault(c => c.Uuid == new Guid("49535343-1e4d-4bd9-ba61-23c647249616"));
                if (txCharacteristic == null)
                {
                    // Log all discovered characteristic UUIDs for debugging
                    var charUuids = string.Join(", ", characteristicsResult.Characteristics.Select(c => c.Uuid.ToString()));
                    StatusText.Text = $"TX Characteristic (49535343-1e4d-4bd9-ba61-23c647249616) not found! Discovered: {charUuids}. Connection incomplete.";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }

                // Check if notifications are supported on TX
                if ((txCharacteristic.CharacteristicProperties & GattCharacteristicProperties.Notify) == 0)
                {
                    StatusText.Text = "TX Characteristic does not support notifications. Cannot receive data from device.";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }

                try
                {
                    var notifyStatus = await txCharacteristic.WriteClientCharacteristicConfigurationDescriptorAsync(
                        GattClientCharacteristicConfigurationDescriptorValue.Notify);
                    if (notifyStatus != GattCommunicationStatus.Success)
                    {
                        StatusText.Text = $"Failed to subscribe to notifications on TX ({notifyStatus})! Connection incomplete.";
                        connectedDevice?.Dispose();
                        connectedDevice = null;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    StatusText.Text = $"Exception subscribing to TX notifications: {ex.Message}";
                    connectedDevice?.Dispose();
                    connectedDevice = null;
                    return;
                }

                // At this point, connection is truly successful
                StatusText.Text = $"Status: Connected to {connectedDevice.Name} and listening for data on TX...";

                // Hybrid approach: Notify WinForms app via named pipe
                try
                {
                    using (var pipe = new NamedPipeClientStream("NeuroApppBlePipe"))
                    {
                        LogHelper.SafeLogDebug("[PIPE] Attempting to connect to NeuroApppBlePipe after BLE connect");
                        pipe.Connect(1000); // Wait up to 1 second
                        using (var writer = new StreamWriter(pipe) { AutoFlush = true })
                        {
                            writer.WriteLine("connected");
                            LogHelper.SafeLogDebug("[PIPE] Sent 'connected' to NeuroApppBlePipe");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogHelper.SafeLogDebug($"[PIPE ERROR] BLE connect: {ex.Message}");
                }

                // Call this after a successful BLE connection
                NotifyNeuroApppOnConnected(); // Send connected message to main app

                // Minimize the BLE app window after successful connection
                this.Minimize();

                // Raise event for main UI to respond (e.g., show DetailsForm)
                DeviceConnectedSuccessfully?.Invoke();

                // Subscribe to notifications on TX characteristic
                txCharacteristic.ValueChanged += async (s, args) =>
                {
                    var reader = DataReader.FromBuffer(args.CharacteristicValue);
                    byte[] input = new byte[args.CharacteristicValue.Length];
                    reader.ReadBytes(input);
                    int cloudTransmitted = 0;

                    // Debug log: fragment info
                    try
                    {
                        LogHelper.SafeLogDebug($"[BLE] Fragment received: Length={input.Length}, FirstBytes={BitConverter.ToString(input.Take(8).ToArray())}");
                    }
                    catch { /* Ignore logging errors */ }

                    bool fullPacketParsed = false;
                    // Use the shared BLE data handler for parsing and storage
                    try
                    {
                        // Accumulate fragments and only parse when a full packet is available
                        fullPacketParsed = BleDataHandler.BufferAndParseBleData(input, cloudTransmitted);
                        LogHelper.SafeLogDebug($"[BLE] BufferAndParseBleData called. fullPacketParsed={fullPacketParsed}");
                    }
                    catch (Exception ex)
                    {
                        // Log error
                        LogHelper.SafeLogDebug($"[ERROR] Buffering/parsing BLE data: {ex.Message}");
                        StatusText.Text = $"Error buffering/parsing BLE data: {ex.Message}";
                    }

                    if (fullPacketParsed)
                    {
                        DispatcherQueue.TryEnqueue(async () =>
                        {
                            StatusText.Text = $"Received and stored decoded data from TX.";
                            ShowDataReceivedNotification();
                            NotifyNeuroApppDataReceived();
                            try
                            {
                                // Protocol spec: ACK is 2 bytes, e.g. {0x41, 0x41} (AA)
                                var ackBuffer = new byte[] { 0x41, 0x41 }; // Update if device expects a different value
                                var writer = new DataWriter();
                                writer.WriteBytes(ackBuffer);
                                var status = await txCharacteristic.WriteValueAsync(writer.DetachBuffer());
                                if (status == GattCommunicationStatus.Success)
                                {
                                    StatusText.Text += "\nSent 2-byte ACK (AA) to device.";
                                }
                                else
                                {
                                    StatusText.Text += $"\nFailed to send ACK to device: {status}";
                                }
                            }
                            catch (Exception ex)
                            {
                                StatusText.Text += $"\nException sending ACK: {ex.Message}";
                            }
                        });
                    }
                };
            }
            else
            {
                StatusText.Text = "Status: Failed to connect.";
            }
        }

        // Call this after a successful BLE connection
        private async void NotifyNeuroApppOnConnected()
        {
            try
            {
                using (var pipeClient = new NamedPipeClientStream(".", "NeuroApppBlePipe", PipeDirection.Out))
                {
                    LogHelper.SafeLogDebug("[PIPE] Attempting to connect to NeuroApppBlePipe in NotifyNeuroApppOnConnected");
                    await pipeClient.ConnectAsync(2000); // Wait up to 2 seconds for the server
                    using (var writer = new StreamWriter(pipeClient))
                    {
                        writer.AutoFlush = true;
                        await writer.WriteLineAsync("connected");
                        LogHelper.SafeLogDebug("[PIPE] Sent 'connected' to NeuroApppBlePipe");
                    }
                }
            }
            catch (Exception ex)
            {
                LogHelper.SafeLogDebug($"[PIPE ERROR] NotifyNeuroApppOnConnected: {ex.Message}");
            }
        }

        // Show a Windows notification when data is received
        private void ShowDataReceivedNotification()
        {
            try
            {
                var toastXml = new Windows.Data.Xml.Dom.XmlDocument();
                toastXml.LoadXml($@"
                    <toast>
                        <visual>
                            <binding template='ToastGeneric'>
                                <text>NeuroAppp</text>
                                <text>Data received from BLE device.</text>
                            </binding>
                        </visual>
                    </toast>");
                var toast = new Windows.UI.Notifications.ToastNotification(toastXml);
                Windows.UI.Notifications.ToastNotificationManager.CreateToastNotifier("NeuroAppp").Show(toast);
            }
            catch { /* Ignore notification errors */ }
        }

        // Notify WinForms app via named pipe that data was received
        private async void NotifyNeuroApppDataReceived()
        {
            try
            {
                using (var pipeClient = new NamedPipeClientStream(".", "NeuroApppDataPipe", PipeDirection.Out))
                {
                    await pipeClient.ConnectAsync(1000);
                    using (var writer = new StreamWriter(pipeClient))
                    {
                        writer.AutoFlush = true;
                        await writer.WriteLineAsync("data_received");
                    }
                }
            }
            catch { /* Ignore pipe errors */ }
        }

        // Add this helper method for WinUI 3 window minimization
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private void Minimize()
        {
            // Minimize the WinUI 3 window using HWND interop
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            if (hwnd != IntPtr.Zero)
            {
                // 6 = SW_MINIMIZE
                ShowWindow(hwnd, 6);
            }
        }
    }
}
