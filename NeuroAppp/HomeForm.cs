using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using InTheHand.Bluetooth;
using NeuroAppp;

namespace NeuroAppp
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            // Center the form on screen
            this.StartPosition = FormStartPosition.CenterScreen;
            // Modernize panel1
            panel1.BackColor = System.Drawing.Color.White;
            panel1.Padding = new Padding(20);
            panel1.BorderStyle = BorderStyle.None;
            // Visually appealing button style
            var accentColor = System.Drawing.ColorTranslator.FromHtml("#FF6F61"); // Coral
            var hoverColor = System.Drawing.ColorTranslator.FromHtml("#FFD6D2"); // Light coral
            var textColor = System.Drawing.ColorTranslator.FromHtml("#0b3866"); // Deep blue
            var borderColor = System.Drawing.ColorTranslator.FromHtml("#0b3866");
            // deviceConnect button
            deviceConnect.FlatStyle = FlatStyle.Flat;
            deviceConnect.BackColor = System.Drawing.Color.FromArgb(58, 123, 213); // blue
            deviceConnect.ForeColor = System.Drawing.Color.White;
            deviceConnect.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            deviceConnect.FlatAppearance.BorderSize = 0;
            deviceConnect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178); // lighter blue/green
            deviceConnect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150); // darker blue
            deviceConnect.Cursor = Cursors.Hand;
            // btnLogout button
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            btnLogout.Cursor = Cursors.Hand;
            this.FormClosed += HomeForm_FormClosed;

            // Center the buttons in the panel using TableLayoutPanel for perfect centering and spacing
            var buttonLayout = new TableLayoutPanel();
            buttonLayout.ColumnCount = 1;
            buttonLayout.RowCount = 2;
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            buttonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttonLayout.Padding = new Padding(0, 20, 0, 20); // Add vertical padding
            buttonLayout.BackColor = System.Drawing.Color.White;
            buttonLayout.Controls.Add(deviceConnect, 0, 0);
            buttonLayout.Controls.Add(btnLogout, 0, 1);
            buttonLayout.SetCellPosition(deviceConnect, new TableLayoutPanelCellPosition(0, 0));
            buttonLayout.SetCellPosition(btnLogout, new TableLayoutPanelCellPosition(0, 1));
            buttonLayout.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            buttonLayout.AutoSize = true;
            buttonLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonLayout.Anchor = AnchorStyles.None;
            // Remove buttons from panel1 and add to layout
            panel1.Controls.Clear();
            panel1.Controls.Add(buttonLayout);
            // Set button size for consistency
            deviceConnect.Size = new System.Drawing.Size(120, 36);
            btnLogout.Size = new System.Drawing.Size(120, 36);
            deviceConnect.Margin = new Padding(0, 0, 0, 16); // Space below connect
            btnLogout.Margin = new Padding(0, 16, 0, 0); // Space above logout

            // Helper to center the TableLayoutPanel in panel1
            void CenterButtonLayout()
            {
                buttonLayout.Left = (panel1.Width - buttonLayout.Width) / 2;
                buttonLayout.Top = (panel1.Height - buttonLayout.Height) / 2;
            }
            CenterButtonLayout();
            panel1.Resize += (s, e) => CenterButtonLayout();
            // Center the panel in the form (already present)
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            this.Resize += (s, e) =>
            {
                panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
                panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            };

            // Subscribe to the new BLE message events
            NeuroApppPipeServer.OnBleMessageReceived += NeuroApppPipeServer_OnBleMessageReceived;
        }

        private void NeuroApppPipeServer_OnBleMessageReceived(string message)
        {
            try
            {
                Console.WriteLine($"[HomeForm] Received message: '{message}', Form visible: {this.Visible}, IsDisposed: {this.IsDisposed}");
                
                if (message == "connected")
                {
                    Console.WriteLine("[HomeForm] Processing 'connected' message...");
                    
                    // Use BeginInvoke for better handling of hidden forms
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        try
                        {
                            Console.WriteLine($"[HomeForm] Inside BeginInvoke - Form visible: {this.Visible}, IsDisposed: {this.IsDisposed}");
                            
                            // Show the form first if it's hidden
                            if (!this.Visible)
                            {
                                Console.WriteLine("[HomeForm] Showing hidden form...");
                                this.Show();
                            }
                            
                            this.WindowState = FormWindowState.Minimized;
                            Console.WriteLine("[HomeForm] Creating DetailsForm...");
                            var detailsForm = new DetailsForm(this);
                            detailsForm.FormClosed += (s, args) => {
                                this.WindowState = FormWindowState.Normal;
                                this.Show();
                            };
                            detailsForm.Show();
                            detailsForm.BringToFront();
                            Console.WriteLine("[HomeForm] DetailsForm created and shown successfully!");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error opening DetailsForm: {ex.Message}");
                            Console.WriteLine($"Stack trace: {ex.StackTrace}");
                            MessageBox.Show($"Error opening device details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    });
                }
                else if (message == "open_homeform")
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        try
                        {
                            if (this.WindowState == FormWindowState.Minimized)
                                this.WindowState = FormWindowState.Normal;
                            if (!this.Visible)
                                this.Show();
                            this.BringToFront();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error showing HomeForm: {ex.Message}");
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in NeuroApppPipeServer_OnBleMessageReceived: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        // Modern gradient background for HomeForm
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var rect = this.ClientRectangle;
            if (rect.Width == 0 || rect.Height == 0)
            {
                base.OnPaintBackground(e);
                return;
            }
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                System.Drawing.ColorTranslator.FromHtml("#95f9c3"), // Top color (light green)
                System.Drawing.ColorTranslator.FromHtml("#0b3866"), // Bottom color (deep blue)
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }        private async void HomeForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // Automatically logout when HomeForm is closed
            try
            {
                if (SessionManager.IsLoggedIn)
                {
                    await ApiService.LogoutAsync();
                    PdfManager.ClearPdf();
                }
            }
            catch
            {
                // Ignore logout errors on form close
            }
            
            Application.Exit();
        }

        // BLE Connect button logic with device selection
        private void deviceConnect_Click(object sender, EventArgs e)
        {
            Console.WriteLine("[HomeForm] deviceConnect_Click - Starting BLE app launch attempts...");
            
            // Try to launch the BluetoothLowEnergy packaged app using multiple approaches
            bool launched = false;
            
            // Approach 1: Try using the Package Family Name from deployment
            try
            {
                Console.WriteLine("[HomeForm] Attempting Approach 1: Package launch...");
                string packageFamilyName = "4f913d7d-8140-4c87-b5c0-e0653fa00f22_2bq2p1d13sffg";
                string aumid = $"{packageFamilyName}!App";
                
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"shell:appsFolder\\{aumid}",
                    UseShellExecute = true
                };
                Process.Start(psi);
                launched = true;
                Console.WriteLine("[HomeForm] Approach 1 succeeded!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HomeForm] Approach 1 failed: {ex.Message}");
            }
            
            // Approach 2: Try direct executable if approach 1 fails
            if (!launched)
            {
                try
                {
                    Console.WriteLine("[HomeForm] Attempting Approach 2: Direct executable...");
                    string bleAppPath = Path.Combine(Application.StartupPath, "..", "..", "..", "..", "BluetoothLowEnergy", "BluetoothLowEnergy", "bin", "x64", "Debug", "net8.0-windows10.0.19041.0", "BluetoothLowEnergy.exe");
                    bleAppPath = Path.GetFullPath(bleAppPath);
                    Console.WriteLine($"[HomeForm] BLE app path: {bleAppPath}");
                    Console.WriteLine($"[HomeForm] File exists: {File.Exists(bleAppPath)}");
                    
                    if (File.Exists(bleAppPath))
                    {
                        ProcessStartInfo psi = new ProcessStartInfo
                        {
                            FileName = bleAppPath,
                            UseShellExecute = true,
                            WorkingDirectory = Path.GetDirectoryName(bleAppPath)
                        };
                        Process.Start(psi);
                        launched = true;
                        Console.WriteLine("[HomeForm] Approach 2 succeeded!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[HomeForm] Approach 2 failed: {ex.Message}");
                }
            }
            
            // Approach 3: Try PowerShell if other approaches fail
            if (!launched)
            {
                try
                {
                    Console.WriteLine("[HomeForm] Attempting Approach 3: PowerShell...");
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = "-Command \"Get-AppxPackage -Name '*4f913d7d-8140-4c87-b5c0-e0653fa00f22*' | Invoke-CommandInDesktopPackage -Command 'BluetoothLowEnergy.exe'\"",
                        UseShellExecute = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    Process.Start(psi);
                    launched = true;
                    Console.WriteLine("[HomeForm] Approach 3 succeeded!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[HomeForm] Approach 3 failed: {ex.Message}");
                }
            }
            
            if (!launched)
            {
                Console.WriteLine("[HomeForm] All launch approaches failed!");
                MessageBox.Show("Could not launch BluetoothLowEnergy app. Please ensure it's properly deployed in Visual Studio first.\n\nTo deploy:\n1. Open BluetoothLowEnergy solution in Visual Studio\n2. Right-click 'BluetoothLowEnergy (Package)' project\n3. Select 'Deploy'", "BLE App Launch Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Console.WriteLine("[HomeForm] BLE app launched successfully, hiding HomeForm...");
            }
            
            // Hide the main form after launching BLE handler
            this.Hide();
            Console.WriteLine("[HomeForm] HomeForm hidden.");
        }        private async void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout Confirmation", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                btnLogout.Enabled = false;
                btnLogout.Text = "Logging out...";

                try
                {
                    await ApiService.LogoutAsync();
                    MessageBox.Show("You have been logged out successfully.", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Logout error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    // Clear any stored PDF data
                    PdfManager.ClearPdf();
                    
                    // Return to login form
                    var loginForm = new LoginForm();
                    loginForm.Show();
                    this.Hide();
                }
            }
        }
    }
}