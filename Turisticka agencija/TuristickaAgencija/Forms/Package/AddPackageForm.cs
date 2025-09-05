using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;          // AranzmanZaMore, AranzmanZaPlanine, Ekskurzija, Krstarenje
using TuristickaAgencija.Patterns;          // ConfigurationManager, DatabaseConnectionFactory
using TuristickaAgencija.DataAccess;        // Repozitorijumi
using TuristickaAgencija.Patterns.Facade;   // ITravelAgencyFacade, TravelAgencyFacade

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Forma za dodavanje/izmenu paketa; koristi Facade i ComboBox destinacija.
    /// </summary>
    public partial class AddPackageForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade _facade;

        public AddPackageForm(Package? package = null)
        {
            InitializeComponent();

            // ✅ Pravilno kreiranje Facade-a (prosleđuju se repozitorijumi koje već imaš)
            var config = ConfigurationManager.Instance;
            var db     = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);

            var destRepo = new DestinationRepository(db);
            var packRepo = new PackageRepository(db);
            var cliRepo  = new ClientRepository(db);
            var rezRepo  = new ReservationRepository(db);

            _facade = new TravelAgencyFacade(destRepo, packRepo, cliRepo, rezRepo);

            _isEditMode = package != null;
            Package     = package;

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

            // UX
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            cmbDestinacija.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrstaPaketa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipPrevoza.DropDownStyle  = ComboBoxStyle.DropDownList;

            if (cmbVrstaPaketa.Items.Count > 0) cmbVrstaPaketa.SelectedIndex = 0;
            if (cmbTipPrevoza.Items.Count > 0)  cmbTipPrevoza.SelectedIndex  = 0;
        }

        private void LoadDestinations()
        {
            try
            {
                var destinacije = (_facade.GetAllDestinations() ?? Enumerable.Empty<Destination>()).ToList();

                var defaultOption = new Destination { Id = -1, Naziv = "Izaberite destinaciju" };
                var all = new List<Destination> { defaultOption };
                all.AddRange(destinacije);

                cmbDestinacija.DataSource    = all;
                cmbDestinacija.DisplayMember = nameof(Destination.Naziv);
                cmbDestinacija.ValueMember   = nameof(Destination.Id);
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

            txtNaziv.Text                  = Package.Naziv;
            nudCena.Value                  = Package.Cena;
            cmbVrstaPaketa.SelectedItem    = Package.VrstaPaketa;
            txtOpis.Text                   = Package.Opis;
            cmbDestinacija.Text            = Package.Destinacija; // prikaz teksta i kad nije u listi
            cmbTipPrevoza.SelectedItem     = Package.TipPrevoza;
            nudBrojDana.Value              = Package.BrojDana;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isEditMode && Package != null)
                {
                    // update postojeće instance + snimi kroz Facade
                    Package.Naziv       = txtNaziv.Text.Trim();
                    Package.Cena        = nudCena.Value;
                    Package.VrstaPaketa = cmbVrstaPaketa.SelectedItem?.ToString() ?? string.Empty;
                    Package.Opis        = txtOpis.Text.Trim();
                    Package.Destinacija = GetSelectedDestinationNameOrEmpty();
                    Package.TipPrevoza  = cmbTipPrevoza.SelectedItem?.ToString() ?? string.Empty;
                    Package.BrojDana    = (int)nudBrojDana.Value;

                    _facade.UpdatePackage(Package);
                }
                else
                {
                    // ⚠️ NEMA new Package(); biramo konkretan tip na osnovu izbora
                    var novi = BuildConcretePackageFromUI();
                    Package  = _facade.AddPackage(novi); // vrati sa Id-jem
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

        private Package BuildConcretePackageFromUI()
        {
            var vrstaPaketa = (cmbVrstaPaketa.SelectedItem?.ToString() ?? "More").Trim();
            var naziv       = txtNaziv.Text.Trim();
            var cena        = nudCena.Value;
            var destinacija = GetSelectedDestinationNameOrEmpty();
            var prevoz      = (cmbTipPrevoza.SelectedItem?.ToString() ?? "Autobus").Trim();
            var opis        = txtOpis.Text.Trim();
            var brojDana    = (int)nudBrojDana.Value;

            Package p;
            switch (vrstaPaketa.ToLowerInvariant())
            {
                case "more":
                    p = new AranzmanZaMore
                    {
                        VrstaSmestaja = "Hotel"
                    };
                    break;

                case "planine":
                    p = new AranzmanZaPlanine
                    {
                        VrstaSmestaja    = "Hotel",
                        DodatneAktivnosti = "Šetnja prirodom"
                    };
                    break;

                case "ekskurzija":
                    p = new Ekskurzija
                    {
                        Vodic = "Lokalni vodič",
                        Trajanje = brojDana // ili nešto smisleno
                    };
                    break;

                case "krstarenje":
                    p = new Krstarenje
                    {
                        Brod       = "Turistički brod",
                        Ruta       = "Standardna ruta",
                        DatumPolaska = DateTime.Now.AddDays(30),
                        TipKabine  = "Standardna kabina"
                    };
                    break;

                default:
                    // ako imaš “standardni” tip, možeš koristiti AranzmanZaMore kao fallback
                    p = new AranzmanZaMore { VrstaSmestaja = "Hotel" };
                    break;
            }

            // zajednička polja
            p.Naziv        = naziv;
            p.Cena         = cena;
            p.VrstaPaketa  = vrstaPaketa;
            p.Opis         = opis;
            p.Destinacija  = destinacija;
            p.TipPrevoza   = prevoz;
            p.BrojDana     = brojDana;
            p.Aktivan      = true;

            return p;
        }

        private string GetSelectedDestinationNameOrEmpty()
        {
            if (cmbDestinacija.SelectedItem is Destination d && d.Id != -1)
                return d.Naziv;

            return (cmbDestinacija.Text ?? "").Trim();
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

            if (!(cmbDestinacija.SelectedItem is Destination sd) || sd.Id == -1)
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
