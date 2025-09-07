using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns.Decorator;
using TuristickaAgencija.UI;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Forms
{
    public partial class AddPackageForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Package? Package { get; private set; }

        //private readonly ITravelAgencyFacade _facade;
        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade? _facade;                 // Koristi se za učitavanje destinacija

        // 1) Stari ctor (kompatibilnost) – koristi repo
        public AddPackageForm(Package? package = null)
        {
            InitializeComponent();

            var config = ConfigurationManager.Instance;
            var dbConnectionWrapper = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _facade = new TravelAgencyFacade(dbConnectionWrapper);

            _isEditMode = package != null;
            Package = package;

            InitializeForm();
            LoadDestinations();

            if (_isEditMode && Package != null)
                LoadPackageData();
            }

        // 2) Novi ctor – koristi facade (za učitavanje destinacija)
        public AddPackageForm(ITravelAgencyFacade facade, Package? package = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = package != null;
            Package = package;

            InitializeForm();
            ApplyTheme();
            ArrangeLayout();

            this.Resize += (_, __) => ArrangeLayout();

            // dark/light iz tvog ThemeManager-a
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            LoadDestinations();

            if (_isEditMode && Package != null)
                LoadPackageData();
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni paket" : "Dodaj paket";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(560, 520);
            Padding = new Padding(12);

            // UX
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            // defaulti
            if (cmbVrstaPaketa.Items.Count == 0)
                cmbVrstaPaketa.Items.AddRange(new object[] { "More", "Planine", "Ekskurzija", "Krstarenje" });
            if (cmbVrstaPaketa.SelectedIndex < 0) cmbVrstaPaketa.SelectedIndex = 0;

            if (cmbTipPrevoza.Items.Count == 0)
                cmbTipPrevoza.Items.AddRange(new object[] { "Autobus", "Avion", "Brod", "Vlastiti prevoz" });
            if (cmbTipPrevoza.SelectedIndex < 0) cmbTipPrevoza.SelectedIndex = 0;

            nudCena.Minimum = 0;
            nudCena.Maximum = 100_000_000;
            nudCena.DecimalPlaces = 2;

            nudBrojDana.Minimum = 1;
            nudBrojDana.Maximum = 365;
        }

        private void ApplyTheme()
        {
            // osnovna paleta
            ImiTheme.Apply(this);

            // header
            headerPanel.BackColor = ImiTheme.Primary;
            lblHeader.ForeColor = Color.White;
            lblHeader.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            // footer
            footerPanel.BackColor = ImiTheme.SurfaceSubtle;

            // labels
            ImiTheme.Highlight(lblNaziv);
            ImiTheme.Highlight(lblCena);
            ImiTheme.Highlight(lblVrstaPaketa);
            ImiTheme.Highlight(lblOpis);
            ImiTheme.Highlight(lblDestinacija);
            ImiTheme.Highlight(lblTipPrevoza);
            ImiTheme.Highlight(lblBrojDana);

            // inputs (ako si dodao ImiTheme.Input/InputDropDown kao što smo ranije dogovorili)
            try
            {
                ImiTheme.Input(txtNaziv);
                ImiTheme.Input(txtOpis);
                ImiTheme.Input(nudCena);
                ImiTheme.Input(nudBrojDana);
                ImiTheme.InputDropDown(cmbVrstaPaketa);
                ImiTheme.InputDropDown(cmbDestinacija);
                ImiTheme.InputDropDown(cmbTipPrevoza);
            }
            catch { /* ako nema helpera u ImiTheme, preskoči */ }

            // buttons
            ImiTheme.StylePrimary(btnSave);
            ImiTheme.StyleSecondary(btnCancel);
        }

        private void ArrangeLayout()
        {
            int mx = 16;
            int my = headerPanel.Bottom + 16;
            int gap = 10;
            int colW = (ClientSize.Width - mx - mx - gap) / 2;
            int lineH = 26;

            // left column
            lblNaziv.Location = new Point(mx, my);
            txtNaziv.Location = new Point(mx, lblNaziv.Bottom + 4);
            txtNaziv.Width = colW;
            txtNaziv.Height = lineH;

            lblCena.Location = new Point(mx, txtNaziv.Bottom + 10);
            nudCena.Location = new Point(mx, lblCena.Bottom + 4);
            nudCena.Width = 140;

            lblVrstaPaketa.Location = new Point(mx, nudCena.Bottom + 10);
            cmbVrstaPaketa.Location = new Point(mx, lblVrstaPaketa.Bottom + 4);
            cmbVrstaPaketa.Width = colW;

            lblOpis.Location = new Point(mx, cmbVrstaPaketa.Bottom + 10);
            txtOpis.Location = new Point(mx, lblOpis.Bottom + 4);
            txtOpis.Width = colW;
            txtOpis.Height = 90;

            // right column
            int rx = mx + colW + gap;

            lblDestinacija.Location = new Point(rx, my);
            cmbDestinacija.Location = new Point(rx, lblDestinacija.Bottom + 4);
            cmbDestinacija.Width = colW;
            cmbDestinacija.Height = lineH;

            lblTipPrevoza.Location = new Point(rx, cmbDestinacija.Bottom + 10);
            cmbTipPrevoza.Location = new Point(rx, lblTipPrevoza.Bottom + 4);
            cmbTipPrevoza.Width = colW;
            cmbTipPrevoza.Height = lineH;

            lblBrojDana.Location = new Point(rx, cmbTipPrevoza.Bottom + 10);
            nudBrojDana.Location = new Point(rx, lblBrojDana.Bottom + 4);
            nudBrojDana.Width = 120;

            // footer sa dugmadima
            footerPanel.Dock = DockStyle.Bottom;
            int btnW = 120;
            int btnH = 36;
            btnCancel.Size = new Size(btnW, btnH);
            btnSave.Size = new Size(btnW, btnH);
            btnCancel.Location = new Point(footerPanel.Width - mx - btnW, 12);
            btnSave.Location   = new Point(btnCancel.Left - 10 - btnW, 12);
            btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnSave.Anchor   = AnchorStyles.Right | AnchorStyles.Top;

            footerPanel.Resize -= FooterResizeSync;
            footerPanel.Resize += FooterResizeSync;
        }

        private void FooterResizeSync(object? sender, EventArgs e)
        {
            int mx = 16;
            int btnW = btnSave.Width;
            btnCancel.Left = footerPanel.Width - mx - btnCancel.Width;
            btnSave.Left   = btnCancel.Left - 10 - btnW;
        }

        private async void LoadDestinations()
        {
            try
            {
                var destinacije = await _facade.GetAllDestinationsAsync();
                var list = destinacije.ToList();

                // default "placeholder"
                list.Insert(0, new Destination { Id = -1, Naziv = "Izaberite destinaciju" });

                cmbDestinacija.DataSource = list;
                cmbDestinacija.DisplayMember = nameof(Destination.Naziv);
                cmbDestinacija.ValueMember = nameof(Destination.Id);
                cmbDestinacija.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju destinacija: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                cmbDestinacija.DataSource = new List<Destination>
                {
                    new Destination{ Id = -1, Naziv = "Nema podataka" }
                };
            }
        }

        private void LoadPackageData()
        {
            if (Package == null) return;

            txtNaziv.Text = Package.Naziv;
            nudCena.Value = Package.Cena;
            cmbVrstaPaketa.Text = Package.VrstaPaketa ?? "More";
            txtOpis.Text = Package.Opis ?? string.Empty;
            cmbDestinacija.Text = Package.Destinacija ?? string.Empty;
            cmbTipPrevoza.Text = Package.TipPrevoza ?? "Autobus";
            nudBrojDana.Value = Math.Max(1, Package.BrojDana);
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


        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
                errors.Add("Naziv paketa je obavezan.");

            if (nudCena.Value <= 0)
                errors.Add("Cena mora biti pozitivna.");

            if (cmbDestinacija.SelectedItem is Destination d && d.Id == -1)
                errors.Add("Izaberite destinaciju.");

            if (cmbVrstaPaketa.SelectedItem == null)
                errors.Add("Vrsta paketa je obavezna.");

            if (cmbTipPrevoza.SelectedItem == null)
                errors.Add("Tip prevoza je obavezan.");

            if (nudBrojDana.Value <= 0)
                errors.Add("Broj dana mora biti pozitivan.");

            return errors.Count == 0;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                MessageBox.Show("Molimo ispravite sva polja.", "Validacija",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_isEditMode && Package != null)
                {
                    // UPDATE
                    Package.Naziv       = txtNaziv.Text.Trim();
                    Package.Cena        = nudCena.Value;
                    Package.VrstaPaketa = cmbVrstaPaketa.Text.Trim();
                    Package.Opis        = txtOpis.Text.Trim();
                    Package.Destinacija = cmbDestinacija.Text.Trim();
                    Package.TipPrevoza  = cmbTipPrevoza.Text.Trim();
                    Package.BrojDana    = (int)nudBrojDana.Value;

                    Package = await _facade.UpdatePackageAsync(Package);
                }
                else
                {
                    // CREATE → uzmi prvi konkretni izvedeni tip iz assembly-ja
                    var p = CreateConcretePackageInstance();

                    p.Naziv        = txtNaziv.Text.Trim();
                    p.Cena         = nudCena.Value;
                    p.VrstaPaketa  = cmbVrstaPaketa.Text.Trim();
                    p.Opis         = txtOpis.Text.Trim();
                    p.Destinacija  = cmbDestinacija.Text.Trim();
                    p.TipPrevoza   = cmbTipPrevoza.Text.Trim();
                    p.BrojDana     = (int)nudBrojDana.Value;

                    try { p.Aktivan = true; } catch { /* ako nema svojstvo, ignore */ }

                    p = await _facade.AddPackageAsync(p);
                    Package = p;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju paketa: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static Package CreateConcretePackageInstance()
        {
            var baseType = typeof(Package);

            var concrete = baseType.Assembly
                .GetTypes()
                .FirstOrDefault(t =>
                    baseType.IsAssignableFrom(t) &&
                    !t.IsAbstract &&
                    t.GetConstructor(Type.EmptyTypes) != null);

            if (concrete == null)
                throw new InvalidOperationException(
                    "Nije pronađen konkretan tip izveden iz Package (sa podrazumevanim konstruktorom).");

            return (Package)Activator.CreateInstance(concrete)!;
        }
    }
}
