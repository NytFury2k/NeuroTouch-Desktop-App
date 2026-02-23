namespace NeuroAppp
{
    partial class PatientDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMandatory = new Label();
            grpDoctorDetails = new GroupBox();
            lblSelectDoctor = new Label();
            cnsDoctor = new ComboBox();
            lblConsultationId = new Label();
            cnsID = new TextBox();
            lblUhid = new Label();
            uhid = new TextBox();
            grpPatientDetails = new GroupBox();
            lblTitle2 = new Label();
            CbTitle = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            eAddress = new TextBox();
            lblPhone = new Label();
            pNumber = new TextBox();
            lblDob = new Label();
            dob = new DateTimePicker();
            lblAge = new Label();
            ptnAge = new NumericUpDown();
            lblGender = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            grpMedicalInfo = new GroupBox();
            lblDiabetes = new Label();
            radioButton5 = new RadioButton();
            radioButton6 = new RadioButton();
            lblAmbientTemp = new Label();
            aTemp = new NumericUpDown();
            lblHbA1c = new Label();
            textBox1 = new TextBox();
            lblBrachialIndex = new Label();
            lblLeftHallux = new Label();
            textBox2 = new TextBox();
            lblRightHallux = new Label();
            textBox3 = new TextBox();
            lblAnkleIndex = new Label();
            lblLeftAnkle = new Label();
            textBox4 = new TextBox();
            lblRightAnkle = new Label();
            textBox5 = new TextBox();
            btnUpload = new Button();
            grpDoctorDetails.SuspendLayout();
            grpPatientDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptnAge).BeginInit();
            grpMedicalInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)aTemp).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(75, 0, 130);
            lblTitle.Location = new Point(35, 23);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(205, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Patient Details";
            // 
            // lblMandatory
            // 
            lblMandatory.AutoSize = true;
            lblMandatory.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMandatory.ForeColor = Color.Gray;
            lblMandatory.Location = new Point(38, 69);
            lblMandatory.Margin = new Padding(4, 0, 4, 0);
            lblMandatory.Name = "lblMandatory";
            lblMandatory.Size = new Size(202, 15);
            lblMandatory.TabIndex = 1;
            lblMandatory.Text = "*Mandatory fields are marked in red";
            // 
            // grpDoctorDetails
            // 
            grpDoctorDetails.Controls.Add(lblSelectDoctor);
            grpDoctorDetails.Controls.Add(cnsDoctor);
            grpDoctorDetails.Controls.Add(lblConsultationId);
            grpDoctorDetails.Controls.Add(cnsID);
            grpDoctorDetails.Controls.Add(lblUhid);
            grpDoctorDetails.Controls.Add(uhid);
            grpDoctorDetails.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDoctorDetails.ForeColor = Color.FromArgb(75, 0, 130);
            grpDoctorDetails.Location = new Point(35, 104);
            grpDoctorDetails.Margin = new Padding(4, 3, 4, 3);
            grpDoctorDetails.Name = "grpDoctorDetails";
            grpDoctorDetails.Padding = new Padding(4, 3, 4, 3);
            grpDoctorDetails.Size = new Size(700, 138);
            grpDoctorDetails.TabIndex = 2;
            grpDoctorDetails.TabStop = false;
            grpDoctorDetails.Text = "Doctor Details";
            // 
            // lblSelectDoctor
            // 
            lblSelectDoctor.AutoSize = true;
            lblSelectDoctor.Font = new Font("Segoe UI", 9F);
            lblSelectDoctor.ForeColor = Color.Red;
            lblSelectDoctor.Location = new Point(18, 35);
            lblSelectDoctor.Margin = new Padding(4, 0, 4, 0);
            lblSelectDoctor.Name = "lblSelectDoctor";
            lblSelectDoctor.Size = new Size(138, 15);
            lblSelectDoctor.TabIndex = 0;
            lblSelectDoctor.Text = "Select Consulting Doctor";
            // 
            // cnsDoctor
            // 
            cnsDoctor.Font = new Font("Segoe UI", 9F);
            cnsDoctor.FormattingEnabled = true;
            cnsDoctor.Items.AddRange(new object[] { "doctor 1 ", "doctor 2 ", "Doctor 3" });
            cnsDoctor.Location = new Point(18, 58);
            cnsDoctor.Margin = new Padding(4, 3, 4, 3);
            cnsDoctor.Name = "cnsDoctor";
            cnsDoctor.Size = new Size(408, 23);
            cnsDoctor.TabIndex = 1;
            cnsDoctor.SelectedIndexChanged += cnsDoctor_SelectedIndexChanged;
            // 
            // lblConsultationId
            // 
            lblConsultationId.AutoSize = true;
            lblConsultationId.Font = new Font("Segoe UI", 9F);
            lblConsultationId.ForeColor = Color.Black;
            lblConsultationId.Location = new Point(18, 92);
            lblConsultationId.Margin = new Padding(4, 0, 4, 0);
            lblConsultationId.Name = "lblConsultationId";
            lblConsultationId.Size = new Size(89, 15);
            lblConsultationId.TabIndex = 2;
            lblConsultationId.Text = "Consultation ID";
            // 
            // cnsID
            // 
            cnsID.Font = new Font("Segoe UI", 9F);
            cnsID.Location = new Point(140, 92);
            cnsID.Margin = new Padding(4, 3, 4, 3);
            cnsID.Name = "cnsID";
            cnsID.Size = new Size(174, 23);
            cnsID.TabIndex = 3;
            cnsID.TextChanged += cnsID_TextChanged;
            // 
            // lblUhid
            // 
            lblUhid.AutoSize = true;
            lblUhid.Font = new Font("Segoe UI", 9F);
            lblUhid.ForeColor = Color.Red;
            lblUhid.Location = new Point(350, 92);
            lblUhid.Margin = new Padding(4, 0, 4, 0);
            lblUhid.Name = "lblUhid";
            lblUhid.Size = new Size(35, 15);
            lblUhid.TabIndex = 4;
            lblUhid.Text = "UHID";
            // 
            // uhid
            // 
            uhid.Font = new Font("Segoe UI", 9F);
            uhid.Location = new Point(408, 92);
            uhid.Margin = new Padding(4, 3, 4, 3);
            uhid.Name = "uhid";
            uhid.Size = new Size(174, 23);
            uhid.TabIndex = 5;
            // 
            // grpPatientDetails
            // 
            grpPatientDetails.Controls.Add(lblTitle2);
            grpPatientDetails.Controls.Add(CbTitle);
            grpPatientDetails.Controls.Add(lblName);
            grpPatientDetails.Controls.Add(txtName);
            grpPatientDetails.Controls.Add(lblEmail);
            grpPatientDetails.Controls.Add(eAddress);
            grpPatientDetails.Controls.Add(lblPhone);
            grpPatientDetails.Controls.Add(pNumber);
            grpPatientDetails.Controls.Add(lblDob);
            grpPatientDetails.Controls.Add(dob);
            grpPatientDetails.Controls.Add(lblAge);
            grpPatientDetails.Controls.Add(ptnAge);
            grpPatientDetails.Controls.Add(lblGender);
            grpPatientDetails.Controls.Add(radioButton1);
            grpPatientDetails.Controls.Add(radioButton2);
            grpPatientDetails.Controls.Add(radioButton3);
            grpPatientDetails.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPatientDetails.ForeColor = Color.FromArgb(75, 0, 130);
            grpPatientDetails.Location = new Point(35, 254);
            grpPatientDetails.Margin = new Padding(4, 3, 4, 3);
            grpPatientDetails.Name = "grpPatientDetails";
            grpPatientDetails.Padding = new Padding(4, 3, 4, 3);
            grpPatientDetails.Size = new Size(700, 291);
            grpPatientDetails.TabIndex = 3;
            grpPatientDetails.TabStop = false;
            grpPatientDetails.Text = "Patient Details";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Segoe UI", 9F);
            lblTitle2.ForeColor = Color.Red;
            lblTitle2.Location = new Point(18, 35);
            lblTitle2.Margin = new Padding(4, 0, 4, 0);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(30, 15);
            lblTitle2.TabIndex = 0;
            lblTitle2.Text = "Title";
            // 
            // CbTitle
            // 
            CbTitle.Font = new Font("Segoe UI", 9F);
            CbTitle.FormattingEnabled = true;
            CbTitle.Items.AddRange(new object[] { "Mr.", "Mrs.", "Ms.", "Dr." });
            CbTitle.Location = new Point(18, 58);
            CbTitle.Margin = new Padding(4, 3, 4, 3);
            CbTitle.Name = "CbTitle";
            CbTitle.Size = new Size(93, 23);
            CbTitle.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F);
            lblName.ForeColor = Color.Red;
            lblName.Location = new Point(140, 35);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 9F);
            txtName.Location = new Point(140, 58);
            txtName.Margin = new Padding(4, 3, 4, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(349, 23);
            txtName.TabIndex = 3;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.Red;
            lblEmail.Location = new Point(18, 98);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(81, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email Address";
            // 
            // eAddress
            // 
            eAddress.Font = new Font("Segoe UI", 9F);
            eAddress.Location = new Point(18, 121);
            eAddress.Margin = new Padding(4, 3, 4, 3);
            eAddress.Name = "eAddress";
            eAddress.Size = new Size(314, 23);
            eAddress.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F);
            lblPhone.ForeColor = Color.Red;
            lblPhone.Location = new Point(350, 98);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(88, 15);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone Number";
            // 
            // pNumber
            // 
            pNumber.Font = new Font("Segoe UI", 9F);
            pNumber.Location = new Point(350, 121);
            pNumber.Margin = new Padding(4, 3, 4, 3);
            pNumber.Name = "pNumber";
            pNumber.Size = new Size(314, 23);
            pNumber.TabIndex = 7;
            // 
            // lblDob
            // 
            lblDob.AutoSize = true;
            lblDob.Font = new Font("Segoe UI", 9F);
            lblDob.ForeColor = Color.Black;
            lblDob.Location = new Point(18, 162);
            lblDob.Margin = new Padding(4, 0, 4, 0);
            lblDob.Name = "lblDob";
            lblDob.Size = new Size(73, 15);
            lblDob.TabIndex = 8;
            lblDob.Text = "Date of Birth";
            // 
            // dob
            // 
            dob.Font = new Font("Segoe UI", 9F);
            dob.Format = DateTimePickerFormat.Short;
            dob.Location = new Point(18, 185);
            dob.Margin = new Padding(4, 3, 4, 3);
            dob.Name = "dob";
            dob.Size = new Size(174, 23);
            dob.TabIndex = 9;
            dob.ValueChanged += dob_ValueChanged;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9F);
            lblAge.ForeColor = Color.Black;
            lblAge.Location = new Point(233, 162);
            lblAge.Margin = new Padding(4, 0, 4, 0);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(28, 15);
            lblAge.TabIndex = 10;
            lblAge.Text = "Age";
            // 
            // ptnAge
            // 
            ptnAge.Font = new Font("Segoe UI", 9F);
            ptnAge.Location = new Point(233, 185);
            ptnAge.Margin = new Padding(4, 3, 4, 3);
            ptnAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            ptnAge.Name = "ptnAge";
            ptnAge.Size = new Size(70, 23);
            ptnAge.TabIndex = 11;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 9F);
            lblGender.ForeColor = Color.Red;
            lblGender.Location = new Point(18, 231);
            lblGender.Margin = new Padding(4, 0, 4, 0);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(45, 15);
            lblGender.TabIndex = 12;
            lblGender.Text = "Gender";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 10F);
            radioButton1.ForeColor = Color.Black;
            radioButton1.Location = new Point(18, 256);
            radioButton1.Margin = new Padding(4, 3, 4, 3);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(57, 23);
            radioButton1.TabIndex = 13;
            radioButton1.TabStop = true;
            radioButton1.Text = "Male";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 10F);
            radioButton2.ForeColor = Color.Black;
            radioButton2.Location = new Point(105, 256);
            radioButton2.Margin = new Padding(4, 3, 4, 3);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(70, 23);
            radioButton2.TabIndex = 14;
            radioButton2.TabStop = true;
            radioButton2.Text = "Female";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe UI", 10F);
            radioButton3.ForeColor = Color.Black;
            radioButton3.Location = new Point(207, 256);
            radioButton3.Margin = new Padding(4, 3, 4, 3);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(63, 23);
            radioButton3.TabIndex = 15;
            radioButton3.TabStop = true;
            radioButton3.Text = "Other";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // grpMedicalInfo
            // 
            grpMedicalInfo.Controls.Add(lblDiabetes);
            grpMedicalInfo.Controls.Add(radioButton5);
            grpMedicalInfo.Controls.Add(radioButton6);
            grpMedicalInfo.Controls.Add(lblAmbientTemp);
            grpMedicalInfo.Controls.Add(aTemp);
            grpMedicalInfo.Controls.Add(lblHbA1c);
            grpMedicalInfo.Controls.Add(textBox1);
            grpMedicalInfo.Controls.Add(lblBrachialIndex);
            grpMedicalInfo.Controls.Add(lblLeftHallux);
            grpMedicalInfo.Controls.Add(textBox2);
            grpMedicalInfo.Controls.Add(lblRightHallux);
            grpMedicalInfo.Controls.Add(textBox3);
            grpMedicalInfo.Controls.Add(lblAnkleIndex);
            grpMedicalInfo.Controls.Add(lblLeftAnkle);
            grpMedicalInfo.Controls.Add(textBox4);
            grpMedicalInfo.Controls.Add(lblRightAnkle);
            grpMedicalInfo.Controls.Add(textBox5);
            grpMedicalInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMedicalInfo.ForeColor = Color.FromArgb(75, 0, 130);
            grpMedicalInfo.Location = new Point(35, 565);
            grpMedicalInfo.Margin = new Padding(4, 3, 4, 3);
            grpMedicalInfo.Name = "grpMedicalInfo";
            grpMedicalInfo.Padding = new Padding(4, 3, 4, 3);
            grpMedicalInfo.Size = new Size(700, 295);
            grpMedicalInfo.TabIndex = 4;
            grpMedicalInfo.TabStop = false;
            grpMedicalInfo.Text = "Medical Information";
            // 
            // lblDiabetes
            // 
            lblDiabetes.AutoSize = true;
            lblDiabetes.Font = new Font("Segoe UI", 9F);
            lblDiabetes.ForeColor = Color.Red;
            lblDiabetes.Location = new Point(18, 45);
            lblDiabetes.Margin = new Padding(4, 0, 4, 0);
            lblDiabetes.Name = "lblDiabetes";
            lblDiabetes.Size = new Size(52, 15);
            lblDiabetes.TabIndex = 0;
            lblDiabetes.Text = "Diabetes";
            // 
            // radioButton5
            // 
            radioButton5.AutoSize = true;
            radioButton5.Font = new Font("Segoe UI", 10F);
            radioButton5.ForeColor = Color.Black;
            radioButton5.Location = new Point(18, 70);
            radioButton5.Margin = new Padding(4, 3, 4, 3);
            radioButton5.Name = "radioButton5";
            radioButton5.Size = new Size(47, 23);
            radioButton5.TabIndex = 1;
            radioButton5.TabStop = true;
            radioButton5.Text = "Yes";
            radioButton5.UseVisualStyleBackColor = true;
            // 
            // radioButton6
            // 
            radioButton6.AutoSize = true;
            radioButton6.Font = new Font("Segoe UI", 10F);
            radioButton6.ForeColor = Color.Black;
            radioButton6.Location = new Point(95, 70);
            radioButton6.Margin = new Padding(4, 3, 4, 3);
            radioButton6.Name = "radioButton6";
            radioButton6.Size = new Size(45, 23);
            radioButton6.TabIndex = 2;
            radioButton6.TabStop = true;
            radioButton6.Text = "No";
            radioButton6.UseVisualStyleBackColor = true;
            // 
            // lblAmbientTemp
            // 
            lblAmbientTemp.AutoSize = true;
            lblAmbientTemp.Font = new Font("Segoe UI", 9F);
            lblAmbientTemp.ForeColor = Color.Black;
            lblAmbientTemp.Location = new Point(18, 120);
            lblAmbientTemp.Margin = new Padding(4, 0, 4, 0);
            lblAmbientTemp.Name = "lblAmbientTemp";
            lblAmbientTemp.Size = new Size(110, 15);
            lblAmbientTemp.TabIndex = 3;
            lblAmbientTemp.Text = "Ambient Temp (°C)";
            // 
            // aTemp
            // 
            aTemp.DecimalPlaces = 1;
            aTemp.Font = new Font("Segoe UI", 9F);
            aTemp.Location = new Point(18, 143);
            aTemp.Margin = new Padding(4, 3, 4, 3);
            aTemp.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            aTemp.Minimum = new decimal(new int[] { 10, 0, 0, int.MinValue });
            aTemp.Name = "aTemp";
            aTemp.Size = new Size(93, 23);
            aTemp.TabIndex = 4;
            aTemp.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lblHbA1c
            // 
            lblHbA1c.AutoSize = true;
            lblHbA1c.Font = new Font("Segoe UI", 9F);
            lblHbA1c.ForeColor = Color.Red;
            lblHbA1c.Location = new Point(175, 120);
            lblHbA1c.Margin = new Padding(4, 0, 4, 0);
            lblHbA1c.Name = "lblHbA1c";
            lblHbA1c.Size = new Size(64, 15);
            lblHbA1c.TabIndex = 5;
            lblHbA1c.Text = "HbA1c (%)";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 9F);
            textBox1.Location = new Point(175, 143);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(93, 23);
            textBox1.TabIndex = 6;
            // 
            // lblBrachialIndex
            // 
            lblBrachialIndex.AutoSize = true;
            lblBrachialIndex.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBrachialIndex.ForeColor = Color.FromArgb(75, 0, 130);
            lblBrachialIndex.Location = new Point(18, 183);
            lblBrachialIndex.Margin = new Padding(4, 0, 4, 0);
            lblBrachialIndex.Name = "lblBrachialIndex";
            lblBrachialIndex.Size = new Size(86, 15);
            lblBrachialIndex.TabIndex = 7;
            lblBrachialIndex.Text = "Brachial Index";
            // 
            // lblLeftHallux
            // 
            lblLeftHallux.AutoSize = true;
            lblLeftHallux.Font = new Font("Segoe UI", 9F);
            lblLeftHallux.ForeColor = Color.Red;
            lblLeftHallux.Location = new Point(18, 223);
            lblLeftHallux.Margin = new Padding(4, 0, 4, 0);
            lblLeftHallux.Name = "lblLeftHallux";
            lblLeftHallux.Size = new Size(53, 15);
            lblLeftHallux.TabIndex = 8;
            lblLeftHallux.Text = "Left Arm";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 9F);
            textBox2.Location = new Point(18, 246);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(116, 23);
            textBox2.TabIndex = 9;
            // 
            // lblRightHallux
            // 
            lblRightHallux.AutoSize = true;
            lblRightHallux.Font = new Font("Segoe UI", 9F);
            lblRightHallux.ForeColor = Color.Black;
            lblRightHallux.Location = new Point(175, 223);
            lblRightHallux.Margin = new Padding(4, 0, 4, 0);
            lblRightHallux.Name = "lblRightHallux";
            lblRightHallux.Size = new Size(61, 15);
            lblRightHallux.TabIndex = 10;
            lblRightHallux.Text = "Right Arm";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 9F);
            textBox3.Location = new Point(175, 246);
            textBox3.Margin = new Padding(4, 3, 4, 3);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(116, 23);
            textBox3.TabIndex = 11;
            // 
            // lblAnkleIndex
            // 
            lblAnkleIndex.AutoSize = true;
            lblAnkleIndex.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnkleIndex.ForeColor = Color.FromArgb(75, 0, 130);
            lblAnkleIndex.Location = new Point(350, 183);
            lblAnkleIndex.Margin = new Padding(4, 0, 4, 0);
            lblAnkleIndex.Name = "lblAnkleIndex";
            lblAnkleIndex.Size = new Size(74, 15);
            lblAnkleIndex.TabIndex = 12;
            lblAnkleIndex.Text = "Ankle Index";
            // 
            // lblLeftAnkle
            // 
            lblLeftAnkle.AutoSize = true;
            lblLeftAnkle.Font = new Font("Segoe UI", 9F);
            lblLeftAnkle.ForeColor = Color.Black;
            lblLeftAnkle.Location = new Point(350, 223);
            lblLeftAnkle.Margin = new Padding(4, 0, 4, 0);
            lblLeftAnkle.Name = "lblLeftAnkle";
            lblLeftAnkle.Size = new Size(60, 15);
            lblLeftAnkle.TabIndex = 13;
            lblLeftAnkle.Text = "Left Ankle";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 9F);
            textBox4.Location = new Point(350, 246);
            textBox4.Margin = new Padding(4, 3, 4, 3);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(116, 23);
            textBox4.TabIndex = 14;
            // 
            // lblRightAnkle
            // 
            lblRightAnkle.AutoSize = true;
            lblRightAnkle.Font = new Font("Segoe UI", 9F);
            lblRightAnkle.ForeColor = Color.Black;
            lblRightAnkle.Location = new Point(507, 223);
            lblRightAnkle.Margin = new Padding(4, 0, 4, 0);
            lblRightAnkle.Name = "lblRightAnkle";
            lblRightAnkle.Size = new Size(68, 15);
            lblRightAnkle.TabIndex = 15;
            lblRightAnkle.Text = "Right Ankle";
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 9F);
            textBox5.Location = new Point(507, 246);
            textBox5.Margin = new Padding(4, 3, 4, 3);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(116, 23);
            textBox5.TabIndex = 16;
            // 
            // btnUpload
            // 
            btnUpload.BackColor = Color.FromArgb(0, 123, 255);
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpload.ForeColor = Color.White;
            btnUpload.Location = new Point(326, 877);
            btnUpload.Margin = new Padding(4, 3, 4, 3);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(140, 46);
            btnUpload.TabIndex = 5;
            btnUpload.Text = "Upload";
            btnUpload.UseVisualStyleBackColor = false;
            btnUpload.Click += btnUpload_Click;
            // 
            // PatientDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(793, 935);
            Controls.Add(btnUpload);
            Controls.Add(grpMedicalInfo);
            Controls.Add(grpPatientDetails);
            Controls.Add(grpDoctorDetails);
            Controls.Add(lblMandatory);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "PatientDetails";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Details";
            grpDoctorDetails.ResumeLayout(false);
            grpDoctorDetails.PerformLayout();
            grpPatientDetails.ResumeLayout(false);
            grpPatientDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ptnAge).EndInit();
            grpMedicalInfo.ResumeLayout(false);
            grpMedicalInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)aTemp).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMandatory;
        private System.Windows.Forms.GroupBox grpDoctorDetails;
        private System.Windows.Forms.Label lblSelectDoctor;
        private System.Windows.Forms.ComboBox cnsDoctor;
        private System.Windows.Forms.Label lblConsultationId;
        private System.Windows.Forms.TextBox cnsID;
        private System.Windows.Forms.Label lblUhid;
        private System.Windows.Forms.TextBox uhid;
        private System.Windows.Forms.GroupBox grpPatientDetails;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.ComboBox CbTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox eAddress;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox pNumber;
        private System.Windows.Forms.Label lblDob;
        private System.Windows.Forms.DateTimePicker dob;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.NumericUpDown ptnAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.GroupBox grpMedicalInfo;
        private System.Windows.Forms.Label lblDiabetes;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.Label lblAmbientTemp;
        private System.Windows.Forms.NumericUpDown aTemp;
        private System.Windows.Forms.Label lblHbA1c;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblBrachialIndex;
        private System.Windows.Forms.Label lblLeftHallux;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label lblRightHallux;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label lblAnkleIndex;
        private System.Windows.Forms.Label lblLeftAnkle;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label lblRightAnkle;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button btnUpload;
    }
}
