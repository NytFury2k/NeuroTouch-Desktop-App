using System;
using System.Windows.Forms;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    /// <summary>
    /// Legacy debug window - now redirects to Serilog
    /// </summary>
    public partial class DebugWindow : Form
    {
        private static readonly Serilog.ILogger _logger = LoggerConfig.Logger.ForContext<DebugWindow>();
        private static DebugWindow? instance;
        private TextBox logTextBox = null!;

        public DebugWindow()
        {
            _logger.Information("=== DebugWindow Constructor START ===");
            InitializeComponent();
            _logger.Information("DebugWindow initialized successfully");
        }

        private void InitializeComponent()
        {
            this.logTextBox = new TextBox();
            this.SuspendLayout();

            // logTextBox
            this.logTextBox.Dock = DockStyle.Fill;
            this.logTextBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.logTextBox.Multiline = true;
            this.logTextBox.ReadOnly = true;
            this.logTextBox.ScrollBars = ScrollBars.Vertical;
            this.logTextBox.BackColor = System.Drawing.Color.Black;
            this.logTextBox.ForeColor = System.Drawing.Color.Lime;

            // DebugWindow
            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.Add(this.logTextBox);
            this.Name = "DebugWindow";
            this.Text = "NeuroApp Debug Log (Legacy - Use Serilog)";
            this.TopMost = true;
            this.ShowInTaskbar = false;

            this.ResumeLayout(false);
        }

        public static new void Show()
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new DebugWindow();
            }
            ((Form)instance).Show();
            instance.BringToFront();
        }

        /// <summary>
        /// Legacy method - now redirects to Serilog
        /// </summary>
        public static void Log(string message)
        {
            // Redirect to Serilog
            LoggerConfig.Logger.Debug("[DebugWindow] {Message}", message);
            
            // Keep the old functionality for backward compatibility during transition
            if (instance != null && !instance.IsDisposed)
            {
                instance.AppendLog(message);
            }
            // Also log to console if available
            Console.WriteLine(message);
        }

        private void AppendLog(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)delegate { AppendLog(message); });
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
            logTextBox.AppendText($"[{timestamp}] {message}\r\n");
            
            // Auto-scroll to bottom
            logTextBox.SelectionStart = logTextBox.Text.Length;
            logTextBox.ScrollToCaret();
        }
    }
}
