using System.ComponentModel;
using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Forma za dodavanje/izmenu paketa; koristi ComboBox destinacija i (opciono) facade.
    /// </summary>
    public partial class AddPackageForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade? _facade;                 // NOVO: može preko facade
        private readonly DestinationRepository? _destinationRepository; // fallback: repo

        // 1) Stari ctor (kompatibilnost) – koristi repo
        public AddPackageForm(Package? package = null)
        {
            InitializeComponent();

            var config = ConfigurationManager.Instance;
            var dbConnectionWrapper = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _destinationRepository = new DestinationRepository(dbConnectionWrapper);

            _isEditMode = package != null;
            Package = package;

            InitializeForm();
            LoadDestinations();

            if (_isEditMode && Package != null)
                LoadPackageData();
        }

        // 2) Novi ctor – koristi facade
        public AddPackageForm(ITravelAgencyFacade facade, Package? package = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));

            _isEditMode = package != null;
            Package = package;

            InitializeForm();
            LoadDestinations();

            if (_isEditMode && Package != null)
                LoadPackageData();
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni paket" : "Dodaj novi paket";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            if (cmbVrstaPaketa.Items.Count > 0) cmbVrstaPaketa.SelectedIndex = 0;
            if (cmbTipPrevoza.Items.Count > 0) cmbTipPrevoza.SelectedIndex = 0;
        }

        private async void LoadDestinations()
        {
            try
            {
                IEnumerable<Destination> destinacije;

                if (_facade != null)
                    destinacije = await _facade.GetAllDestinationsAsync();
                else if (_destinationRepository != null)
                    destinacije = await _destinationRepository.GetAllAsync();
                else
                    destinacije = Array.Empty<Destination>();

                var list = destinacije.ToList();
                var defaultOption = new Destination { Id = -1, Naziv = "Izaberite destinaciju" };
                list.Insert(0, defaultOption);

                cmbDestinacija.DataSource = list;
                cmbDestinacija.DisplayMember = nameof(Destination.Naziv);
                cmbDestinacija.ValueMember = nameof(Destination.Id);
                cmbDestinacija.SelectedIndex = 0;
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
            cmbDestinacija.Text = Package.Destinacija; // tekstualni fallback
            cmbTipPrevoza.SelectedItem = Package.TipPrevoza;
            nudBrojDana.Value = Package.BrojDana;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isEditMode && Package != null)
                {
                    UpdatePackageData();
                    if (_facade != null)
                        Package = await _facade.UpdatePackageAsync(Package);
                }
                else
                {
                    CreateNewPackage();
                    if (_facade != null && Package != null)
                        Package = await _facade.AddPackageAsync(Package);
                }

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
            var vrstaPaketa = (cmbVrstaPaketa.SelectedItem?.ToString() ?? "More").Trim();
            var naziv = txtNaziv.Text.Trim();
            var cena = nudCena.Value;
            var destinacija = cmbDestinacija.Text;
            var prevoz = (cmbTipPrevoza.SelectedItem?.ToString() ?? "Autobus").Trim();
            var opis = txtOpis.Text.Trim();
            var brojDana = (int)nudBrojDana.Value;

            Package newPkg;

            switch (vrstaPaketa.ToLowerInvariant())
            {
                case "more":
                    newPkg = new AranzmanZaMore { VrstaSmestaja = "Hotel" };
                    break;
                case "planine":
                    newPkg = new AranzmanZaPlanine { VrstaSmestaja = "Hotel", DodatneAktivnosti = "Šetnja prirodom" };
                    break;
                case "ekskurzija":
                    newPkg = new Ekskurzija { Vodic = "Lokalni vodič", Trajanje = brojDana };
                    break;
                case "krstarenje":
                    newPkg = new Krstarenje
                    {
                        Brod = "Turistički brod",
                        Ruta = "Standardna ruta",
                        DatumPolaska = DateTime.Now.AddDays(30),
                        TipKabine = "Standardna kabina"
                    };
                    break;
                default:
                    newPkg = new AranzmanZaMore { VrstaSmestaja = "Hotel" };
                    break;
            }

            newPkg.Naziv = naziv;
            newPkg.Cena = cena;
            newPkg.VrstaPaketa = vrstaPaketa;
            newPkg.Opis = opis;
            newPkg.Destinacija = destinacija;
            newPkg.TipPrevoza = prevoz;
            newPkg.BrojDana = brojDana;
            newPkg.Aktivan = true;

            Package = newPkg;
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

            if (string.IsNullOrWhiteSpace(cmbDestinacija.Text) ||
                cmbDestinacija.SelectedItem is Destination selectedDest && selectedDest.Id == -1)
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
