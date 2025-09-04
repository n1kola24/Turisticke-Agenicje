using System.ComponentModel;
using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Forma za dodavanje/izmenu paketa; sada koristi ComboBox destinacija i dugme za dodavanje nove destinacije.
    /// </summary>
    public partial class AddPackageForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }

        private readonly bool _isEditMode;
        private readonly PackageDirector _director = new PackageDirector();
        private readonly DestinationRepository _destinationRepository;

        public AddPackageForm(Package? package = null)
        {
            InitializeComponent();

            // Inicijalizacija repozitorijuma destinacija (isti mehanizam kao u PackageForm)
            var config = ConfigurationManager.Instance;
            var dbConnectionWrapper = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            var dbConnection = dbConnectionWrapper.GetConnectionAsync().Result; // sinhrono dobijamo pravi IDbConnection
            _destinationRepository = new DestinationRepository(dbConnection);



            _isEditMode = package != null;
            Package = package;

            InitializeForm();
            LoadDestinations();

            if (_isEditMode && Package != null)
            {
                LoadPackageData();
            }
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni paket" : "Dodaj novi paket";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // podrazumevane vrednosti
            if (cmbVrstaPaketa.Items.Count > 0) cmbVrstaPaketa.SelectedIndex = 0;
            if (cmbTipPrevoza.Items.Count > 0) cmbTipPrevoza.SelectedIndex = 0;
        }

        private async void LoadDestinations()
        {
            try
            {
                var destinacije = (await _destinationRepository.GetAllAsync()).ToList();
                cmbDestinacija.DataSource = destinacije;
                cmbDestinacija.DisplayMember = nameof(Destination.Naziv);
                cmbDestinacija.ValueMember = nameof(Destination.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju destinacija: {ex.Message}", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPackageData()
        {
            if (Package == null) return;

            txtNaziv.Text = Package.Naziv;
            nudCena.Value = Package.Cena;
            cmbVrstaPaketa.SelectedItem = Package.VrstaPaketa;
            txtOpis.Text = Package.Opis;
            cmbDestinacija.Text = Package.Destinacija; // ako ne postoji u listi, biće prikazan tekst
            cmbTipPrevoza.SelectedItem = Package.TipPrevoza;
            nudBrojDana.Value = Package.BrojDana;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isEditMode && Package != null)
                    UpdatePackageData();
                else
                    CreateNewPackage();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju paketa: {ex.Message}", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePackageData()
        {
            if (Package == null) return;

            Package.Naziv = txtNaziv.Text.Trim();
            Package.Cena = nudCena.Value;
            Package.VrstaPaketa = cmbVrstaPaketa.SelectedItem?.ToString() ?? string.Empty;
            Package.Opis = txtOpis.Text.Trim();
            Package.Destinacija = cmbDestinacija.Text;
            Package.TipPrevoza = cmbTipPrevoza.SelectedItem?.ToString() ?? string.Empty;
            Package.BrojDana = (int)nudBrojDana.Value;
        }

        private void CreateNewPackage()
        {
            var vrstaPaketa = cmbVrstaPaketa.SelectedItem?.ToString() ?? "More";
            var naziv = txtNaziv.Text.Trim();
            var cena = nudCena.Value;
            var destinacija = cmbDestinacija.Text;
            var prevoz = cmbTipPrevoza.SelectedItem?.ToString() ?? "Autobus";
            var opis = txtOpis.Text.Trim();
            var brojDana = (int)nudBrojDana.Value;

            Package = vrstaPaketa.ToLower() switch
            {
                "more" => _director.CreateSeaPackage(naziv, cena, destinacija, prevoz, brojDana, "Hotel", opis),
                "planine" => _director.CreateMountainPackage(naziv, cena, destinacija, prevoz, brojDana, "Hotel", "Šetnja prirodom", opis),
                "ekskurzija" => _director.CreateExcursionPackage(naziv, cena, destinacija, prevoz, brojDana, "Lokalni vodič", opis),
                "krstarenje" => _director.CreateCruisePackage(naziv, cena, destinacija, prevoz, brojDana,
                    "Turistički brod", "Standardna ruta", DateTime.Now.AddDays(30), "Standardna kabina", opis),
                _ => _director.CreateStandardPackage(vrstaPaketa, naziv, cena, destinacija, prevoz, brojDana, opis)
            };

            Package.VrstaPaketa = vrstaPaketa;
        }

        private async void btnAddDestination_Click(object? sender, EventArgs e)
        {
            using var form = new AddDestinationForm();
            if (form.ShowDialog() == DialogResult.OK && form.Destination != null)
            {
                var newDest = await _destinationRepository.AddAsync(form.Destination);
                await Task.Yield(); // odmah potom refresh
                LoadDestinations();
                // pokušaj selekcije po Id (ako data source već sadrži novu destinaciju)
                cmbDestinacija.SelectedValue = newDest.Id;
                // fallback: po tekstu
                if (cmbDestinacija.SelectedValue == null)
                    cmbDestinacija.Text = newDest.Naziv;
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
                errors.Add("Naziv paketa je obavezno polje.");

            if (nudCena.Value <= 0)
                errors.Add("Cena mora biti pozitivna.");

            if (string.IsNullOrWhiteSpace(cmbDestinacija.Text))
                errors.Add("Destinacija je obavezno polje.");

            if (cmbVrstaPaketa.SelectedItem == null)
                errors.Add("Vrsta paketa je obavezna.");

            if (cmbTipPrevoza.SelectedItem == null)
                errors.Add("Tip prevoza je obavezan.");

            if (nudBrojDana.Value <= 0)
                errors.Add("Broj dana mora biti pozitivan.");

            if (errors.Any())
            {
                MessageBox.Show("Molimo vas da ispravite sledeće greške:\n\n" + string.Join("\n", errors),
                    "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
