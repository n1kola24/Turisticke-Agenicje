using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje klijentima (preko ITravelAgencyFacade)
    /// </summary>
    public partial class ClientForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;
        private List<Client> _clients;

        public ClientForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);

            _clients = new List<Client>();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje klijentima";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            LoadClients();
        }

        private async void LoadClients()
        {
            try
            {
                var clients = await _facade.GetAllClientsAsync();
                _clients = clients.ToList();

                RefreshClientList();
                UpdateStatusMessage($"Učitano je {_clients.Count} klijenata iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju klijenata iz baze: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _clients = new List<Client>();
                RefreshClientList();
            }
        }

        private void RefreshClientList()
        {
            dataGridViewClients.DataSource = null;
            dataGridViewClients.DataSource = _clients;

            if (dataGridViewClients.Columns.Count > 0)
            {
                dataGridViewClients.Columns["Id"].HeaderText = "ID";
                dataGridViewClients.Columns["Ime"].HeaderText = "Ime";
                dataGridViewClients.Columns["Prezime"].HeaderText = "Prezime";
                dataGridViewClients.Columns["BrojPasosa"].HeaderText = "Broj pasoša";
                dataGridViewClients.Columns["DatumRodjenja"].HeaderText = "Datum rođenja";
                dataGridViewClients.Columns["Email"].HeaderText = "Email";
                dataGridViewClients.Columns["BrojTelefona"].HeaderText = "Telefon";

                if (dataGridViewClients.Columns["Rezervacije"] != null)
                    dataGridViewClients.Columns["Rezervacije"].Visible = false;
                if (dataGridViewClients.Columns["DatumRegistracije"] != null)
                    dataGridViewClients.Columns["DatumRegistracije"].Visible = false;
            }
        }

        private async void btnAddClient_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddClientForm(_facade))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // AddClientForm je već snimio kroz _facade; osveži listu iz baze
                        LoadClients();

                        var savedClient = addForm.Client;
                        if (savedClient != null)
                        {
                            _notificationService.SendNotification(
                                NotificationType.ClientAdded,
                                $"Novi klijent {savedClient.Ime} {savedClient.Prezime} je dodat u bazu.",
                                savedClient);

                            UpdateStatusMessage($"Klijent {savedClient.Ime} {savedClient.Prezime} je uspešno dodat.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri čuvanju klijenta: {ex.Message}",
                                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                using (var editForm = new AddClientForm(_facade, selectedClient))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            // Edit forma je već pozvala _facade.UpdateClientAsync; samo osveži
                            LoadClients();

                            _notificationService.SendNotification(
                                NotificationType.ClientUpdated,
                                $"Klijent {selectedClient.Ime} {selectedClient.Prezime} je ažuriran u bazi.",
                                selectedClient);

                            UpdateStatusMessage($"Klijent {selectedClient.Ime} {selectedClient.Prezime} je uspešno ažuriran.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri ažuriranju klijenta: {ex.Message}",
                                            "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete klijenta za izmenu.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete klijenta {selectedClient.Ime} {selectedClient.Prezime}?\n\nOva akcija je nepovratna!",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var success = await _facade.DeleteClientAsync(selectedClient.Id);

                        if (success)
                        {
                            // izbaci iz lokalne liste i osveži grid
                            _clients.Remove(selectedClient);
                            RefreshClientList();

                            _notificationService.SendNotification(
                                NotificationType.ClientDeleted,
                                $"Klijent {selectedClient.Ime} {selectedClient.Prezime} je obrisan iz baze.",
                                selectedClient);

                            UpdateStatusMessage($"Klijent {selectedClient.Ime} {selectedClient.Prezime} je uspešno obrisan.");
                        }
                        else
                        {
                            MessageBox.Show("Klijent nije mogao biti obrisan iz baze podataka.",
                                            "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri brisanju klijenta: {ex.Message}",
                                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete klijenta za brisanje.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshClientList();
                return;
            }

            try
            {
                if (searchText.Length >= 2)
                {
                    var searchResults = await _facade.SearchClientsAsync(searchText);
                    dataGridViewClients.DataSource = searchResults.ToList();
                    UpdateStatusMessage($"Pronađeno {searchResults.Count()} klijenata za pretragu '{searchText}'.");
                }
                else
                {
                    var filtered = _clients.Where(c =>
                        (c.Ime ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.Prezime ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.BrojPasosa ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.Email ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    ).ToList();

                    dataGridViewClients.DataSource = filtered;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during search: {ex.Message}");
                RefreshClientList();
            }
        }

        public void Update(Notification notification)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Notification>(Update), notification);
                return;
            }

            switch (notification.Type)
            {
                case NotificationType.ClientAdded:
                case NotificationType.ClientUpdated:
                case NotificationType.ClientDeleted:
                    // Ako je potrebno, možeš ovde pozvati LoadClients();
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"ClientForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
