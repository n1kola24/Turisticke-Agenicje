using System;
using System.Windows.Forms;
using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade; // ⬅️ facade

namespace TuristickaAgencija
{
    public partial class MainForm : Form, INotificationObserver<Notification>
    {
        private readonly ConfigurationManager _config;
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade; // ⬅️ app-level facade

        // ⬇️ Sada MainForm PRIMA facade iz Program.cs
        public MainForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _config = ConfigurationManager.Instance;
            _notificationService = NotificationService.Instance;

            // Subscribe to notifications
            _notificationService.Attach(this);

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Set form title from config
            this.Text = $"{_config.AgencyName} - Glavna forma";

            // Center the form
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // Setup event handlers
            SetupEventHandlers();

            // Load initial data
            LoadInitialData();

            // Učitaj ClientForm u prvi tab na početku
            LoadClientFormInTab();
        }

        private void SetupEventHandlers()
        {
            // Tab control event handlers
            tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        }

        private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (tabControl1.SelectedIndex)
            {
                case 0: // Klijenti tab
                    LoadClientFormInTab();
                    break;
                case 1: // Paketi tab
                    LoadPackageFormInTab();
                    break;
                case 2: // Rezervacije tab
                    LoadReservationFormInTab();
                    break;
            }
        }

        private void EmbedChildForm(TabPage host, Form child)
        {
            // Očisti tab pre dodavanja nove forme i pravilno embed-uj
            host.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            host.Controls.Add(child);
            child.Show();
        }

        private void LoadClientFormInTab()
        {
            try
            {
                // ⬅️ prosledi facade
                var clientForm = new ClientForm(_facade);
                EmbedChildForm(tabPageClients, clientForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri učitavanju forme za klijente: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPackageFormInTab()
        {
            try
            {
                // ⬅️ pretpostavka: PackageForm refaktorisana da prima ITravelAgencyFacade
                var packageForm = new PackageForm(_facade);
                EmbedChildForm(tabPagePackages, packageForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri učitavanju forme za pakete: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReservationFormInTab()
        {
            try
            {
                // ⬅️ pretpostavka: ReservationForm refaktorisana da prima ITravelAgencyFacade
                var reservationForm = new ReservationForm(_facade);
                EmbedChildForm(tabPageReservations, reservationForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri učitavanju forme za rezervacije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadInitialData()
        {
            try
            {
                UpdateStatusBar("Inicijalizacija baze podataka...");

                // Ako imaš initializer – može ostati ovde.
                await DataAccess.DatabaseInitializer.InitializeDatabaseAsync();

                UpdateStatusBar("Aplikacija je pokrenuta uspešno");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Greška pri inicijalizaciji aplikacije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusBar("Greška pri pokretanju aplikacije");
            }
        }

        private void UpdateStatusBar(string message)
        {
            if (toolStripStatusLabel1 != null)
                toolStripStatusLabel1.Text = message;

            Console.WriteLine($"Status: {message}");
        }

        public void Update(Notification notification)
        {
            // Handle notifications from Observer pattern
            if (IsHandleCreated)
            {
                BeginInvoke(new Action(() =>
                {
                    UpdateStatusBar($"{notification.Type}: {notification.Message}");
                }));
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Unsubscribe from notifications
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
