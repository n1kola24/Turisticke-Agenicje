using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;              // NotificationService, INotificationObserver
using TuristickaAgencija.Patterns.Facade;       // ITravelAgencyFacade

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje klijentima (kroz Facade sloj)
    /// </summary>
    public partial class ClientForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;   // ⬅️ umesto repozitorijuma
        private List<Client> _clients;

        // ⬇️ Sada prima Facade iz composition root-a / roditeljske forme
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

            // Učitaj podatke
            _ = LoadClientsAsync();
        }

        private async Task LoadClientsAsync()
        {
            try
            {
                // Preko facade (izbegni blokiranje UI-a)
                var clients = await Task.Run(() =>
                    (_facade.GetAllClients() ?? Enumerable.Empty<Client>()).ToList());

                _clients = clients;
                RefreshClientList();

                UpdateStatusMessage($"Učitano je {_clients.Count} klijenata iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju klijenata: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _clients = new List<Client>();
                RefreshClientList();
            }
        }

        private void RefreshClientList()
        {
            dataGridViewClients.DataSource = null;
            dataGridViewClients.DataSource = _clients;

            // Kolone
            if (dataGridViewClients.Columns.Count > 0)
            {
                if (dataGridViewClients.Columns["Id"] != null)
                    dataGridViewClients.Columns["Id"].HeaderText = "ID";
                if (dataGridViewClients.Columns["Ime"] != null)
                    dataGridViewClients.Columns["Ime"].HeaderText = "Ime";
                if (dataGridViewClients.Columns["Prezime"] != null)
                    dataGridViewClients.Columns["Prezime"].HeaderText = "Prezime";
                if (dataGridViewClients.Columns["BrojPasosa"] != null)
                    dataGridViewClients.Columns["BrojPasosa"].HeaderText = "Broj pasoša";
                if (dataGridViewClients.Columns["DatumRodjenja"] != null)
                    dataGridViewClients.Columns["DatumRodjenja"].HeaderText = "Datum rođenja";
                if (dataGridViewClients.Columns["Email"] != null)
                    dataGridViewClients.Columns["Email"].HeaderText = "Email";
                if (dataGridViewClients.Columns["BrojTelefona"] != null)
                    dataGridViewClients.Columns["BrojTelefona"].HeaderText = "Telefon";

                // Sakrij navigacije/tehnička polja
                if (dataGridViewClients.Columns["Rezervacije"] != null)
                    dataGridViewClients.Columns["Rezervacije"].Visible = false;
                if (dataGridViewClients.Columns["DatumRegistracije"] != null)
                    dataGridViewClients.Columns["DatumRegistracije"].Visible = false;
            }
        }

        private async void btnAddClient_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddClientForm(_facade)) // ⬅️ prosledi facade
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    var newClient = addForm.Client;
                    if (newClient != null)
                    {
                        try
                        {
                            // Sačuvaj kroz facade
                            var savedClient = await Task.Run(() => _facade.AddClient(newClient));
                            _clients.Add(savedClient);
                            RefreshClientList();

                            _notificationService.SendNotification(
                                NotificationType.ClientAdded,
                                $"Novi klijent {savedClient.Ime} {savedClient.Prezime} je dodat u bazu.",
                                savedClient);

                            UpdateStatusMessage($"Klijent {savedClient.Ime} {savedClient.Prezime} je uspešno dodat.");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri čuvanju klijenta: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private async void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                using (var editForm = new AddClientForm(_facade, selectedClient)) // ⬅️ facade + entitet
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            await Task.Run(() => _facade.UpdateClient(selectedClient));

                            // Reload liste (da osveži binding i eventualne kolone)
                            await LoadClientsAsync();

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
                        await Task.Run(() => _facade.DeleteClient(selectedClient.Id));
                        _clients.Remove(selectedClient);
                        RefreshClientList();

                        _notificationService.SendNotification(
                            NotificationType.ClientDeleted,
                            $"Klijent {selectedClient.Ime} {selectedClient.Prezime} je obrisan iz baze.",
                            selectedClient);

                        UpdateStatusMessage($"Klijent {selectedClient.Ime} {selectedClient.Prezime} je uspešno obrisan.");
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
                    // Server-side pretraga preko facade (ako je podržano u implementaciji)
                    var searchResults = await Task.Run(() =>
                        (_facade.GetAllClients(searchText) ?? Enumerable.Empty<Client>()).ToList());

                    dataGridViewClients.DataSource = searchResults;
                    UpdateStatusMessage($"Pronađeno {searchResults.Count} klijenata za '{searchText}'.");
                }
                else
                {
                    // Lokalni filter za kratke termine
                    var filtered = _clients.Where(c =>
                        (c.Ime ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.Prezime ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.BrojPasosa ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (c.Email ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    ).ToList();

                    dataGridViewClients.DataSource = filtered;
                }
            }
            catch (Exception)
            {
                // Fallback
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
                    // Opcionalno automatski osveži listu
                    _ = LoadClientsAsync();
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            // Trenutno ispis u konzolu; možeš da vežeš status bar ako ga imaš
            Console.WriteLine($"ClientForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
