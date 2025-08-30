using System;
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
            listBoxConfigs.Items.Clear();
            
            // Učitaj dostupne config fajlove
            string currentDirectory = Directory.GetCurrentDirectory();
            string[] configFiles = Directory.GetFiles(currentDirectory, "*config*.txt", SearchOption.TopDirectoryOnly);
            
            foreach (string configFile in configFiles)
            {
                string fileName = Path.GetFileName(configFile);
                listBoxConfigs.Items.Add(new ConfigItem(fileName, configFile));
            }

            // Dodaj default config fajlove ako ne postoje
            AddDefaultConfigIfNotExists("config.txt", "SQLite konfiguracija", "Data Source=agencija.db;");
            AddDefaultConfigIfNotExists("config_mysql.txt", "MySQL konfiguracija", "Server=localhost;Database=turisticka_agencija;Uid=root;Pwd=;Port=3306;");

            if (listBoxConfigs.Items.Count > 0)
            {
                listBoxConfigs.SelectedIndex = 0;
                UpdateConfigPreview();
            }
        }

        private void AddDefaultConfigIfNotExists(string fileName, string description, string connectionString)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            
            if (!File.Exists(filePath))
            {
                try
                {
                    File.WriteAllText(filePath, $"Turistička Agencija\n{connectionString}");
                    listBoxConfigs.Items.Add(new ConfigItem($"{fileName} ({description})", filePath));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error creating default config {fileName}: {ex.Message}");
                }
            }
        }

        private void UpdateConfigPreview()
        {
            if (listBoxConfigs.SelectedItem is ConfigItem selectedConfig)
            {
                try
                {
                    string[] lines = File.ReadAllLines(selectedConfig.FilePath);
                    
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

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (listBoxConfigs.SelectedItem is ConfigItem selectedConfig)
            {
                try
                {
                    // Test konekcije pre potvrde
                    string[] lines = File.ReadAllLines(selectedConfig.FilePath);
                    if (lines.Length >= 2)
                    {
                        var testService = DatabaseServiceFactory.CreateDatabaseService(lines[1]);
                        var testResult = testService.TestConnectionAsync().Result;
                        
                        if (testResult)
                        {
                            SelectedConfigPath = selectedConfig.FilePath;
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

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = Directory.GetCurrentDirectory();
                openFileDialog.Filter = "Config files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = Path.GetFileName(openFileDialog.FileName);
                    listBoxConfigs.Items.Add(new ConfigItem(fileName, openFileDialog.FileName));
                    listBoxConfigs.SelectedIndex = listBoxConfigs.Items.Count - 1;
                    UpdateConfigPreview();
                }
            }
        }

        private void listBoxConfigs_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigPreview();
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            using (var createConfigForm = new CreateConfigForm())
            {
                if (createConfigForm.ShowDialog() == DialogResult.OK)
                {
                    LoadAvailableConfigs();
                    
                    // Selektuj novokteani config
                    for (int i = 0; i < listBoxConfigs.Items.Count; i++)
                    {
                        if (listBoxConfigs.Items[i] is ConfigItem item && 
                            item.FilePath == createConfigForm.CreatedConfigPath)
                        {
                            listBoxConfigs.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }
    }

    /// <summary>
    /// Helper klasa za config item
    /// </summary>
    public class ConfigItem
    {
        public string DisplayName { get; }
        public string FilePath { get; }

        public ConfigItem(string displayName, string filePath)
        {
            DisplayName = displayName;
            FilePath = filePath;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
