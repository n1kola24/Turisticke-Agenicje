using System;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za kreiranje novog config fajla
    /// </summary>
    public partial class CreateConfigForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CreatedConfigPath { get; private set; } = string.Empty;

        public CreateConfigForm()
        {
            InitializeComponent();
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

            // default vrednosti
            txtAgencyName.Text = "Turistička Agencija";
            cmbDatabaseType.SelectedIndex = 0; // SQLite
        }

        // private void cmbDatabaseType_SelectedIndexChanged(object sender, EventArgs e)
        // {
        //     UpdateConnectionStringExample();
        // }

        // private void UpdateConnectionStringExample()
        // {
        //     string selectedType = cmbDatabaseType.SelectedItem?.ToString() ?? "SQLite";
            
        //     switch (selectedType)
        //     {
        //         case "SQLite":
        //             txtConnectionString.Text = "Data Source=agencija.db;";
        //             labelExample.Text = "Primer: Data Source=moja_baza.db;";
        //             break;
        //         case "MySQL":
        //             txtConnectionString.Text = "Server=localhost;Database=turisticka_agencija;Uid=root;Pwd=;Port=3306;";
        //             labelExample.Text = "Primer: Server=localhost;Database=ime_baze;Uid=korisnik;Pwd=lozinka;Port=3306;";
        //             break;
        //     }
        // }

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

                // Dodaj .txt ekstenziju ako nije uključena
                string fileName = txtFileName.Text;
                if (!fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    fileName += ".txt";
                }

                // Kreiraj putanju
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                // Proveri da li fajl već postoji
                if (File.Exists(filePath))
                {
                    var result = MessageBox.Show($"Fajl '{fileName}' već postoji. Da li želite da ga zamene?", 
                                               "Fajl postoji", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result != DialogResult.Yes)
                        return;
                }

                // Kreiraj sadržaj config fajla
                string configContent = $"{txtAgencyName.Text.Trim()}\n{txtConnectionString.Text.Trim()}";

                // Sačuvaj fajl
                File.WriteAllText(filePath, configContent);

                CreatedConfigPath = filePath;
                MessageBox.Show($"Config fajl '{fileName}' je uspešno kreiran.", "Uspeh", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtConnectionString.Text))
                {
                    MessageBox.Show("Connection string je obavezan za testiranje.", "Greška", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Test konekcije
                btnTest.Enabled = false;
                btnTest.Text = "Testiram...";

                var testService = Patterns.DatabaseServiceFactory.CreateDatabaseService(txtConnectionString.Text);
                var testResult = testService.TestConnectionAsync().Result;

                if (testResult)
                {
                    MessageBox.Show("Konekcija je uspešna!", "Test konekcije", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Konekcija nije uspešna. Proverite connection string.", "Test konekcije", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri testiranju konekcije: {ex.Message}", "Greška", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTest.Enabled = true;
                btnTest.Text = "Testiraj konekciju";
            }
        }
    }
}
