using System.ComponentModel;
using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;
using TuristickaAgencija.Patterns;

namespace TuristickaAgencija.Forms
{
    public partial class AddPackageForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }
        private readonly bool _isEditMode;
        private readonly PackageDirector _director = new PackageDirector();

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

            try
            {
                Package = vrstaPaketa.ToLower() switch
                {
                    "more" => _director.CreateSeaPackage(naziv, cena, destinacija, prevoz, brojDana, "Hotel", opis),
                    "planine" => _director.CreateMountainPackage(naziv, cena, destinacija, prevoz, brojDana, "Hotel", "Šetnja prirodom", opis),
                    "ekskurzija" => _director.CreateExcursionPackage(naziv, cena, destinacija, prevoz, brojDana, "Lokalni vodič", opis),
                    "krstarenje" => _director.CreateCruisePackage(naziv, cena, destinacija, prevoz, brojDana, "Turistički brod", 
                        "Standardna ruta", DateTime.Now.AddDays(30), "Standardna kabina", opis),
                    _ => _director.CreateStandardPackage(vrstaPaketa, naziv, cena, destinacija, prevoz, brojDana, opis)
                };

                Package.VrstaPaketa = vrstaPaketa;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri kreiranju paketa: {ex.Message}", 
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        /// Alternativna metoda koja koristi PackageBuilderFactory
        /// Može se koristiti za naprednu konfiguraciju paketa
        private Package CreatePackageWithFactory(string tipPaketa, string naziv, decimal cena, 
            string destinacija, string prevoz, int brojDana, string opis)
        {
            try
            {
                var builder = PackageBuilderFactory.CreateBuilderSafe(tipPaketa);
                
                var package = builder
                    .SetName(naziv)
                    .SetPrice(cena)
                    .SetDestination(destinacija)
                    .SetTransport(prevoz)
                    .SetDuration(brojDana)
                    .SetDescription(opis)
                    .SetActive(true)
                    .Build();

                package.VrstaPaketa = tipPaketa;
                return package;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Greška pri kreiranju paketa pomoću Factory: {ex.Message}", ex);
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
