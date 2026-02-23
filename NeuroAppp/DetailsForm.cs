using System;
using System.IO.Pipes;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Data.SQLite;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public partial class DetailsForm : Form
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<DetailsForm>();
        private bool dataReceived = false;
        private HomeForm? _homeForm;
        private bool pipeServerActive = false;
        private bool patientDetailsEntered = false; // Track if patient details have been entered

        public DetailsForm(HomeForm? homeForm = null)
        {
            InitializeComponent();
            _homeForm = homeForm;
            // Center the form on screen
            this.StartPosition = FormStartPosition.CenterScreen;
            // Modernize panel1
            panel1.BackColor = System.Drawing.Color.White;
            panel1.Padding = new Padding(20);
            panel1.BorderStyle = BorderStyle.None;
            // Modernize main action buttons (button1 = Upload, button2 = Add Patient Details, btnPreview = Preview)
            var accentColor = System.Drawing.ColorTranslator.FromHtml("#FF6F61"); // Coral
            var hoverColor = System.Drawing.ColorTranslator.FromHtml("#FFD6D2"); // Light coral
            var textColor = System.Drawing.ColorTranslator.FromHtml("#0b3866"); // Deep blue
            var borderColor = System.Drawing.ColorTranslator.FromHtml("#0b3866");
            // Upload button (button1)
            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            button1.ForeColor = System.Drawing.Color.White;
            button1.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            button1.Cursor = Cursors.Hand;
            // Add Patient Details button (button2)
            button2.FlatStyle = FlatStyle.Flat;
            button2.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            button2.ForeColor = System.Drawing.Color.White;
            button2.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            button2.Cursor = Cursors.Hand;
            // Preview button (btnPreview)
            btnPreview.FlatStyle = FlatStyle.Flat;
            btnPreview.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            btnPreview.ForeColor = System.Drawing.Color.White;
            btnPreview.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnPreview.FlatAppearance.BorderSize = 0;
            btnPreview.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            btnPreview.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            btnPreview.Cursor = Cursors.Hand;
            // Make the panel larger and restore the original button layout (not stacked, but spaced horizontally)
            panel1.Size = new System.Drawing.Size(480, 220); // Wider to accommodate both buttons side by side
            panel1.Padding = new Padding(20);
            // Remove TableLayoutPanel if present, and add buttons directly to panel1
            panel1.Controls.Clear();
            // Position status label and device status
            label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            label1.Location = new System.Drawing.Point(20, 20);
            label1.Size = new System.Drawing.Size(140, 30);
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;            lblStatus.Location = new System.Drawing.Point(160, 25);
            lblStatus.Size = new System.Drawing.Size(210, 20);
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
              // Position credits labels below device status
            lblCredits.Location = new System.Drawing.Point(20, 50);
            lblCredits.Size = new System.Drawing.Size(100, 21);
            lblCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblCredits.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblCredits.ForeColor = System.Drawing.Color.FromArgb(58, 123, 213); // Blue color to match buttons
            lblCredits.BackColor = System.Drawing.Color.Transparent;
            
            lblRemCredits.Location = new System.Drawing.Point(125, 50);
            lblRemCredits.Size = new System.Drawing.Size(80, 21);
            lblRemCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblRemCredits.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblRemCredits.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69); // Red color to stand out
            lblRemCredits.BackColor = System.Drawing.Color.Transparent;
              // Rearrange buttons as requested
            // Add Patient Details button (button2) to the left below Credits
            button2.Location = new System.Drawing.Point(20, 85);
            button2.Size = new System.Drawing.Size(160, 36);
            
            // Style and position Existing Patient button next to New Patient button
            btnExistingPatient.FlatStyle = FlatStyle.Flat;
            btnExistingPatient.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            btnExistingPatient.ForeColor = System.Drawing.Color.White;
            btnExistingPatient.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnExistingPatient.FlatAppearance.BorderSize = 0;
            btnExistingPatient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            btnExistingPatient.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            btnExistingPatient.Cursor = Cursors.Hand;
            btnExistingPatient.Location = new System.Drawing.Point(190, 85);
            btnExistingPatient.Size = new System.Drawing.Size(160, 36);
            
            // Preview button below Add Patient Details
            btnPreview.Location = new System.Drawing.Point(20, 135);
            btnPreview.Size = new System.Drawing.Size(160, 36);
            // Upload to server button at bottom right, colored red
            button1.Location = new System.Drawing.Point(panel1.Width - 160 - 20, panel1.Height - 36 - 20);
            button1.Size = new System.Drawing.Size(160, 36);
            button1.BackColor = System.Drawing.Color.FromArgb(220, 53, 69); // Bootstrap red
            button1.ForeColor = System.Drawing.Color.White;
            button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(200, 35, 51);
            button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(150, 20, 30);            // Add controls back to panel1 in new layout
            panel1.Controls.Clear();
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(lblCredits);      // Add credits title label
            panel1.Controls.Add(lblRemCredits);   // Add credits value label
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnExistingPatient); // Add Existing Patient button
            panel1.Controls.Add(btnPreview);
            panel1.Controls.Add(button1);
            // Center the panel in the form
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            this.Resize += (s, e) =>
            {
                panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
                panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
                // Keep upload button at bottom right of panel
                button1.Location = new System.Drawing.Point(panel1.Width - 160 - 20, panel1.Height - 36 - 20);
            };            // Subscribe to FormClosed event to close BLE app
            this.FormClosed += DetailsForm_FormClosed;

            // Initialize patient details button text
            UpdatePatientDetailsButton();

            // Load credits when form loads
            LoadCreditsAsync();

            // Add keyboard shortcut for debug window (F12)
            this.KeyPreview = true;
            this.KeyDown += DetailsForm_KeyDown;

            // Subscribe to data messages to update status
            NeuroApppPipeServer.OnDataMessageReceived += OnDataMessageReceived;
        }

        // Modern gradient background for DetailsForm
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var rect = this.ClientRectangle;
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                System.Drawing.ColorTranslator.FromHtml("#95f9c3"), // Top color (light green)
                System.Drawing.ColorTranslator.FromHtml("#0b3866"), // Bottom color (deep blue)
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var patientDetails = new PatientDetails(this); // Pass reference to this DetailsForm
            
            // If updating, load existing data
            if (patientDetailsEntered)
            {
                patientDetails.LoadExistingData();
            }
            
            patientDetails.Show();
            this.Hide();
        }

        // Method called by PatientDetails form when patient data is saved
        public void OnPatientDetailsCompleted()
        {
            patientDetailsEntered = true;
            UpdatePatientDetailsButton();
        }

        // Method to update the button text and appearance
        private void UpdatePatientDetailsButton()
        {
            if (patientDetailsEntered)
            {
                button2.Text = "Update Patient Details";
            }
            else
            {
                button2.Text = "New Patient";
            }
        }

        // Method to reset patient details state (called after successful upload)
        private void ResetPatientDetailsState()
        {
            patientDetailsEntered = false;
            UpdatePatientDetailsButton();
        }

        private void OnDataMessageReceived(string message)
        {
            if (message?.ToLower() == "data_received")
            {
                // Update status on UI thread
                if (this.InvokeRequired)
                {
                    this.Invoke(() => UpdateDataStatus());
                }
                else
                {
                    UpdateDataStatus();
                }
            }
        }

        private void UpdateDataStatus()
        {
            try
            {
                lblStatus.Text = "Data received from device";
                lblStatus.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69); // Green color for success
                dataReceived = true;
                
                // Enable upload button if data is available
                button1.Enabled = true;
                button1.BackColor = System.Drawing.Color.FromArgb(220, 53, 69); // Red color when enabled
            }
            catch (Exception ex)
            {
                _logger.Error("Error updating data status: {Error}", ex.Message);
            }
        }        // Add the missing event handler
        private void DetailsForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            // Unsubscribe from events
            NeuroApppPipeServer.OnDataMessageReceived -= OnDataMessageReceived;
            
            // Clean up any resources
            try
            {
                // Close any background tasks or pipes
                dataReceived = false;
                pipeServerActive = false;
                
                // Also close the BLE handler app if running
                foreach (var process in System.Diagnostics.Process.GetProcessesByName("BluetoothLowEnergy"))
                {
                    process.Kill();
                }
            }
            catch { /* Ignore errors if process not found or access denied */ }

            // Show HomeForm when DetailsForm is closed
            if (_homeForm != null)
            {
                _homeForm.Show();
                _homeForm.BringToFront();
            }
            else
            {
                var homeForm = new HomeForm();
                homeForm.Show();
            }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            dataReceived = false;
            lblStatus.Text = "Waiting for data from device...";
            
            // Only start pipe server if not already active
            if (!pipeServerActive)
            {
                StartDataPipeServer();
            }
        }        private async void StartDataPipeServer()
        {
            if (pipeServerActive) return; // Prevent multiple instances
            
            pipeServerActive = true;
            await Task.Run(() =>
            {
                try
                {
                    using (var pipeServer = new NamedPipeServerStream("NeuroApppDataPipe", 
                        PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.None))
                    {
                        pipeServer.WaitForConnection();
                        using (var reader = new StreamReader(pipeServer))
                        {
                            string? message = reader.ReadLine();
                            if (message == "data_received")
                            {
                                dataReceived = true;
                                // Always update label on UI thread
                                if (lblStatus.InvokeRequired)
                                {
                                    lblStatus.Invoke((MethodInvoker)delegate
                                    {
                                        lblStatus.Text = "Data received from device.";
                                    });
                                }
                                else
                                {
                                    lblStatus.Text = "Data received from device.";
                                }
                                // Send confirmation back to BLE handler (cloud transmit = 1)
                                SendCloudTransmitConfirmation();
                            }
                        }
                    }
                }
                catch (IOException ex) when (ex.Message.Contains("All pipe instances are busy"))
                {
                    // Handle pipe busy error gracefully
                    if (lblStatus.InvokeRequired)
                    {
                        lblStatus.Invoke((MethodInvoker)delegate
                        {
                            lblStatus.Text = "Device connection busy, please try again.";
                        });
                    }
                    else
                    {
                        lblStatus.Text = "Device connection busy, please try again.";
                    }
                }                catch (Exception)
                {
                    // Handle other pipe errors
                    if (lblStatus.InvokeRequired)
                    {
                        lblStatus.Invoke((MethodInvoker)delegate
                        {
                            lblStatus.Text = "Error connecting to device.";
                        });
                    }
                    else
                    {                        lblStatus.Text = "Error connecting to device.";
                    }
                }
                finally
                {
                    pipeServerActive = false; // Reset flag when pipe closes
                }
                
                // After pipe closes, if no data was received, update label
                if (!dataReceived)
                {
                    if (lblStatus.InvokeRequired)
                    {
                        lblStatus.Invoke((MethodInvoker)delegate
                        {
                            lblStatus.Text = "Waiting for data from device...";
                        });
                    }
                    else
                    {
                        lblStatus.Text = "Waiting for data from device...";
                    }
                }
            });
        }

        private void SendCloudTransmitConfirmation()
        {
            try
            {
                using (var pipeClient = new NamedPipeClientStream("NeuroApppCloudPipe"))
                {
                    pipeClient.Connect(1000);
                    using (var writer = new StreamWriter(pipeClient) { AutoFlush = true })
                    {
                        writer.WriteLine("cloud_transmit=1");
                    }
                }
            }
            catch { /* Ignore errors */ }
        }

        private void lblRemCredits_Click(object sender, EventArgs e)
        {

        }        private void lblCredits_Click(object sender, EventArgs e)
        {

        }        private async void LoadCreditsAsync()
        {
            _logger.Information("Load Credits Start");
            
            try
            {
                if (SessionManager.IsLoggedIn)
                {
                    _logger.Information("Session is valid, loading credits from server");
                    
                    lblRemCredits.Text = "Loading...";
                    int credits = await ApiService.GetCreditsAsync();
                    
                    _logger.Information("Credits received from server: {Credits}", credits);
                    
                    if (this.InvokeRequired)
                    {
                        _logger.Debug("Updating UI via Invoke");
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblRemCredits.Text = credits.ToString();
                        });
                    }
                    else
                    {
                        _logger.Debug("Updating UI directly");
                        lblRemCredits.Text = credits.ToString();
                    }
                    
                    // Debug: Show a message if credits are 0
                    if (credits == 0)
                    {
                        _logger.Warning("Credits returned from server: 0");
                    }
                    else
                    {
                        _logger.Information("Credits successfully loaded and displayed: {Credits}", credits);
                    }
                }
                else
                {
                    _logger.Information("Session not logged in, setting development mode");
                    
                    // For development/testing mode - you can set this manually
                    lblRemCredits.Text = "Dev Mode";
                    
                    // Uncomment the line below if you want to test with fake credits in development
                    // lblRemCredits.Text = "25"; // Fake credits for testing
                    
                    _logger.Debug("SessionManager.IsLoggedIn = false");
                    _logger.Debug("SessionId: {SessionId}", SessionManager.SessionId);
                    _logger.Debug("SessionToken: {SessionToken}", SessionManager.SessionToken);
                    _logger.Debug("UserId: {UserId}", SessionManager.UserId);
                }
                
                _logger.Information("Load Credits Complete - SUCCESS");
            }
            catch (Exception ex)
            {
                _logger.Error("Load Credits Exception: {Exception}", ex.Message);
                _logger.Error("Load Credits Stack Trace: {StackTrace}", ex.StackTrace);
                
                lblRemCredits.Text = "Error";
                _logger.Error("Credits loading error: {Error}", ex.Message);
                
                // Show detailed error in development
                MessageBox.Show($"Error loading credits: {ex.Message}\n\nSession Info:\n" +
                    $"IsLoggedIn: {SessionManager.IsLoggedIn}\n" +
                    $"SessionId: {SessionManager.SessionId}\n" +
                    $"UserId: {SessionManager.UserId}", 
                    "Credits Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                _logger.Information("Load Credits Complete - EXCEPTION");
            }
        }private async void Button1_Click(object? sender, EventArgs e)
        {
            _logger.Information("Upload Button Clicked");
            _logger.Debug("Button initial state - Enabled: {ButtonEnabled}, Text: {ButtonText}", button1.Enabled, button1.Text);
            
            // Upload button clicked
            if (!SessionManager.IsLoggedIn)
            {
                _logger.Warning("Upload failed - User not logged in");
                MessageBox.Show("Please login first.", "Authentication Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!dataReceived)
            {
                _logger.Warning("Upload failed - No data received from device");
                MessageBox.Show("No data available to upload. Please ensure device is connected and data is received.", 
                    "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }            try
            {
                _logger.Information("Upload process starting - Disabling button");
                
                // Ensure UI updates happen on the UI thread
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() =>
                    {
                        button1.Enabled = false;
                        button1.Text = "Uploading...";
                    }));
                }
                else
                {
                    button1.Enabled = false;
                    button1.Text = "Uploading...";
                }

                _logger.Information("Building test data from most recently inserted device data");
                // Get test data from the most recently inserted device data (preferred method)
                var testData = TestDataBuilder.BuildTestDataFromLastInserted();
                if (testData == null)
                {
                    _logger.Warning("Upload failed - No test data returned from database");
                    MessageBox.Show("No test data found in database.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                    // Reset button state before returning
                    if (this.InvokeRequired)
                    {
                        this.Invoke(new Action(() =>
                        {
                            button1.Enabled = true;
                            button1.Text = "Upload to server";
                        }));
                    }
                    else
                    {
                        button1.Enabled = true;
                        button1.Text = "Upload to server";
                    }
                    return;
                }

                _logger.Information("Test data built successfully, uploading to server");

                // Upload to server
                var response = await ApiService.UploadTestDataAsync(testData);

                _logger.Information("Upload response received - Status: {Status}", response.Status);

                if (response.Status == 1)
                {
                    _logger.Information("Upload successful!");
                    MessageBox.Show("Data uploaded successfully!", "Upload Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Check if PDF report is available
                    bool hasPdfReport = response.Report != null && response.Report.Length > 0 && 
                        response.Report[0].Length > 0 && !string.IsNullOrEmpty(response.Report[0][0].Pdf);
                    
                    _logger.Debug("PDF report check - Available: {HasPdfReport}", hasPdfReport);
                      if (hasPdfReport)
                    {
                        string pdfData = response.Report![0][0].Pdf!;
                        string filename = $"NeuroTouch_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        
                        _logger.Information("Storing PDF report - Filename: {Filename}, Data length: {DataLength}", filename, pdfData.Length);
                        
                        // Store PDF data
                        PdfManager.StorePdf(pdfData, filename);
                        
                        _logger.Information("PDF stored successfully, showing notification");
                        
                        MessageBox.Show("PDF report received! Use the Preview button to view or save it.", 
                            "PDF Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        _logger.Debug("No PDF report received with upload response");
                    }

                    _logger.Information("Refreshing credits after successful upload");
                    // Refresh credits
                    LoadCreditsAsync();
                    
                    // Reset patient details state after successful upload
                    ResetPatientDetailsState();
                }
                else if (response.Status == 4)
                {
                    _logger.Warning("Upload failed - Session expired");
                    MessageBox.Show("Session expired. Please login again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SessionManager.ClearSession();
                    var loginForm = new LoginForm();
                    loginForm.Show();
                    this.Hide();
                }
                else if (response.Status == 3)
                {
                    _logger.Warning("Upload failed - Data validation error (Status 3)");
                    string errorMsg = !string.IsNullOrEmpty(response.Error) ? response.Error : "Data validation failed. Please check patient details and try again.";
                    MessageBox.Show($"Upload failed: Data validation error\n\n" +
                                   $"Server message: {errorMsg}\n\n" +
                                   "Common causes:\n" +
                                   "� Invalid or incomplete patient information\n" +
                                   "� Test data contains mostly zero values (invalid measurements)\n" +
                                   "� Missing required fields\n" +
                                   "� Date format issues\n\n" +
                                   "Please verify all patient details and ensure device measurements are valid.", 
                                   "Data Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string errorMsg = !string.IsNullOrEmpty(response.Error) ? response.Error : "Upload failed. Please try again.";
                    _logger.Warning("Upload failed - Status: {Status}, Error: {Error}", response.Status, errorMsg);
                    MessageBox.Show(errorMsg, "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Upload exception: {Exception}", ex.Message);
                _logger.Error("Upload stack trace: {StackTrace}", ex.StackTrace);
                MessageBox.Show($"Upload error: {ex.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }            finally
            {
                _logger.Information("Upload process complete - Re-enabling button");
                  // Ensure UI updates happen on the UI thread
                if (this.InvokeRequired)
                {
                    _logger.Debug("Button reset - Using Invoke (background thread)");
                    this.Invoke(new Action(() =>
                    {
                        button1.Enabled = true;
                        button1.Text = "Upload to server";
                        _logger.Debug("Button reset complete - Enabled: {ButtonEnabled}, Text: {ButtonText}", button1.Enabled, button1.Text);
                    }));
                }
                else
                {
                    _logger.Debug("Button reset - Direct call (UI thread)");
                    button1.Enabled = true;
                    button1.Text = "Upload to server";
                    _logger.Debug("Button reset complete - Enabled: {ButtonEnabled}, Text: {ButtonText}", button1.Enabled, button1.Text);
                }
                
                _logger.Information("Upload Button Complete");
            }
        }        private void BtnPreview_Click(object? sender, EventArgs e)
        {
            _logger.Information("PDF Preview Button Clicked");
            
            // Preview button clicked
            if (PdfManager.HasPdf())
            {
                _logger.Information("PDF available, showing PDF manager");
                PdfManager.ShowPdf();
            }
            else
            {
                _logger.Information("No PDF available, showing info message");
                MessageBox.Show("No PDF report available. Please upload data first to receive a report.", 
                    "No PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            _logger.Information("PDF Preview Button Complete");
        }private string GetConnString()
        {
            string localFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dbPath = System.IO.Path.Combine(localFolder, "NeuroApp.db");
            return $"Data Source={dbPath};Version=3;";
        }

        private void DetailsForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // F12 opens debug window
            if (e.KeyCode == Keys.F12)
            {
                DebugWindow.Show();
                _logger.Debug("Debug window opened from DetailsForm");
            }
        }

        // Event handler for the "Existing Patient" button click
        private async void btnExistingPatient_Click(object sender, EventArgs e)
        {
            // Create an input dialog to get UHID from user
            using (var inputDialog = new Form())
            {
                inputDialog.Width = 400;
                inputDialog.Height = 180;
                inputDialog.Text = "Enter UHID";
                inputDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                inputDialog.StartPosition = FormStartPosition.CenterParent;
                inputDialog.MaximizeBox = false;
                inputDialog.MinimizeBox = false;

                var label = new Label
                {
                    Text = "Please enter patient UHID:",
                    Left = 20,
                    Top = 20,
                    Width = 360,
                    Font = new System.Drawing.Font("Segoe UI", 9F)
                };

                var textBox = new TextBox
                {
                    Left = 20,
                    Top = 50,
                    Width = 350,
                    Font = new System.Drawing.Font("Segoe UI", 9F)
                };

                var okButton = new Button
                {
                    Text = "OK",
                    Left = 190,
                    Top = 90,
                    Width = 80,
                    DialogResult = DialogResult.OK,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = System.Drawing.Color.FromArgb(58, 123, 213),
                    ForeColor = System.Drawing.Color.White
                };

                var cancelButton = new Button
                {
                    Text = "Cancel",
                    Left = 290,
                    Top = 90,
                    Width = 80,
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = System.Drawing.Color.FromArgb(108, 117, 125),
                    ForeColor = System.Drawing.Color.White
                };

                inputDialog.Controls.Add(label);
                inputDialog.Controls.Add(textBox);
                inputDialog.Controls.Add(okButton);
                inputDialog.Controls.Add(cancelButton);
                inputDialog.AcceptButton = okButton;
                inputDialog.CancelButton = cancelButton;

                // Show the dialog and get result
                if (inputDialog.ShowDialog() == DialogResult.OK)
                {
                    string uhid = textBox.Text.Trim();
                    if (string.IsNullOrEmpty(uhid))
                    {
                        MessageBox.Show("UHID cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Set cursor to wait
                    this.Cursor = Cursors.WaitCursor;

                    try
                    {
                        // Call API to fetch patient details
                        var response = await ApiService.FetchUhidDetailsAsync(uhid);
                        
                        // Set cursor back to default
                        this.Cursor = Cursors.Default;
                        
                        // Debug the response before checking conditions
                        _logger.Debug("FetchUhid Response Debug");
                        _logger.Debug("Response Status: {Status}", response.Status);
                        _logger.Debug("Response Status (lower): {StatusLower}", response.Status.ToLower());
                        _logger.Debug("Response Message: {Message}", response.Message);
                        _logger.Debug("Response Error: {Error}", response.Error);
                        var patientData = response.Data;
                        _logger.Debug("Patient Data result: {PatientDataResult}", patientData != null ? "NOT NULL" : "NULL");
                        if (patientData != null)
                        {
                            _logger.Debug("Patient Name: {PatientName}", patientData.PatientName);
                            _logger.Debug("Patient UHID: {PatientUhid}", patientData.PatientUhid);
                        }
                        
                        if (response.Status.ToLower() == "success" && response.Data != null)
                        {
                            _logger.Information("FetchUhid condition check: SUCCESS - Opening PatientDetails form");
                            
                            // Open PatientDetails form and load the fetched data
                            var patientDetails = new PatientDetails(this);
                            patientDetails.LoadFromPatientData(response.Data!);
                            patientDetails.Show();
                            this.Hide();
                        }
                        else
                        {
                            _logger.Information("FetchUhid condition check: FAILED - Showing error dialog");
                            
                            // Show error message
                            string errorMessage = !string.IsNullOrEmpty(response.Error) 
                                ? response.Error 
                                : "Failed to fetch patient details. Please try again.";
                            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Set cursor back to default
                        this.Cursor = Cursors.Default;
                        
                        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
