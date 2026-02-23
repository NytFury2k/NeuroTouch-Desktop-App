using System;
using System.Windows.Forms;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public partial class LoginForm : Form
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<LoginForm>();
        // Modern gradient background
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

        public LoginForm()
        {
            _logger.Information("=== LoginForm Constructor - START ===");
            _logger.Debug("Initializing LoginForm components");
            
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();

            _logger.Information("LoginForm initialized successfully");
            _logger.Debug("Setting up modern UI styling");

            // Center the form on screen
            this.StartPosition = FormStartPosition.CenterScreen;

            // Ensure fields start empty and password is masked
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtPassword.UseSystemPasswordChar = true;

            // Ensure the logo fits the frame
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BackColor = System.Drawing.Color.Transparent;
            pictureBox1.BorderStyle = BorderStyle.None;

            // Modernize login button
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.BackColor = System.Drawing.Color.FromArgb(58, 123, 213);
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(58, 213, 178);
            btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(40, 90, 150);
            btnLogin.Cursor = Cursors.Hand;

            // Modernize textboxes
            txtUsername.BorderStyle = BorderStyle.None;
            txtPassword.BorderStyle = BorderStyle.None;
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 10);
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10);
            txtUsername.BackColor = System.Drawing.Color.WhiteSmoke;
            txtPassword.BackColor = System.Drawing.Color.WhiteSmoke;
            txtUsername.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
            
            _logger.Information("=== LoginForm Constructor - COMPLETE ===");
            _logger.Debug("LoginForm UI styling setup finished successfully");

            // Center the login panel after InitializeComponent
            if (this.Controls.Count > 0 && this.Controls[0] is Panel loginPanel)
            {
                loginPanel.BackColor = System.Drawing.Color.White;
                loginPanel.Padding = new Padding(20);
                // Center the panel
                loginPanel.Left = (this.ClientSize.Width - loginPanel.Width) / 2;
                loginPanel.Top = (this.ClientSize.Height - loginPanel.Height) / 2;
                // No shadow drawing here
                // Align Username label
                if (loginPanel.Controls.ContainsKey("labelUsername"))
                {
                    var lblUsername = loginPanel.Controls["labelUsername"] as Label;
                    if (lblUsername != null)
                    {
                        lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                        lblUsername.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                        lblUsername.Left = txtUsername.Left;
                        lblUsername.Top = txtUsername.Top - lblUsername.Height - 8;
                    }
                }
                // Align Password label
                if (loginPanel.Controls.ContainsKey("labelPassword"))
                {
                    var lblPassword = loginPanel.Controls["labelPassword"] as Label;
                    if (lblPassword != null)
                    {
                        lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                        lblPassword.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
                        lblPassword.Left = txtPassword.Left;
                        lblPassword.Top = txtPassword.Top - lblPassword.Height - 8;
                    }
                }
            }
        }        private async void btnLogin_Click(object sender, EventArgs e)
        {
            _logger.Information("=== LOGIN BUTTON CLICKED ===");
            _logger.Debug("Starting login process");
            
            // Validate input
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            _logger.Debug("Validating user input - Username: {Username}", string.IsNullOrEmpty(username) ? "[EMPTY]" : "[PROVIDED]");

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                _logger.Warning("Login validation failed - Missing credentials");
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Disable login button and show loading
            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";
            
            _logger.Information("Sending login request to API - Username: {Username}", username);

            try
            {
                // Call API for authentication
                var loginResponse = await ApiService.LoginAsync(username, password);

                if (loginResponse.User != null && !string.IsNullOrEmpty(loginResponse.Sessid))
                {
                    _logger.Information("Login successful - User: {UserName}, SessionId: {SessionId}", loginResponse.User.Name, loginResponse.Sessid);
                    MessageBox.Show($"Login successful! Welcome, {loginResponse.User.Name}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    _logger.Information("Opening HomeForm and closing LoginForm");
                    // Open HomeForm and close LoginForm
                    var homeForm = new HomeForm();
                    homeForm.Show();
                    this.Hide();
                }
                else
                {
                    string errorMessage = !string.IsNullOrEmpty(loginResponse.Error) 
                        ? loginResponse.Error 
                        : "Invalid username or password. Please try again.";
                    
                    _logger.Warning("Login failed - Error: {ErrorMessage}", errorMessage);
                    MessageBox.Show(errorMessage, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Text = ""; // Clear password field
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Login exception - {ErrorMessage}", ex.Message);
                MessageBox.Show($"Login failed: {ex.Message}", "Network Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Text = "";
                txtUsername.Focus();
            }
            finally
            {
                // Re-enable login button
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
                _logger.Debug("Login process complete - Button re-enabled");
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void LoginForm_Load(object sender, EventArgs e) { }

        // Implement the lblUsername_Click method
        private void lblUsername_Click(object sender, EventArgs e)
        {
            // Add your logic here, e.g., display a message box
            MessageBox.Show("Username label clicked!");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
