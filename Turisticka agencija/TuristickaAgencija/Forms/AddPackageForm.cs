using System.ComponentModel;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu paketa (jednostavna verzija)
    /// </summary>
    public partial class AddPackageForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }
        private readonly bool _isEditMode;

        public AddPackageForm(Package? package = null)
        {
            InitializeComponent();
            
            _isEditMode = package != null;
            Package = package;
            
            InitializeForm();
            
            if (_isEditMode && Package != null)
            {
                LoadPackageData();
            }
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Izmeni paket" : "Dodaj novi paket";
            this.Size = new Size(570, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            // Set default values for combo boxes
            cmbVrstaPaketa.SelectedIndex = 0;
            cmbTipPrevoza.SelectedIndex = 0;
        }

        private void LoadPackageData()
        {
            if (Package == null) return;

            txtNaziv.Text = Package.Naziv;
            nudCena.Value = Package.Cena;
            cmbVrstaPaketa.SelectedItem = Package.VrstaPaketa;
            txtOpis.Text = Package.Opis;
            txtDestinacija.Text = Package.Destinacija;
            cmbTipPrevoza.SelectedItem = Package.TipPrevoza;
            nudBrojDana.Value = Package.BrojDana;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    if (_isEditMode && Package != null)
                    {
                        // Update existing package
                        UpdatePackageData();
                    }
                    else
                    {
                        // Create new package based on selected type
                        CreateNewPackage();
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri čuvanju paketa: {ex.Message}", 
                                  "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdatePackageData()
        {
            if (Package == null) return;

            Package.Naziv = txtNaziv.Text.Trim();
            Package.Cena = nudCena.Value;
            Package.VrstaPaketa = cmbVrstaPaketa.SelectedItem?.ToString() ?? "";
            Package.Opis = txtOpis.Text.Trim();
            Package.Destinacija = txtDestinacija.Text.Trim();
            Package.TipPrevoza = cmbTipPrevoza.SelectedItem?.ToString() ?? "";
            Package.BrojDana = (int)nudBrojDana.Value;
        }

        private void CreateNewPackage()
        {
            var vrstaPaketa = cmbVrstaPaketa.SelectedItem?.ToString() ?? "More";
            var naziv = txtNaziv.Text.Trim();
            var cena = nudCena.Value;
            var destinacija = txtDestinacija.Text.Trim();
            var prevoz = cmbTipPrevoza.SelectedItem?.ToString() ?? "Autobus";
            var opis = txtOpis.Text.Trim();
            var brojDana = (int)nudBrojDana.Value;

            // Koristi jednostavan pristup za sada - Builder Pattern je implementiran ali komplikovan
            Package = vrstaPaketa switch
            {
                "More" => new AranzmanZaMore(),
                "Planine" => new AranzmanZaPlanine(),
                "Ekskurzija" => new Ekskurzija(),
                "Krstarenje" => new Krstarenje(),
                _ => new AranzmanZaMore()
            };

            // Set basic properties
            Package.Naziv = naziv;
            Package.Cena = cena;
            Package.VrstaPaketa = vrstaPaketa;
            Package.Opis = opis;
            Package.Destinacija = destinacija;
            Package.TipPrevoza = prevoz;
            Package.BrojDana = brojDana;
            Package.Aktivan = true;

            // Set default specific properties based on type
            SetDefaultSpecificProperties(Package);
        }

        private void SetDefaultSpecificProperties(Package package)
        {
            switch (package)
            {
                case AranzmanZaMore more:
                    more.VrstaSmestaja = "Hotel";
                    more.ZvezdiceHotela = 3;
                    more.UkljucenDorucak = true;
                    break;

                case AranzmanZaPlanine planine:
                    planine.VrstaSmestaja = "Hotel";
                    planine.DodatneAktivnosti = "Šetnja prirodom";
                    planine.VodicUsluge = false;
                    planine.SkijaskaOprema = false;
                    break;

                case Ekskurzija ekskurzija:
                    ekskurzija.Vodic = "Lokalni vodič";
                    ekskurzija.Trajanje = package.BrojDana;
                    ekskurzija.ObilasciMesta = "Glavne znamenitosti";
                    ekskurzija.UkljucenUlaznice = true;
                    break;

                case Krstarenje krstarenje:
                    krstarenje.Brod = "Turisti brod";
                    krstarenje.Ruta = "Mediteranska ruta";
                    krstarenje.DatumPolaska = DateTime.Now.AddDays(30);
                    krstarenje.TipKabine = "Standardna";
                    krstarenje.AllInclusive = false;
                    break;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
                errors.Add("Naziv paketa je obavezno polje.");

            if (nudCena.Value <= 0)
                errors.Add("Cena mora biti pozitivna.");

            if (string.IsNullOrWhiteSpace(txtDestinacija.Text))
                errors.Add("Destinacija je obavezno polje.");

            if (cmbVrstaPaketa.SelectedItem == null)
                errors.Add("Vrsta paketa je obavezna.");

            if (cmbTipPrevoza.SelectedItem == null)
                errors.Add("Tip prevoza je obavezan.");

            if (nudBrojDana.Value <= 0)
                errors.Add("Broj dana mora biti pozitivan.");

            if (errors.Any())
            {
                var errorMessage = "Molimo vas da ispravite sledeće greške:\n\n" + 
                                 string.Join("\n", errors);
                MessageBox.Show(errorMessage, "Validacija", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
