using System;
using System.IO;
using System.Windows.Forms;
using NeuroAppp.Logging;

namespace NeuroAppp
{
    public class PdfManager
    {
        private static readonly Serilog.ILogger Logger = LoggerConfig.Logger.ForContext<PdfManager>();
        private static string? lastPdfData;
        private static string? lastPdfFilename;        public static void StorePdf(string base64PdfData, string filename)
        {
            Logger.Information("=== PDF Storage Function START ===");
            Logger.Information("PDF Storage - Filename: {Filename}", filename);
            Logger.Debug("PDF Storage - Data Length: {DataLength} characters", base64PdfData?.Length ?? 0);
            
            lastPdfData = base64PdfData;
            lastPdfFilename = filename;
            
            Logger.Information("PDF Storage - Successfully stored PDF data");
            Logger.Information("=== PDF Storage Function COMPLETE ===");
        }        public static bool HasPdf()
        {
            bool hasPdf = !string.IsNullOrEmpty(lastPdfData);
            Logger.Information($"PDF Check - Has PDF: {hasPdf}");
            Logger.Debug($"PDF Check - Has PDF: {hasPdf}");
            return hasPdf;
        }        public static void ShowPdf()
        {
            Logger.Information($"=== PDF Show Start ===");
            Logger.Debug($"=== PDF Show Start ===");
            
            if (!HasPdf())
            {
                Logger.Information("PDF Show - No PDF available, showing info message");
                Logger.Debug("PDF Show - No PDF available, showing info message");
                MessageBox.Show("No PDF report available.", "PDF Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Logger.Information("PDF Show - PDF available, prompting user to save");
                Logger.Debug("PDF Show - PDF available, prompting user to save");
                
                // Try to save and open the PDF
                var result = MessageBox.Show(
                    "Would you like to save the PDF report to your computer?", 
                    "PDF Report Available", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                Logger.Information($"PDF Show - User choice: {result}");
                Logger.Debug($"PDF Show - User choice: {result}");

                if (result == DialogResult.Yes)
                {
                    Logger.Information("PDF Show - User chose to save, calling SavePdfToDevice");
                    Logger.Debug("PDF Show - User chose to save, calling SavePdfToDevice");
                    SavePdfToDevice();
                }
                else
                {
                    Logger.Information("PDF Show - User chose not to save");
                    Logger.Debug("PDF Show - User chose not to save");
                }
            }
            catch (Exception ex)
            {
                Logger.Information($"PDF Show - Exception: {ex.Message}");
                Logger.Debug($"PDF Show - Exception: {ex.Message}");
                MessageBox.Show($"Error handling PDF: {ex.Message}", "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            Logger.Information($"=== PDF Show Complete ===");
            Logger.Debug($"=== PDF Show Complete ===");
        }        public static void SavePdfToDevice()
        {
            Logger.Information($"=== PDF Save Start ===");
            Logger.Debug($"=== PDF Save Start ===");
            
            if (!HasPdf())
            {
                Logger.Information("PDF Save - No PDF available, showing info message");
                Logger.Debug("PDF Save - No PDF available, showing info message");
                MessageBox.Show("No PDF report available.", "PDF Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Logger.Information($"PDF Save - Opening save dialog, suggested filename: {lastPdfFilename ?? "NeuroTouch_Report.pdf"}");
                Logger.Debug($"PDF Save - Opening save dialog, suggested filename: {lastPdfFilename ?? "NeuroTouch_Report.pdf"}");
                
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "PDF Files|*.pdf";
                    saveDialog.Title = "Save NeuroTouch Report";
                    saveDialog.FileName = lastPdfFilename ?? "NeuroTouch_Report.pdf";

                    Logger.Information("PDF Save - Showing save dialog to user");
                    Logger.Debug("PDF Save - Showing save dialog to user");

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        Logger.Information($"PDF Save - User selected file path: {saveDialog.FileName}");
                        Logger.Debug($"PDF Save - User selected file path: {saveDialog.FileName}");
                        
                        Logger.Information("PDF Save - Converting base64 to bytes");
                        Logger.Debug("PDF Save - Converting base64 to bytes");
                        byte[] pdfBytes = Convert.FromBase64String(lastPdfData!);
                        
                        Logger.Information($"PDF Save - Writing {pdfBytes.Length} bytes to file");
                        Logger.Debug($"PDF Save - Writing {pdfBytes.Length} bytes to file");
                        File.WriteAllBytes(saveDialog.FileName, pdfBytes);
                        
                        Logger.Information("PDF Save - File written successfully, prompting to open");
                        Logger.Debug("PDF Save - File written successfully, prompting to open");

                        var result = MessageBox.Show(
                            $"PDF saved successfully to:\n{saveDialog.FileName}\n\nWould you like to open it now?",
                            "PDF Saved",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        Logger.Information($"PDF Save - User choice to open: {result}");
                        Logger.Debug($"PDF Save - User choice to open: {result}");

                        if (result == DialogResult.Yes)
                        {
                            Logger.Information("PDF Save - Opening PDF with system default application");
                            Logger.Debug("PDF Save - Opening PDF with system default application");
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                            Logger.Information("PDF Save - PDF opened successfully");
                            Logger.Debug("PDF Save - PDF opened successfully");
                        }
                    }
                    else
                    {
                        Logger.Information("PDF Save - User cancelled save dialog");
                        Logger.Debug("PDF Save - User cancelled save dialog");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Information($"PDF Save - Exception: {ex.Message}");
                Logger.Debug($"PDF Save - Exception: {ex.Message}");
                MessageBox.Show($"Error saving PDF: {ex.Message}", "PDF Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            Logger.Information($"=== PDF Save Complete ===");
            Logger.Debug($"=== PDF Save Complete ===");
        }        public static void ClearPdf()
        {
            Logger.Information("PDF Clear - Clearing stored PDF data");
            Logger.Debug("PDF Clear - Clearing stored PDF data");
            
            lastPdfData = null;
            lastPdfFilename = null;
            
            Logger.Information("PDF Clear - PDF data cleared successfully");
            Logger.Debug("PDF Clear - PDF data cleared successfully");
        }
    }
}
