using System;
using System.Windows.Forms;
using System.Drawing;

namespace NeuroAppp
{
    partial class HomeForm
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
            deviceConnect = new Button();
            btnLogout = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // deviceConnect
            // 
            deviceConnect.BackColor = SystemColors.Window;
            deviceConnect.FlatStyle = FlatStyle.Popup;
            deviceConnect.Location = new Point(99, 72);
            deviceConnect.Name = "deviceConnect";
            deviceConnect.Size = new Size(75, 23);
            deviceConnect.TabIndex = 0;
            deviceConnect.Text = "Connect";
            deviceConnect.UseVisualStyleBackColor = false;
            deviceConnect.Click += deviceConnect_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Popup;
            btnLogout.Location = new Point(99, 111);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(75, 23);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DimGray;
            panel1.Controls.Add(deviceConnect);
            panel1.Controls.Add(btnLogout);
            panel1.Location = new Point(195, 123);
            panel1.Name = "panel1";
            panel1.Size = new Size(275, 214);
            panel1.TabIndex = 3;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(734, 474);
            Controls.Add(panel1);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HomeForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button deviceConnect;
        private System.Windows.Forms.Button btnLogout;
        private Panel panel1;
    }
}
