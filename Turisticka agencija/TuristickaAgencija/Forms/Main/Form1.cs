using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija;

public partial class MainForm : Form, INotificationObserver<Notification>
{
    private readonly ConfigurationManager _config;
    private readonly NotificationService _notificationService;
    private readonly ITravelAgencyFacade _facade;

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

        // Load initial UI state (bez diranja baze)
        LoadInitialData();
    }

    private void SetupEventHandlers()
    {
        tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;

        // Učitaj ClientForm u prvi tab na početku
        LoadClientFormInTab();
    }

    private void TabControl1_SelectedIndexChanged(object? sender, EventArgs e)
    {
        switch (tabControl1.SelectedIndex)
        {
            case 0: // Klijenti
                LoadClientFormInTab();
                break;
            case 1: // Paketi
                LoadPackageFormInTab();
                break;
            case 2: // Rezervacije
                LoadReservationFormInTab();
                break;
        }
    }

    private void LoadClientFormInTab()
    {
        try
        {
            tabPageClients.Controls.Clear();

            var clientForm = new ClientForm(_facade)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            tabPageClients.Controls.Add(clientForm);
            clientForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju forme za klijente: {ex.Message}",
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadPackageFormInTab()
    {
        try
        {
            tabPagePackages.Controls.Clear();

            var packageForm = new PackageForm(_facade)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            tabPagePackages.Controls.Add(packageForm);
            packageForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju forme za pakete: {ex.Message}",
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadReservationFormInTab()
    {
        try
        {
            tabPageReservations.Controls.Clear();

            var reservationForm = new ReservationForm(_facade)
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            tabPageReservations.Controls.Add(reservationForm);
            reservationForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju forme za rezervacije: {ex.Message}",
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadInitialData()
    {
        // Ovde ne pokrećemo nikakvu DB inicijalizaciju.
        // Program.cs je već proverio konekciju i napravio _facade.
        UpdateStatusBar("Aplikacija je spremna.");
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
        BeginInvoke(new Action(() =>
        {
            UpdateStatusBar($"{notification.Type}: {notification.Message}");
        }));
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _notificationService.Detach(this);
        base.OnFormClosed(e);
    }
}
