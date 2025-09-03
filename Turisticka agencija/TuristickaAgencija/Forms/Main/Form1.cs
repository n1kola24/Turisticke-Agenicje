using TuristickaAgencija.Forms;
using TuristickaAgencija.Patterns;

namespace TuristickaAgencija;

public partial class MainForm : Form, INotificationObserver<Notification>
{
    private readonly ConfigurationManager _config;
    private readonly NotificationService _notificationService;

    public MainForm()
    {
        InitializeComponent();
        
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
    }

    private void SetupEventHandlers()
    {
        // Tab control event handlers
        tabControl1.SelectedIndexChanged += TabControl1_SelectedIndexChanged;
        
        // Učitaj ClientForm u prvi tab na početku
        LoadClientFormInTab();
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

    private void LoadClientFormInTab()
    {
        try
        {
            // Očisti tab pre dodavanja nove forme
            tabPageClients.Controls.Clear();
            
            var clientForm = new ClientForm();
            clientForm.TopLevel = false;
            clientForm.FormBorderStyle = FormBorderStyle.None;
            clientForm.Dock = DockStyle.Fill;
            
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
            // Očisti tab pre dodavanja nove forme
            tabPagePackages.Controls.Clear();
            
            var packageForm = new PackageForm();
            packageForm.TopLevel = false;
            packageForm.FormBorderStyle = FormBorderStyle.None;
            packageForm.Dock = DockStyle.Fill;
            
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
            // Očisti tab pre dodavanja nove forme
            tabPageReservations.Controls.Clear();
            
            var reservationForm = new ReservationForm();
            reservationForm.TopLevel = false;
            reservationForm.FormBorderStyle = FormBorderStyle.None;
            reservationForm.Dock = DockStyle.Fill;
            
            tabPageReservations.Controls.Add(reservationForm);
            reservationForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri učitavanju forme za rezervacije: {ex.Message}", 
                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }



    private async void LoadInitialData()
    {
        try
        {
            UpdateStatusBar("Inicijalizacija baze podataka...");
            
            // Inicijalizuj bazu podataka
            await DataAccess.DatabaseInitializer.InitializeDatabaseAsync();
            
            UpdateStatusBar("Aplikacija je pokrenuta uspešno");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Greška pri inicijalizaciji aplikacije: {ex.Message}", 
                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            UpdateStatusBar("Greška pri pokretanju aplikacije");
        }
    }

    private void UpdateStatusBar(string message)
    {
        if (toolStripStatusLabel1 != null)
        {
            toolStripStatusLabel1.Text = message;
        }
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
        // Unsubscribe from notifications
        _notificationService.Detach(this);
        base.OnFormClosed(e);
    }
}
