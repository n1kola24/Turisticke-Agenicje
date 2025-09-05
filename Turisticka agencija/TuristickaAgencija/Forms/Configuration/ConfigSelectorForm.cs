using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za izbor config fajla na početku programa (preko Config Facade sloja)
    /// </summary>
    public partial class ConfigSelectorForm : Form
    {
        private readonly IConfigFacade _configFacade;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedConfigPath { get; private set; } = string.Empty;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ConfigSelected { get; private set; } = false;

        // ⬇️ Sada prima IConfigFacade
        public ConfigSelectorForm(IConfigFacade configFacade)
        {
            InitializeComponent();

            _configFacade = configFacade ?? throw new ArgumentNullException(nameof(configFacade));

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

            this.AcceptButton = btnSelect;
            this.CancelButton = btnCancel;
        }

        private void LoadAvailableConfigs()
        {
            // Kreiraj default config fajlove ako ne postoje (preko facade)
            _configFacade.EnsureDefaultConfigs();

            // Postavi SQLite kao default izbor i prikaži preview
            if (radioButtonSQLite != null) radioButtonSQLite.Checked = true;
            UpdateConfigPreview();
        }

        private void UpdateConfigPreview()
        {
            string selectedConfigPath = GetSelectedConfigPath();
            if (string.IsNullOrWhiteSpace(selectedConfigPath))
            {
                SetPreviewUnavailable();
                return;
            }

            var preview = _configFacade.ReadPreview(selectedConfigPath);
            if (preview == null)
            {
                SetPreviewUnavailable();
                return;
            }

            labelAgencyName.Text = $"Naziv agencije: {preview.AgencyName}";
            labelConnectionString.Text = $"Connection String: {preview.ConnectionString}";
            labelDatabaseType.Text = $"Tip baze: {DbKindToText(preview.DatabaseType)}";
            btnSelect.Enabled = true;
        }

        private void SetPreviewUnavailable()
        {
            labelAgencyName.Text = "Naziv agencije: N/A";
            labelConnectionString.Text = "Connection String: N/A";
            labelDatabaseType.Text = "Tip baze: N/A";
            btnSelect.Enabled = false;
        }

        private string GetSelectedConfigPath()
        {
            if (radioButtonSQLite != null && radioButtonSQLite.Checked)
                return _configFacade.GetSQLiteConfigPath();

            if (radioButtonMySQL != null && radioButtonMySQL.Checked)
                return _configFacade.GetMySqlConfigPath();

            return _configFacade.GetSQLiteConfigPath(); // fallback
        }

        private static string DbKindToText(DatabaseKind kind)
            => kind switch
            {
                DatabaseKind.SQLite => "SQLite",
                DatabaseKind.MySQL => "MySQL",
                _ => "Nepoznat"
            };

        private async void btnSelect_Click(object sender, EventArgs e)
        {
            string selectedConfigPath = GetSelectedConfigPath();
            if (string.IsNullOrWhiteSpace(selectedConfigPath))
                return;

            try
            {
                var preview = _configFacade.ReadPreview(selectedConfigPath);
                if (preview == null)
                {
                    MessageBox.Show("Config fajl nije validan.", "Greška",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Test konekcije (ASYNC, bez .Result deadlock-a)
                btnSelect.Enabled = false;
                var ok = await _configFacade.TestConnectionAsync(preview.ConnectionString);
                btnSelect.Enabled = true;

                if (ok)
                {
                    SelectedConfigPath = selectedConfigPath;
                    ConfigSelected = true;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Konekcija sa bazom nije uspešna. Molimo proverite config fajl.",
                        "Greška konekcije",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                btnSelect.Enabled = true;
                MessageBox.Show($"Greška pri testiranju konekcije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Poveži na CheckedChanged oba radio button-a
        private void OnDatabaseTypeChanged(object sender, EventArgs e)
        {
            UpdateConfigPreview();
        }
    }
}
