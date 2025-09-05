using System;
using System.ComponentModel;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns;      // ConfigurationManager, DatabaseConnectionFactory
using TuristickaAgencija.DataAccess;    // Repositories

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu destinacije (preko ITravelAgencyFacade)
    /// </summary>
    public partial class AddDestinationForm : Form
    {
        private readonly ITravelAgencyFacade _facade;

        // ✳️ Preimenovano da se ne sudara sa drugim partial delom:
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Destination? DestinationModel { get; private set; }

        private readonly bool _isEditMode;

        /// <summary>
        /// Kompatibilni parameterless ctor – sam sastavlja facade iz configa.
        /// Ostavljen da ne moraš odmah da menjaš sve postojeće pozive new AddDestinationForm().
        /// </summary>
        public AddDestinationForm()
            : this(CreateDefaultFacade(), null)
        {
        }

        /// <summary>
        /// Glavni ctor sa injekcijom facade i opciono postojeće destinacije.
        /// </summary>
        public AddDestinationForm(ITravelAgencyFacade facade, Destination? destination = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));

            _isEditMode = destination != null;
            DestinationModel = destination;

            InitializeForm();

            if (_isEditMode && DestinationModel != null)
                LoadDestinationData();
        }

        private static ITravelAgencyFacade CreateDefaultFacade()
        {
            var cfg = ConfigurationManager.Instance;
            var db  = DatabaseConnectionFactory.CreateConnection(cfg.ConnectionString);

            var destRepo = new DestinationRepository(db);
            var packRepo = new PackageRepository(db);
            var clientRepo = new ClientRepository(db);
            var resRepo = new ReservationRepository(db);

            return new TravelAgencyFacade(destRepo, packRepo, clientRepo, resRepo);
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni destinaciju" : "Dodaj destinaciju";

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            // UX: Enter = Save, Esc = Cancel
            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void LoadDestinationData()
        {
            if (DestinationModel == null) return;

            txtNaziv.Text = DestinationModel.Naziv;
            txtZemlja.Text = DestinationModel.Zemlja;
            txtRegion.Text = DestinationModel.Region ?? string.Empty;
            txtOpis.Text   = DestinationModel.Opis   ?? string.Empty;
            chkPopularna.Checked = DestinationModel.Popularna;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            // Osnovna validacija
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) || string.IsNullOrWhiteSpace(txtZemlja.Text))
            {
                MessageBox.Show("Naziv i zemlja su obavezni!", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var naziv     = txtNaziv.Text.Trim();
                var zemlja    = txtZemlja.Text.Trim();
                var regionStr = (txtRegion.Text ?? string.Empty).Trim(); // bez null
                var opisStr   = (txtOpis.Text   ?? string.Empty).Trim(); // bez null
                var popularna = chkPopularna.Checked;

                if (_isEditMode && DestinationModel != null)
                {
                    // Update postojeće destinacije
                    DestinationModel.Naziv     = naziv;
                    DestinationModel.Zemlja    = zemlja;
                    DestinationModel.Region    = regionStr;  // nema null -> nema CS8601
                    DestinationModel.Opis      = opisStr;    // nema null -> nema CS8601
                    DestinationModel.Popularna = popularna;

                    _facade.UpdateDestination(DestinationModel); // Facade poziv
                }
                else
                {
                    // Kreiraj novu i sačuvaj preko facade
                    var nova = new Destination
                    {
                        Naziv     = naziv,
                        Zemlja    = zemlja,
                        Region    = regionStr,
                        Opis      = opisStr,
                        Popularna = popularna
                    };

                    DestinationModel = _facade.AddDestination(nova); // vrati sa Id-jem
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju destinacije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
