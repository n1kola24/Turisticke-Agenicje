using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using TuristickaAgencija.Patterns;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za izbor config fajla na početku programa
    /// </summary>
    public partial class ConfigSelectorForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedConfigPath { get; private set; } = string.Empty;
        
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ConfigSelected { get; private set; } = false;

        public ConfigSelectorForm()
        {
            InitializeComponent();
            InitializeForm();
            LoadAvailableConfigs();
        }

        private void InitializeForm()
        {
            this.Text = "Izbor konfiguracije baze podataka";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
        }

        private void LoadAvailableConfigs()
        {
            // Kreiraj default config fajlove ako ne postoji
            AddDefaultConfigIfNotExists("config.txt", "SQLite konfiguracija", "Data Source=agencija.db;");
            AddDefaultConfigIfNotExists("config_mysql.txt", "MySQL konfiguracija", "Server=localhost;Database=turisticka_agencija;Uid=root;Pwd=;");

            // Postavi SQLite kao default izbor
            UpdateConfigPreview();
        }

        private static string GetProjectRoot()
        {
            // exe: ...\bin\Debug\netX => project root is three levels up
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
        }

        private void AddDefaultConfigIfNotExists(string fileName, string description, string connectionString)
        {
            string filePath = Path.Combine(GetProjectRoot(), fileName);
            Debug.WriteLine($"🔍 Checking for config file: {filePath}");
            if (!File.Exists(filePath))
            {
                try
                {
                    File.WriteAllText(filePath, $"Turistička Agencija\n{connectionString}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error creating default config {fileName}: {ex.Message}");
                }
            }
        }

        private void UpdateConfigPreview()
        {
            string selectedConfigPath = GetSelectedConfigPath();
            
            if (!string.IsNullOrEmpty(selectedConfigPath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(selectedConfigPath);
                    Debug.WriteLine($"🔍 Reading config file: {selectedConfigPath}");
                    Debug.WriteLine($"🔍 Config file contents: {string.Join("\n", lines)}");
                    
                    if (lines.Length >= 2)
                    {
                        labelAgencyName.Text = $"Naziv agencije: {lines[0]}";
                        labelConnectionString.Text = $"Connection String: {lines[1]}";
                        
                        // Detektuj tip baze
                        string dbType = DetectDatabaseType(lines[1]);
                        labelDatabaseType.Text = $"Tip baze: {dbType}";
                        
                        btnSelect.Enabled = true;
                    }
                    else
                    {
                        labelAgencyName.Text = "Naziv agencije: N/A";
                        labelConnectionString.Text = "Connection String: N/A";
                        labelDatabaseType.Text = "Tip baze: N/A";
                        btnSelect.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri čitanju config fajla: {ex.Message}", 
                                  "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnSelect.Enabled = false;
                }
            }
        }

        private string GetSelectedConfigPath()
        {
            string projectRoot = GetProjectRoot();

            if (radioButtonSQLite.Checked)
                return Path.Combine(projectRoot, "config.txt");
            if (radioButtonMySQL.Checked)
                return Path.Combine(projectRoot, "config_mysql.txt");

            return Path.Combine(projectRoot, "config.txt");
        }

        private string DetectDatabaseType(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return "Nepoznat";

            string lower = connectionString.ToLowerInvariant();
            
            if (lower.Contains("data source") && (lower.Contains(".db") || lower.Contains("sqlite")))
                return "SQLite";
            else if (lower.Contains("server") || lower.Contains("host") || lower.Contains("mysql"))
                return "MySQL";
            else
                return "Nepoznat";
        }

        private async void btnSelect_Click(object sender, EventArgs e)
        {
            string selectedConfigPath = GetSelectedConfigPath();
            
            if (!string.IsNullOrEmpty(selectedConfigPath))
            {
                try
                {
                    // Test konekcije pre potvrde
                    string[] lines = File.ReadAllLines(selectedConfigPath);
                    if (lines.Length >= 2)
                    {
                        var testService = DatabaseServiceFactory.CreateDatabaseService(lines[1]);
                        var testResult = await testService.TestConnectionAsync();

                        if (testResult)
                        {
                            SelectedConfigPath = selectedConfigPath;
                            ConfigSelected = true;
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Konekcija sa bazom nije uspešna. Molimo proverite config fajl.", 
                                          "Greška konekcije", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri testiranju konekcije: {ex.Message}", 
                                  "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Metoda se poziva kada se promeni radio button izbor
        private void OnDatabaseTypeChanged(object sender, EventArgs e)
        {
            UpdateConfigPreview();
        }
    }
}
