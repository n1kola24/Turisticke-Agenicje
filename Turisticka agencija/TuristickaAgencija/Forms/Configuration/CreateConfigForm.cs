using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za kreiranje novog config fajla (preko IConfigFacade)
    /// </summary>
    public partial class CreateConfigForm : Form
    {
        private readonly IConfigFacade _configFacade;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CreatedConfigPath { get; private set; } = string.Empty;

        // ⬇️ Sada prima facade
        public CreateConfigForm(IConfigFacade configFacade)
        {
            InitializeComponent();
            _configFacade = configFacade ?? throw new ArgumentNullException(nameof(configFacade));
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Kreiranje nove konfiguracije";

            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(700, 500);

            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // default vrednosti
            txtAgencyName.Text = "Turistička Agencija";
            if (cmbDatabaseType.Items.Count > 0) cmbDatabaseType.SelectedIndex = 0; // SQLite
            UpdateConnectionStringExample();
        }

        private void cmbDatabaseType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConnectionStringExample();
        }

        private void UpdateConnectionStringExample()
        {
            string selectedType = cmbDatabaseType.SelectedItem?.ToString() ?? "SQLite";
            switch (selectedType)
            {
                case "SQLite":
                    if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                        txtConnectionString.Text = "Data Source=agencija.db;";
                    labelExample.Text = "Primer: Data Source=moja_baza.db;";
                    break;
                case "MySQL":
                    if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                        txtConnectionString.Text = "Server=localhost;Database=turisticka_agencija;Uid=root;Pwd=;Port=3306;";
                    labelExample.Text = "Primer: Server=localhost;Database=ime_baze;Uid=korisnik;Pwd=lozinka;Port=3306;";
                    break;
                default:
                    labelExample.Text = string.Empty;
                    break;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validacija unosa
                if (string.IsNullOrWhiteSpace(txtAgencyName.Text))
                {
                    MessageBox.Show("Naziv agencije je obavezan.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAgencyName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                {
                    MessageBox.Show("Connection string je obavezan.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConnectionString.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFileName.Text))
                {
                    MessageBox.Show("Ime fajla je obavezno.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFileName.Focus();
                    return;
                }

                // Proveri overwrite
                bool overwrite = false;
                try
                {
                    // pokušaće bez overwrite-a; ako postoji, uhvatićemo izuzetak pa pitati korisnika
                    CreatedConfigPath = _configFacade.CreateConfigFile(txtFileName.Text, txtAgencyName.Text, txtConnectionString.Text, overwrite: false);
                }
                catch (IOException)
                {
                    var result = MessageBox.Show($"Fajl '{txtFileName.Text}' već postoji. Da li želite da ga zamenite?",
                        "Fajl postoji", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes) return;

                    overwrite = true;
                    CreatedConfigPath = _configFacade.CreateConfigFile(txtFileName.Text, txtAgencyName.Text, txtConnectionString.Text, overwrite);
                }

                MessageBox.Show($"Config fajl je uspešno kreiran.\n\nPutanja:\n{CreatedConfigPath}",
                    "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri kreiranju config fajla: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                {
                    MessageBox.Show("Connection string je obavezan za testiranje.", "Greška",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnTest.Enabled = false;
                btnTest.Text = "Testiram...";

                // ⬇️ async/await preko facade
                var ok = await _configFacade.TestConnectionAsync(txtConnectionString.Text);

                if (ok)
                    MessageBox.Show("Konekcija je uspešna!", "Test konekcije", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Konekcija nije uspešna. Proverite connection string.", "Test konekcije", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri testiranju konekcije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTest.Enabled = true;
                btnTest.Text = "Testiraj konekciju";
            }
        }
    }
}
