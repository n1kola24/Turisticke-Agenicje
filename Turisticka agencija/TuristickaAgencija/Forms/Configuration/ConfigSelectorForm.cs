using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.UI;

namespace TuristickaAgencija.Forms
{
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

            ImiTheme.Apply(this);
            ImiTheme.StyleHeaderLabel(labelTitle);
            ImiTheme.Highlight(labelInstructions);
            ImiTheme.StylePrimary(btnSelect);
            ImiTheme.StyleSecondary(btnCancel);
            ImiTheme.Highlight(labelAgencyName);
            ImiTheme.Highlight(labelConnectionString);
            ImiTheme.Highlight(labelDatabaseType);

            this.Padding = new Padding(12);

            ArrangeLayout();
            this.Resize += (s, e) => ArrangeLayout();

            UpdateRadioVisuals();
            LoadAvailableConfigs();
        }

        private void InitializeForm()
        {
            this.Text = "Turisticka agencija - Izbor konfiguracije baze";
            this.Size = new Size(640, 420);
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
                        labelAgencyName.Text      = $"Naziv agencije: {lines[0]}";
                        labelConnectionString.Text = $"Connection String: {lines[1]}";
                        labelDatabaseType.Text     = $"Tip baze: {DetectDatabaseType(lines[1])}";
                        btnSelect.Enabled = true;
                    }
                    else
                    {
                        labelAgencyName.Text = "Naziv agencije: N/A";
                        labelConnectionString.Text = "Connection String: N/A";
                        labelDatabaseType.Text = "Tip baze: N/A";
                        btnSelect.Enabled = false;
                    }

                    // posle promene sadržaja, osveži visinu box-a
                    ArrangeLayout();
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
            if (string.IsNullOrWhiteSpace(connectionString)) return "Nepoznat";
            string lower = connectionString.ToLowerInvariant();
            if (lower.Contains("data source") && (lower.Contains(".db") || lower.Contains("sqlite")))
                return "SQLite";
            if (lower.Contains("server") || lower.Contains("host") || lower.Contains("mysql"))
                return "MySQL";
            return "Nepoznat";
        }

        private async void btnSelect_Click(object sender, EventArgs e)
        {
            string selectedConfigPath = GetSelectedConfigPath();
            if (!string.IsNullOrEmpty(selectedConfigPath))
            {
                try
                {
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

        private void UpdateRadioVisuals()
        {
            radioButtonSQLite.ForeColor = radioButtonSQLite.Checked ? ImiTheme.Primary : ImiTheme.Text;
            radioButtonMySQL.ForeColor  = radioButtonMySQL.Checked  ? ImiTheme.Primary : ImiTheme.Text;
        }

        private void OnDatabaseTypeChanged(object sender, EventArgs e)
        {
            UpdateConfigPreview();
            UpdateRadioVisuals();
        }

        // Precizno poravnanje + dinamička visina groupbox-a
        private void ArrangeLayout()
{
    int mx = 24;       // levi/desni margin
    int my = 20;       // donji margin za dugmad
    int gapSm = 8;     // mali razmak
    int gapMd = 12;    // srednji razmak

    int contentW = this.ClientSize.Width - mx * 2;

    // Top traka (labelTitle je Dock=Top kroz temu)
    int y = labelTitle.Bottom + gapMd;

    // Uputstvo
    labelInstructions.AutoSize = true;
    labelInstructions.Location = new Point(mx, y);
    y += labelInstructions.Height + gapSm;

    // Radio dugmad
    radioButtonSQLite.AutoSize = true;
    radioButtonSQLite.Location = new Point(mx, y);
    y += radioButtonSQLite.Height + 6;

    radioButtonMySQL.AutoSize = true;
    radioButtonMySQL.Location = new Point(mx, y);
    y += radioButtonMySQL.Height + gapMd;

    // GroupBox (širina po sadržaju, ankori za resize)
    groupBoxPreview.Location = new Point(mx, y);
    groupBoxPreview.Width = contentW;
    groupBoxPreview.Padding = new Padding(12, 18, 12, 12);
    groupBoxPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

    // --- Unutrašnji raspored i WRAP labela ---
    int innerLeft = 12;                    // unutrašnji levi padding
    int usableW = groupBoxPreview.Width - innerLeft - 12; // desni padding 12

    int gy = 28; // start unutar groupbox-a (ispod caption-a)

    // Naziv agencije
    labelAgencyName.AutoSize = true;
    labelAgencyName.MaximumSize = new Size(usableW, 0);   // WRAP
    labelAgencyName.Location = new Point(innerLeft, gy);
    gy = labelAgencyName.Bottom + 6;

    // Connection string
    labelConnectionString.AutoSize = true;
    labelConnectionString.MaximumSize = new Size(usableW, 0); // WRAP
    labelConnectionString.Location = new Point(innerLeft, gy);
    gy = labelConnectionString.Bottom + 6;

    // Tip baze
    labelDatabaseType.AutoSize = true;
    labelDatabaseType.MaximumSize = new Size(usableW, 0); // WRAP
    labelDatabaseType.Location = new Point(innerLeft, gy);
    gy = labelDatabaseType.Bottom;

    // Visina groupbox-a da obuhvati sve sa donjim paddingom
    groupBoxPreview.Height = (gy + 16);

    // Dugmad desno-dole
    int btnY = this.ClientSize.Height - my - btnSelect.Height;

    btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
    btnSelect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

    btnCancel.Location = new Point(this.ClientSize.Width - mx - btnCancel.Width, btnY);
    btnSelect.Location = new Point(btnCancel.Left - 12 - btnSelect.Width, btnY);
}

    }
}
