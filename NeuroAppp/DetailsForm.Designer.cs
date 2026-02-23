namespace NeuroAppp
{
    partial class DetailsForm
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
            panel1 = new Panel();
            lblRemCredits = new Label();
            lblCredits = new Label();
            btnPreview = new Button();
            label1 = new Label();
            lblStatus = new Label();
            button2 = new Button();
            button1 = new Button();
            btnExistingPatient = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(70, 143, 175);
            panel1.Controls.Add(lblRemCredits);
            panel1.Controls.Add(lblCredits);
            panel1.Controls.Add(btnPreview);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnExistingPatient);
            panel1.Location = new Point(213, 67);
            panel1.Name = "panel1";
            panel1.Size = new Size(347, 226);
            panel1.TabIndex = 0;
            //            // lblRemCredits
            // 
            lblRemCredits.AutoSize = true;
            lblRemCredits.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRemCredits.ForeColor = Color.FromArgb(220, 53, 69);
            lblRemCredits.BackColor = Color.Transparent;
            lblRemCredits.Location = new Point(125, 50);
            lblRemCredits.Name = "lblRemCredits";
            lblRemCredits.Size = new Size(65, 19);
            lblRemCredits.TabIndex = 6;
            lblRemCredits.Text = "Loading...";
            lblRemCredits.Click += lblRemCredits_Click;
            //            // lblCredits
            // 
            lblCredits.AutoSize = true;
            lblCredits.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCredits.ForeColor = Color.FromArgb(58, 123, 213);
            lblCredits.BackColor = Color.Transparent;
            lblCredits.Location = new Point(20, 50);
            lblCredits.Name = "lblCredits";
            lblCredits.Size = new Size(85, 19);
            lblCredits.TabIndex = 5;
            lblCredits.Text = "Credits left:";
            lblCredits.Click += lblCredits_Click;            // 
            // btnPreview
            // 
            btnPreview.FlatStyle = FlatStyle.Popup;
            btnPreview.Location = new Point(3, 139);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(75, 23);
            btnPreview.TabIndex = 4;
            btnPreview.Text = "Preview";
            btnPreview.UseVisualStyleBackColor = true;
            btnPreview.Click += BtnPreview_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 11);
            label1.Name = "label1";
            label1.Size = new Size(116, 21);
            label1.TabIndex = 3;
            label1.Text = "Device Status :";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(122, 17);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(170, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Waiting for data from device....";
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(3, 85);
            button2.Name = "button2";
            button2.Size = new Size(146, 23);
            button2.TabIndex = 1;
            button2.Text = "New Patient";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(206, 200);
            button1.Name = "button1";
            button1.Size = new Size(141, 23);
            button1.TabIndex = 0;
            button1.Text = "Upload to server";
            button1.UseVisualStyleBackColor = false;
            button1.Click += Button1_Click;
            // 
            // btnExistingPatient
            // 
            btnExistingPatient.FlatStyle = FlatStyle.Popup;
            btnExistingPatient.ImageAlign = ContentAlignment.MiddleLeft;
            btnExistingPatient.Location = new Point(170, 85);
            btnExistingPatient.Name = "btnExistingPatient";
            btnExistingPatient.Size = new Size(146, 23);
            btnExistingPatient.TabIndex = 7;
            btnExistingPatient.Text = "Existing Patient";
            btnExistingPatient.UseVisualStyleBackColor = true;
            btnExistingPatient.Click += btnExistingPatient_Click;
            // 
            // DetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(1, 42, 74);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "DetailsForm";
            Text = "DetailsForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button2;
        private Button button1;
        private Label lblStatus;
        private Button btnPreview;
        private Label label1;
        private Label lblCredits;
        private Label lblRemCredits;
        private Button btnExistingPatient;
    }
}
