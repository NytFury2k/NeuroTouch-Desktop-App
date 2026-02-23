using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public partial class PatientDetails : Form
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<PatientDetails>();
        private DetailsForm? _parentDetailsForm;
        private int _serverPatientId = 0; // Store the patient ID from server for existing patients
        
        public PatientDetails(DetailsForm? parentDetailsForm)
        {
            InitializeComponent();
            _parentDetailsForm = parentDetailsForm;
            
            // Center the form on screen
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Make consulting doctor ComboBox dropdown-only
            cnsDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            CbTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            
            // Add black border to combo boxes for visibility
            ApplyComboBoxStyling();
            
            // Apply custom styling to text boxes
            ApplyTextBoxStyling();
            
            // Apply darker borders to group boxes
            ApplyGroupBoxStyling();
            
            // Add hover effect to upload button
            SetupUploadButtonHover();
            
            this.FormClosed += PatientDetails_FormClosed;
            
            // Load data from server when form loads
            this.Load += PatientDetails_Load;
        }
        public PatientDetails() : this(null) { }        private async void PatientDetails_Load(object? sender, EventArgs e)
        {
            await LoadPatientDetailsFromServer();
        }

        private async Task LoadPatientDetailsFromServer()
        {
            try
            {
                _logger.Information("Loading patient details from server...");

                if (!SessionManager.IsLoggedIn)
                {
                    _logger.Warning("User not logged in, skipping server data fetch");
                    return;
                }

                // Show loading cursor
                this.Cursor = Cursors.WaitCursor;

                var response = await ApiService.GetPatientDetailsAsync();

                if (response.Status == 1)
                {                    // Load clinicians into the consulting doctor dropdown
                    if (response.Clinician != null && response.Clinician.Count > 0)
                    {
                        _logger.Information("Loading {ClinicianCount} clinicians", response.Clinician.Count);

                        cnsDoctor.Items.Clear();
                        foreach (var clinician in response.Clinician)
                        {
                            var clinicianInfo = new ClinicianInfo
                            {
                                Id = clinician.Key,
                                Name = clinician.Value
                            };
                            cnsDoctor.Items.Add(clinicianInfo);
                            _logger.Debug("Added clinician: ID={ClinicianId}, Name={ClinicianName}", clinician.Key, clinician.Value);
                        }
                    }
                    else
                    {
                        _logger.Warning("No clinicians found in server response");
                    }

                    // Log patient data and potentially populate patient selection
                    if (response.Patient != null && response.Patient.Length > 0)
                    {
                        _logger.Information("Server has {PatientCount} patients available", response.Patient.Length);
                        
                        // Log individual patient details for debugging
                        for (int i = 0; i < response.Patient.Length; i++)
                        {
                            var patient = response.Patient[i];
                            _logger.Debug("Patient {PatientIndex}: ID={PatientId}, Name={PatientName}, Description={PatientDescription}", 
                                i+1, patient.Id, patient.Name, patient.Description);
                        }
                    }
                    else
                    {
                        _logger.Warning("No patients found in server response");
                    }
                }
                else
                {
                    string errorMsg = !string.IsNullOrEmpty(response.Error) ? response.Error : "Failed to load data from server";
                    _logger.Warning("Patient details fetch failed: {ErrorMessage}", errorMsg);
                    MessageBox.Show($"Could not load data from server: {errorMsg}", "Server Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading patient details: {ErrorMessage}", ex.Message);
                MessageBox.Show($"Error connecting to server: {ex.Message}", "Connection Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }            finally
            {
                this.Cursor = Cursors.Default;
                
                // Calculate initial age based on current DOB value
                CalculateAgeFromDOB();
            }
        }

        // Helper method to calculate age from DOB
        private void CalculateAgeFromDOB()
        {
            // Trigger the DOB ValueChanged event to calculate age
            dob_ValueChanged(dob, EventArgs.Empty);
        }

        // Method to load existing patient data from database for updating
        public void LoadExistingData()
        {
            try
            {
                // Get the latest patient details from database
                using (var conn = new System.Data.SQLite.SQLiteConnection(DatabaseHelper.GetConnectionString()))
                {
                    conn.Open();
                    string sql = @"SELECT Title, FirstName, LastName, UHID, Age, DateOfBirth, Gender, Mobile, Email, 
                                  DoctorName, DoctorId, ConsultDocId, ConsultationId, Diabetic, HbA1c, AmbientTemperature, 
                                  BrachialIndexLeft, BrachialIndexRight, AnkleIndexLeft, AnkleIndexRight 
                                  FROM PatientDetails ORDER BY Id DESC LIMIT 1";
                    
                    using (var cmd = new System.Data.SQLite.SQLiteCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Populate form fields with existing data
                            string title = reader["Title"]?.ToString() ?? "";
                            string firstName = reader["FirstName"]?.ToString() ?? "";
                            string lastName = reader["LastName"]?.ToString() ?? "";
                            
                            // Set title
                            for (int i = 0; i < CbTitle.Items.Count; i++)
                            {
                                if (CbTitle.Items[i].ToString() == title)
                                {
                                    CbTitle.SelectedIndex = i;
                                    break;
                                }
                            }
                            
                            // Set name (combine first and last name)
                            txtName.Text = $"{firstName} {lastName}".Trim();
                            
                            // Set other fields
                            uhid.Text = reader["UHID"]?.ToString() ?? "";
                            eAddress.Text = reader["Email"]?.ToString() ?? "";
                            pNumber.Text = reader["Mobile"]?.ToString() ?? "";
                            cnsID.Text = reader["ConsultationId"]?.ToString() ?? "";
                            
                            // Set age
                            int age = Convert.ToInt32(reader["Age"] ?? 0);
                            ptnAge.Value = age;
                            
                            // Set date of birth
                            string dobStr = reader["DateOfBirth"]?.ToString() ?? "";
                            if (DateTime.TryParse(dobStr, out DateTime dobValue))
                            {
                                dob.Value = dobValue;
                            }
                            
                            // Set gender
                            string gender = reader["Gender"]?.ToString() ?? "";
                            radioButton1.Checked = gender.ToLower().StartsWith("m");
                            radioButton2.Checked = gender.ToLower().StartsWith("f");
                            radioButton3.Checked = !radioButton1.Checked && !radioButton2.Checked;
                            
                            // Set diabetic status
                            string diabetic = reader["Diabetic"]?.ToString() ?? "";
                            radioButton5.Checked = diabetic.ToLower() == "yes";
                            radioButton6.Checked = diabetic.ToLower() == "no";
                            
                            // Set medical values
                            double hbA1c = Convert.ToDouble(reader["HbA1c"] ?? 0);
                            textBox1.Text = hbA1c > 0 ? hbA1c.ToString() : "";
                            
                            double ambientTemp = Convert.ToDouble(reader["AmbientTemperature"] ?? 0);
                            aTemp.Value = (decimal)ambientTemp;
                            
                            double brachialLeft = Convert.ToDouble(reader["BrachialIndexLeft"] ?? 0);
                            textBox2.Text = brachialLeft > 0 ? brachialLeft.ToString() : "";
                            
                            double brachialRight = Convert.ToDouble(reader["BrachialIndexRight"] ?? 0);
                            textBox3.Text = brachialRight > 0 ? brachialRight.ToString() : "";
                            
                            double ankleLeft = Convert.ToDouble(reader["AnkleIndexLeft"] ?? 0);
                            textBox4.Text = ankleLeft > 0 ? ankleLeft.ToString() : "";
                            
                            double ankleRight = Convert.ToDouble(reader["AnkleIndexRight"] ?? 0);
                            textBox5.Text = ankleRight > 0 ? ankleRight.ToString() : "";
                            
                            // Set doctor name (will need to find and select from dropdown)
                            string doctorName = reader["DoctorName"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(doctorName))
                            {
                                // Try to find and select the doctor in the dropdown
                                for (int i = 0; i < cnsDoctor.Items.Count; i++)
                                {
                                    if (cnsDoctor.Items[i] is ClinicianInfo clinician && 
                                        clinician.Name.Equals(doctorName, StringComparison.OrdinalIgnoreCase))
                                    {
                                        cnsDoctor.SelectedIndex = i;
                                        break;
                                    }
                                }
                            }
                            
                            _logger.Information("Existing patient data loaded successfully for updating");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error loading existing patient data: {ErrorMessage}", ex.Message);
                MessageBox.Show($"Error loading existing data: {ex.Message}", "Load Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Method to load patient data from API response for an existing patient
        public void LoadFromPatientData(PatientData patientData)
        {
            try
            {
                if (patientData == null)
                {
                    MessageBox.Show("No patient data received from the server.", "Data Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _logger.Information("Loading patient data from API response");

                // Store a default patient ID for existing patients (API doesn't provide PatientId)
                _serverPatientId = 0; // Will be set when saved to database
                _logger.Debug("Server PatientId not available in API response, using default");

                // Set title if available
                if (!string.IsNullOrEmpty(patientData.PatientTitle))
                {
                    _logger.Debug("Setting title: {PatientTitle}", patientData.PatientTitle);
                    // Find and select the appropriate title in the combo box
                    for (int i = 0; i < CbTitle.Items.Count; i++)
                    {
                        if (CbTitle.Items[i].ToString()?.Equals(patientData.PatientTitle.Trim(), StringComparison.OrdinalIgnoreCase) == true)
                        {
                            CbTitle.SelectedIndex = i;
                            break;
                        }
                    }
                }

                // Parse the patient name (assuming it's full name in one field)
                string fullName = patientData.PatientName ?? "";
                string[] nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string firstName = nameParts.Length > 0 ? nameParts[0] : "";
                string lastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "";
                
                // Set name
                txtName.Text = fullName.Trim();
                
                // Set UHID
                uhid.Text = patientData.PatientUhid;
                
                // Set email
                eAddress.Text = patientData.PatientEmail;
                
                // Set mobile
                pNumber.Text = patientData.PatientMobile;
                
                // Set age (handle both string and number)
                string ageStr = patientData.PatientAge ?? "";
                _logger.Debug("Setting age: {Age}", ageStr);
                if (int.TryParse(ageStr, out int ageValue))
                {
                    ptnAge.Value = ageValue > 0 ? ageValue : 0;
                }
                
                // Set date of birth
                if (!string.IsNullOrEmpty(patientData.PatientDob) && 
                    DateTime.TryParse(patientData.PatientDob, out DateTime dobValue))
                {
                    dob.Value = dobValue;
                }
                
                // Set gender
                string gender = patientData.PatientGender?.ToLower() ?? "";
                radioButton1.Checked = gender.StartsWith("m");
                radioButton2.Checked = gender.StartsWith("f");
                radioButton3.Checked = !radioButton1.Checked && !radioButton2.Checked;

                // Set default ambient temperature if not set
                if (aTemp.Value == 0)
                {
                    aTemp.Value = 25; // Default room temperature
                    _logger.Information("Setting default ambient temperature: 25°C");
                }

                // Ensure a consulting doctor is selected (required for validation)
                if (cnsDoctor.SelectedIndex == -1 && cnsDoctor.Items.Count > 0)
                {
                    // Select the first doctor as default if none is selected
                    cnsDoctor.SelectedIndex = 0;
                    _logger.Information("Auto-selected first doctor: {DoctorName}", cnsDoctor.Text);
                    
                    // Log the selected item details for debugging
                    if (cnsDoctor.SelectedItem is ClinicianInfo selectedClinician)
                    {
                        _logger.Information("Auto-selected doctor details: ID={DoctorId}, Name={DoctorName}", selectedClinician.Id, selectedClinician.Name);
                    }
                    else
                    {
                        _logger.Warning("Auto-selected doctor is not a ClinicianInfo object. Type: {ObjectType}", cnsDoctor.SelectedItem?.GetType().Name);
                    }
                }

                // Generate a consultation ID if not present (for existing patients that might not have one)
                if (string.IsNullOrEmpty(cnsID.Text))
                {
                    // Generate numeric-only consultation ID (like successful uploads: "12")
                    string generatedConsultationId = DateTime.Now.ToString("MMddHHmm");
                    cnsID.Text = generatedConsultationId;
                    _logger.Information("Generated consultation ID for existing patient: {generatedConsultationId}");
                    _logger.Debug("Generated consultation ID for existing patient: {generatedConsultationId}");
                }

                _logger.Information("Patient data loaded successfully from API response");
                _logger.Debug("Patient data loaded successfully from API response");
                
                // NOTE: Do NOT auto-save here - let the user make changes and save manually via upload button
                // This ensures the same validation and save logic is used for both new and existing patients
                _logger.Information("Existing patient data loaded - user can modify and save via upload button");
                _logger.Debug("Existing patient data loaded - user can modify and save via upload button");
                
                // Let DetailsForm know that patient details are now entered
                _parentDetailsForm?.OnPatientDetailsCompleted();
            }
            catch (Exception ex)
            {
                _logger.Information("Error loading patient data from API: {ex.Message}");
                _logger.Debug("Error loading patient data from API: {ex.Message}");
                MessageBox.Show($"Error loading patient data: {ex.Message}", "Load Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to save the current patient data from the form to the local database
        private async Task SavePatientDataToDatabase()
        {
            try
            {
                _logger.Information("Saving patient data to local database");
                _logger.Debug("Saving patient data to local database");
                
                // Extract form data
                string title = CbTitle.SelectedItem?.ToString() ?? "";
                string fullName = txtName.Text.Trim();
                
                // Parse the full name into first and last name
                string firstName = fullName;
                string lastName = "";
                
                // Split the name if it contains a space
                int firstSpaceIndex = fullName.IndexOf(' ');
                if (firstSpaceIndex > 0)
                {
                    firstName = fullName.Substring(0, firstSpaceIndex).Trim();
                    lastName = fullName.Substring(firstSpaceIndex + 1).Trim();
                }
                
                string doctorName = "";
                string doctorId = "";
                
                if (cnsDoctor.SelectedItem is ClinicianInfo selectedClinician)
                {
                    doctorName = selectedClinician.Name;
                    doctorId = selectedClinician.Id;
                    _logger.Information("Doctor selected: ID={doctorId}, Name={doctorName}");
                    _logger.Debug("Doctor selected: ID={doctorId}, Name={doctorName}");
                }
                else
                {
                    doctorName = cnsDoctor.Text; // Fallback to text if no item selected
                    _logger.Information("WARNING: No ClinicianInfo selected, using text fallback: {doctorName}");
                    _logger.Debug("WARNING: No ClinicianInfo selected, using text fallback: {doctorName}");
                    Console.WriteLine($"SelectedItem type: {cnsDoctor.SelectedItem?.GetType().Name ?? "NULL"}");
                    DebugWindow.Log($"SelectedItem type: {cnsDoctor.SelectedItem?.GetType().Name ?? "NULL"}");
                    _logger.Information("SelectedIndex: {cnsDoctor.SelectedIndex}");
                    _logger.Debug("SelectedIndex: {cnsDoctor.SelectedIndex}");
                    _logger.Information("Items count: {cnsDoctor.Items.Count}");
                    _logger.Debug("Items count: {cnsDoctor.Items.Count}");
                    
                    // Try to get the ID from the first item if available
                    if (cnsDoctor.Items.Count > 0 && cnsDoctor.Items[0] is ClinicianInfo firstClinician)
                    {
                        doctorId = firstClinician.Id;
                        _logger.Information("Using first available doctor ID: {doctorId}");
                        _logger.Debug("Using first available doctor ID: {doctorId}");
                    }
                }
                
                string consultationId = cnsID.Text;
                string uhidValue = uhid.Text;
                string email = eAddress.Text;
                string phone = pNumber.Text;
                DateTime dobValue = dob.Value;
                int ageValue = (int)ptnAge.Value;
                
                string gender = "";
                if (radioButton1.Checked) gender = "Male";
                else if (radioButton2.Checked) gender = "Female";
                else if (radioButton3.Checked) gender = "Other";
                
                string diabetic = "";
                if (radioButton5.Checked) diabetic = "Yes";
                else if (radioButton6.Checked) diabetic = "No";
                
                double ambientTemp = (double)aTemp.Value;
                double hbA1c = double.TryParse(textBox1.Text, out var hbA1cVal) ? hbA1cVal : 0;
                double brachialLeft = double.TryParse(textBox2.Text, out var bL) ? bL : 0;
                double brachialRight = double.TryParse(textBox3.Text, out var bR) ? bR : 0;
                double ankleLeft = double.TryParse(textBox4.Text, out var aL) ? aL : 0;
                double ankleRight = double.TryParse(textBox5.Text, out var aR) ? aR : 0;
                
                // Log data for debugging
                _logger.Information("Saving patient: {title} {firstName} {lastName}, UHID: {uhidValue}");
                _logger.Debug("Saving patient: {title} {firstName} {lastName}, UHID: {uhidValue}");
                _logger.Information("Doctor: {doctorName} (ID: {doctorId}), Consultation ID: {consultationId}");
                _logger.Debug("Doctor: {doctorName} (ID: {doctorId}), Consultation ID: {consultationId}");
                
                // CRITICAL: Check if doctor ID is empty before saving
                if (string.IsNullOrEmpty(doctorId))
                {
                    _logger.Information("CRITICAL ERROR: Doctor ID is empty! This will cause upload to fail.");
                    _logger.Debug("CRITICAL ERROR: Doctor ID is empty! This will cause upload to fail.");
                }
                else
                {
                    _logger.Information("Doctor ID is valid: {doctorId}");
                    _logger.Debug("Doctor ID is valid: {doctorId}");
                }
                // Insert the patient details into the database
                DatabaseHelper.InsertPatientDetails(
                    title, fullName, doctorName, doctorId, consultationId, uhidValue, email, phone,
                    dobValue, ageValue, gender, diabetic, hbA1c, ambientTemp,
                    brachialLeft, brachialRight, ankleLeft, ankleRight, _serverPatientId
                );
                
                _logger.Information("Patient data saved to local database successfully");
                _logger.Debug("Patient data saved to local database successfully");
            }
            catch (Exception ex)
            {
                _logger.Information("Error saving patient data to database: {ex.Message}");
                _logger.Debug("Error saving patient data to database: {ex.Message}");
                throw; // Re-throw the exception for the caller to handle
            }
        }

        // Upload button saves patient details to the database
        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Validate mandatory fields first
            if (!ValidateMandatoryFields())
            {
                return; // Validation failed, stop here
            }

            try
            {
                _logger.Information("=== UPLOAD BUTTON CLICKED - SAVING CURRENT FORM DATA ===");
                _logger.Debug("=== UPLOAD BUTTON CLICKED - SAVING CURRENT FORM DATA ===");
                
                string title = CbTitle.SelectedItem?.ToString() ?? "";
                string doctorName = cnsDoctor.Text;
                string consultationId = cnsID.Text; // Not mandatory
                string uhidValue = uhid.Text;
                string email = eAddress.Text;
                string phone = pNumber.Text;
                DateTime dobValue = dob.Value;
                int ageValue = (int)ptnAge.Value;
                string gender = "";
                if (radioButton1.Checked) gender = "Male";
                else if (radioButton2.Checked) gender = "Female";
                else if (radioButton3.Checked) gender = "Other";

                string diabetic = "";
                if (radioButton5.Checked) diabetic = "Yes";
                else if (radioButton6.Checked) diabetic = "No";                double ambientTemp = (double)aTemp.Value;
                double hbA1c = double.TryParse(textBox1.Text, out var hbA1cVal) ? hbA1cVal : 0;
                double brachialLeft = double.TryParse(textBox2.Text, out var bL) ? bL : 0;
                double brachialRight = double.TryParse(textBox3.Text, out var bR) ? bR : 0;
                double ankleLeft = double.TryParse(textBox4.Text, out var aL) ? aL : 0;
                double ankleRight = double.TryParse(textBox5.Text, out var aR) ? aR : 0;

                // Use txtName for the name field
                string fullName = txtName.Text.Trim();
                
                // Parse the full name into first and last name
                string firstName = fullName;
                string lastName = "";
                
                // Split the name if it contains a space
                int firstSpaceIndex = fullName.IndexOf(' ');
                if (firstSpaceIndex > 0)
                {
                    firstName = fullName.Substring(0, firstSpaceIndex).Trim();
                    lastName = fullName.Substring(firstSpaceIndex + 1).Trim();
                }

                // Get the selected clinician's ID for use during upload
                string doctorId = "";
                if (cnsDoctor.SelectedItem is ClinicianInfo selectedClinician)
                {
                    doctorId = selectedClinician.Id;
                    _logger.Information("btnUpload_Click: Doctor selected: ID={doctorId}, Name={selectedClinician.Name}");
                    _logger.Debug("btnUpload_Click: Doctor selected: ID={doctorId}, Name={selectedClinician.Name}");
                }
                else
                {
                    _logger.Information("btnUpload_Click: WARNING: No ClinicianInfo selected");
                    _logger.Debug("btnUpload_Click: WARNING: No ClinicianInfo selected");
                    Console.WriteLine($"btnUpload_Click: SelectedItem type: {cnsDoctor.SelectedItem?.GetType().Name ?? "NULL"}");
                    DebugWindow.Log($"btnUpload_Click: SelectedItem type: {cnsDoctor.SelectedItem?.GetType().Name ?? "NULL"}");
                    _logger.Information("btnUpload_Click: SelectedIndex: {cnsDoctor.SelectedIndex}");
                    _logger.Debug("btnUpload_Click: SelectedIndex: {cnsDoctor.SelectedIndex}");
                }
                
                _logger.Information("btnUpload_Click: Saving patient with DoctorId: {doctorId}, Doctor Name: {doctorName}, ConsultationId: {consultationId}");
                _logger.Debug("btnUpload_Click: Saving patient with DoctorId: {doctorId}, Doctor Name: {doctorName}, ConsultationId: {consultationId}");
                
                // CRITICAL: Check if doctor ID is empty before saving
                if (string.IsNullOrEmpty(doctorId))
                {
                    _logger.Information("btnUpload_Click: CRITICAL ERROR: Doctor ID is empty! This will cause upload to fail.");
                    _logger.Debug("btnUpload_Click: CRITICAL ERROR: Doctor ID is empty! This will cause upload to fail.");
                    MessageBox.Show("Please select a consulting doctor before uploading.", "Missing Doctor", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    _logger.Information("btnUpload_Click: Doctor ID is valid: {doctorId}");
                    _logger.Debug("btnUpload_Click: Doctor ID is valid: {doctorId}");
                }
                
                // ALWAYS re-save the current form data to database before upload
                // This ensures both new and existing patients use the same data structure
                _logger.Information("Re-saving current form data to database to ensure consistency");
                _logger.Debug("Re-saving current form data to database to ensure consistency");
                
                DatabaseHelper.InsertPatientDetails(
                    title, fullName, doctorName, doctorId, consultationId, uhidValue, email, phone,
                    dobValue, ageValue, gender, diabetic, hbA1c, ambientTemp,
                    brachialLeft, brachialRight, ankleLeft, ankleRight, _serverPatientId
                );

                _logger.Information("Patient data re-saved to database successfully for upload");
                _logger.Debug("Patient data re-saved to database successfully for upload");
                _logger.Information("=== END UPLOAD BUTTON - FORM DATA SAVED ===");
                _logger.Debug("=== END UPLOAD BUTTON - FORM DATA SAVED ===");

                MessageBox.Show("Patient details saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Notify parent form that patient details have been completed
                if (_parentDetailsForm != null)
                {
                    _parentDetailsForm.OnPatientDetailsCompleted();
                    _parentDetailsForm.Show();
                    _parentDetailsForm.BringToFront();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                _logger.Information("btnUpload_Click: Error saving patient details: {ex.Message}");
                _logger.Debug("btnUpload_Click: Error saving patient details: {ex.Message}");
                MessageBox.Show("Error saving patient details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            // Leave as is, or implement preview logic if desired
        }        private void cnsDoctor_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Log the selected clinician but don't auto-populate consultation ID
            if (cnsDoctor.SelectedItem is ClinicianInfo selectedClinician)
            {
                _logger.Information("Selected clinician: ID={selectedClinician.Id}, Name={selectedClinician.Name}");
                _logger.Debug("Selected clinician: ID={selectedClinician.Id}, Name={selectedClinician.Name}");
                // Note: Consultation ID should be entered manually by the user
            }
        }private void dob_ValueChanged(object sender, EventArgs e)
        {
            // Calculate age based on selected DOB and update the age box
            try
            {
                var today = DateTime.Today;
                var birthDate = dob.Value.Date;
                
                // Calculate age with more precise logic
                int age = today.Year - birthDate.Year;
                
                // Check if birthday has occurred this year
                if (birthDate.Date > today.AddYears(-age))
                    age--;
                
                // Ensure age is not negative (future dates)
                age = Math.Max(age, 0);
                
                // Update the age control
                ptnAge.Value = age;
                
                _logger.Information("DOB changed to {birthDate:yyyy-MM-dd}, calculated age: {age}");
            }
            catch (Exception ex)
            {
                _logger.Information("Error calculating age: {ex.Message}");
                // Set default age if calculation fails
                ptnAge.Value = 0;
            }
        }

        private void cnsID_TextChanged(object sender, EventArgs e)
        {

        }

        // On form closed, show the same DetailsForm instance if it was the parent
        private void PatientDetails_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (_parentDetailsForm != null)
            {
                _parentDetailsForm.Show();
                _parentDetailsForm.BringToFront();
            }
            else
            {
                // If no parent DetailsForm, go back to HomeForm instead of creating new DetailsForm
                foreach (Form form in Application.OpenForms)
                {
                    if (form is HomeForm existingHomeForm)
                    {
                        existingHomeForm.Show();
                        existingHomeForm.BringToFront();
                        return;
                    }
                }
                
                // If no HomeForm found, create one
                var newHomeForm = new HomeForm();
                newHomeForm.Show();
            }
        }

        private void CbTitle_SelectedIndexChanged(object sender, EventArgs e)        {

        }        private void BtnUpload_Paint(object? sender, PaintEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var rect = new Rectangle(0, 0, button.Width, button.Height);
                
                // Enhanced anti-aliasing for smoother graphics
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                
                // Create an even more beautiful gradient for the button
                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(160, 120, 240), // Bright purple
                    Color.FromArgb(120, 80, 200),  // Darker purple
                    LinearGradientMode.Vertical))
                {
                    // Add sophisticated color blend
                    ColorBlend colorBlend = new ColorBlend();
                    colorBlend.Colors = new Color[] {
                        Color.FromArgb(180, 140, 255), // Light purple at top
                        Color.FromArgb(160, 120, 240), // Medium purple
                        Color.FromArgb(140, 100, 220), // Deeper purple
                        Color.FromArgb(120, 80, 200)   // Darkest purple at bottom
                    };
                    colorBlend.Positions = new float[] { 0.0f, 0.3f, 0.7f, 1.0f };
                    brush.InterpolationColors = colorBlend;
                    
                    // Create rounded rectangle path for modern look
                    using (var path = CreateRoundedRectanglePath(rect, 8))
                    {
                        e.Graphics.FillPath(brush, path);
                        
                        // Add subtle inner glow
                        using (var glowBrush = new LinearGradientBrush(
                            new Rectangle(1, 1, button.Width - 2, button.Height / 3),
                            Color.FromArgb(60, 255, 255, 255),
                            Color.FromArgb(0, 255, 255, 255),
                            LinearGradientMode.Vertical))
                        {
                            using (var innerPath = CreateRoundedRectanglePath(new Rectangle(1, 1, button.Width - 2, button.Height - 2), 7))
                            {
                                e.Graphics.FillPath(glowBrush, innerPath);
                            }
                        }
                    }
                }
                
                // Add enhanced border with gradient
                using (var borderBrush = new LinearGradientBrush(rect, 
                    Color.FromArgb(100, 60, 180), Color.FromArgb(80, 40, 160), LinearGradientMode.Vertical))
                using (var borderPen = new Pen(borderBrush, 2))
                {
                    using (var borderPath = CreateRoundedRectanglePath(new Rectangle(1, 1, button.Width - 2, button.Height - 2), 8))
                    {
                        e.Graphics.DrawPath(borderPen, borderPath);
                    }
                }
                
                // Draw the text with enhanced styling
                var textRect = new RectangleF(0, 0, button.Width, button.Height);
                var stringFormat = new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                
                // Add subtle text shadow effect
                using (var shadowBrush = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                {
                    var shadowRect = new RectangleF(1, 1, button.Width, button.Height);
                    e.Graphics.DrawString(button.Text, button.Font, shadowBrush, shadowRect, stringFormat);
                }
                
                // Draw main text with crisp white color
                using (var textBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.DrawString(button.Text, button.Font, textBrush, textRect, stringFormat);
                }
            }
        }
        
        // Helper method to create rounded rectangle paths for modern button design
        private System.Drawing.Drawing2D.GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int cornerRadius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int diameter = cornerRadius * 2;
            
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseAllFigures();
            
            return path;
        }

        // Apply black border styling to combo boxes for visibility
        private void ApplyComboBoxStyling()
        {
            // Apply black border to combo boxes for better visibility
            foreach (Control control in this.Controls)
            {
                ApplyComboBoxStylingRecursive(control);
            }
        }

        private void ApplyComboBoxStylingRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is ComboBox comboBox)
                {
                    // Add black border to combo boxes
                    comboBox.FlatStyle = FlatStyle.Standard;
                    comboBox.BackColor = Color.White;
                    comboBox.ForeColor = Color.Black;
                }
                
                if (control.HasChildren)
                {
                    ApplyComboBoxStylingRecursive(control);
                }
            }
        }

        // Apply black border styling to text boxes and remove shadows
        private void ApplyTextBoxStyling()
        {
            foreach (Control control in this.Controls)
            {
                ApplyTextBoxStylingRecursive(control);
            }
        }

        private void ApplyTextBoxStylingRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                {
                    // Remove shadows and add black border
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.Black;
                }
                
                if (control.HasChildren)
                {
                    ApplyTextBoxStylingRecursive(control);
                }
            }
        }

        // Apply darker borders to group boxes for better visibility
        private void ApplyGroupBoxStyling()
        {
            foreach (Control control in this.Controls)
            {
                ApplyGroupBoxStylingRecursive(control);
            }
        }

        private void ApplyGroupBoxStylingRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is System.Windows.Forms.GroupBox groupBox)
                {
                    // Set the border color and width
                    groupBox.ForeColor = Color.FromArgb(50, 50, 50); // Darker border color
                    groupBox.BackColor = Color.Transparent; // Keep background transparent
                }
                
                if (control.HasChildren)
                {
                    ApplyGroupBoxStylingRecursive(control);
                }
            }
        }

        // Set up hover effects for the upload button
        private void SetupUploadButtonHover()
        {
            // Store the original color
            Color originalColor = Color.FromArgb(0, 123, 255);
            Color hoverColor = Color.FromArgb(0, 98, 204); // Darker blue for hover
            
            btnUpload.MouseEnter += (sender, e) =>
            {
                btnUpload.BackColor = hoverColor;
                btnUpload.Cursor = Cursors.Hand;
            };
            
            btnUpload.MouseLeave += (sender, e) =>
            {
                btnUpload.BackColor = originalColor;
                btnUpload.Cursor = Cursors.Default;
            };
        }

        private bool ValidateMandatoryFields()
        {
            var missingFields = new List<string>();

            // Validate mandatory fields
            if (cnsDoctor.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cnsDoctor.Text))
                missingFields.Add("Select Consulting Doctor");

            if (string.IsNullOrWhiteSpace(uhid.Text))
                missingFields.Add("UHID");

            if (CbTitle.SelectedIndex == -1 || string.IsNullOrWhiteSpace(CbTitle.Text))
                missingFields.Add("Title");

            if (string.IsNullOrWhiteSpace(txtName.Text))
                missingFields.Add("Name");

            if (string.IsNullOrWhiteSpace(eAddress.Text))
                missingFields.Add("Email Address");

            if (string.IsNullOrWhiteSpace(pNumber.Text))
                missingFields.Add("Phone Number");

            if (!radioButton1.Checked && !radioButton2.Checked && !radioButton3.Checked)
                missingFields.Add("Gender");

            if (!radioButton5.Checked && !radioButton6.Checked)
                missingFields.Add("Diabetes");

            if (string.IsNullOrWhiteSpace(textBox1.Text))
                missingFields.Add("HbA1c");

            if (string.IsNullOrWhiteSpace(textBox2.Text))
                missingFields.Add("Left Hallux Index");

            // Show validation message if there are missing fields
            if (missingFields.Count > 0)
            {
                string message = "Please fill in the following mandatory fields:\n\n" + 
                               string.Join("\n", missingFields.Select(f => "� " + f));
                MessageBox.Show(message, "Mandatory Fields Required", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // On form closed, show the same DetailsForm instance if it was the parent
    }

    /// <summary>
    /// Helper class to store clinician information with both ID and name
    /// </summary>
    public class ClinicianInfo
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        
        public override string ToString()
        {
            return Name; // Display name in ComboBox
        }
    }
}
