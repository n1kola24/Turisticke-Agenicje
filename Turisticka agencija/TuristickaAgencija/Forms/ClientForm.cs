using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;
using System.Diagnostics;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje klijentima
    /// </summary>
    public partial class ClientForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ClientRepository _clientRepository;
        private List<Client> _clients;

        private readonly ClientCommandManager _commandManager;

        public ClientForm()
        {
            Debug.WriteLine("🔍 ClientForm constructor called...");
            InitializeComponent();
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);
            _clients = new List<Client>();

            // Initialize database connection and repository
            var config = ConfigurationManager.Instance;
            var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _clientRepository = new ClientRepository(dbConnection);
            _commandManager = new ClientCommandManager(); // Initialize the command manager

            Debug.WriteLine("➡️ Calling InitializeForm...");
            InitializeForm();
            Debug.WriteLine("✅ InitializeForm completed.");
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje klijentima";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            Debug.WriteLine("ClientForm initialized.");

            UpdateUndoRedoButtons(); // Initialize button states
            LoadClients();
        }

        private async void LoadClients()
        {
            try
            {
                // Load clients from database
                Debug.WriteLine("Loading clients from database...");
                var clients = await _clientRepository.GetAllAsync();
                _clients = clients.ToList();

                RefreshClientList();
                
                UpdateStatusMessage($"Učitano je {_clients.Count} klijenata iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju klijenata iz baze: {ex.Message}",
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Fallback - prikaži praznu listu
                _clients = new List<Client>();
                RefreshClientList();
            }
        }

        private void RefreshClientList()
        {
            dataGridViewClients.DataSource = null;
            dataGridViewClients.DataSource = _clients;

            // Configure columns
            if (dataGridViewClients.Columns.Count > 0)
            {
                dataGridViewClients.Columns["Id"].HeaderText = "ID";
                dataGridViewClients.Columns["Ime"].HeaderText = "Ime";
                dataGridViewClients.Columns["Prezime"].HeaderText = "Prezime";
                dataGridViewClients.Columns["BrojPasosa"].HeaderText = "Broj pasoša";
                dataGridViewClients.Columns["DatumRodjenja"].HeaderText = "Datum rođenja";
                dataGridViewClients.Columns["Email"].HeaderText = "Email";
                dataGridViewClients.Columns["BrojTelefona"].HeaderText = "Telefon";

                // Hide navigation properties
                if (dataGridViewClients.Columns["Rezervacije"] != null)
                    dataGridViewClients.Columns["Rezervacije"].Visible = false;
                if (dataGridViewClients.Columns["DatumRegistracije"] != null)
                    dataGridViewClients.Columns["DatumRegistracije"].Visible = false;
            }
        }

        private async void btnAddClient_Click(object sender, EventArgs e)
        {
            Debug.WriteLine("🔍 btnAddClient_Click triggered...");
            using (var addForm = new AddClientForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    Debug.WriteLine("✅ AddClientForm returned OK.");
                    var newClient = addForm.Client;
                    if (newClient != null)
                    {
                        Debug.WriteLine($"📝 New Client: {newClient.Ime} {newClient.Prezime}");
                        try
                        {
                            Debug.WriteLine("➡️ Executing AddClientCommand...");
                            var addCommand = new AddClientCommand(_clientRepository, newClient);
                            Debug.WriteLine("➡️ Calling ExecuteCommandAsync...");
                            var success = await _commandManager.ExecuteCommandAsync(addCommand);

                            if (success)
                            {
                                _clients.Add(newClient);
                                RefreshClientList();
                                UpdateStatusMessage($"Klijent {newClient.Ime} {newClient.Prezime} je uspešno dodat.");
                                UpdateUndoRedoButtons();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri dodavanju klijenta: {ex.Message}",
                                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        Debug.WriteLine("⚠️ AddClientForm returned null Client.");
                    }
                }
            }
        }

        private async void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow?.DataBoundItem is Client selectedClient)
            {
                var originalClient = new Client
                {
                    Id = selectedClient.Id,
                    Ime = selectedClient.Ime,
                    Prezime = selectedClient.Prezime,
                    BrojPasosa = selectedClient.BrojPasosa,
                    DatumRodjenja = selectedClient.DatumRodjenja,
                    Email = selectedClient.Email,
                    BrojTelefona = selectedClient.BrojTelefona
                };

                using (var editForm = new AddClientForm(selectedClient))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var updatedClient = editForm.Client;
                        if (updatedClient != null)
                        {
                            try
                            {
                                var editCommand = new EditClientCommand(_clientRepository, originalClient, updatedClient);
                                var success = await _commandManager.ExecuteCommandAsync(editCommand);

                                if (success)
                                {
                                    LoadClients();
                                    UpdateStatusMessage($"Klijent {updatedClient.Ime} {updatedClient.Prezime} je uspešno ažuriran.");
                                    UpdateUndoRedoButtons();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Greška pri ažuriranju klijenta: {ex.Message}",
                                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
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
                    $"Da li ste sigurni da želite da obrišete klijenta {selectedClient.Ime} {selectedClient.Prezime}?",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var deleteCommand = new DeleteClientCommand(_clientRepository, selectedClient);
                        var success = await _commandManager.ExecuteCommandAsync(deleteCommand);

                        if (success)
                        {
                            _clients.Remove(selectedClient);
                            RefreshClientList();
                            UpdateStatusMessage($"Klijent {selectedClient.Ime} {selectedClient.Prezime} je uspešno obrisan.");
                            UpdateUndoRedoButtons();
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
            }
            else
            {
                try
                {
                    // Koristi database search ako je search text dovoljno dugačak
                    if (searchText.Length >= 2)
                    {
                        var searchResults = await _clientRepository.SearchAsync(searchText);
                        dataGridViewClients.DataSource = searchResults.ToList();
                        UpdateStatusMessage($"Pronađeno {searchResults.Count()} klijenata za pretragu '{searchText}'.");
                    }
                    else
                    {
                        // Za kratke search termine koristi lokalnu pretragu
                        var filteredClients = _clients.Where(c =>
                            c.Ime.ToLower().Contains(searchText.ToLower()) ||
                            c.Prezime.ToLower().Contains(searchText.ToLower()) ||
                            c.BrojPasosa.ToLower().Contains(searchText.ToLower()) ||
                            c.Email.ToLower().Contains(searchText.ToLower())
                        ).ToList();

                        dataGridViewClients.DataSource = filteredClients;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during search: {ex.Message}");
                    // Fallback na lokalnu pretragu
                    RefreshClientList();
                }
            }
        }

        public void Update(Notification notification)
        {
            // Handle notifications from Observer pattern
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Notification>(Update), notification);
                return;
            }

            // Process notifications related to clients
            switch (notification.Type)
            {
                case NotificationType.ClientAdded:
                case NotificationType.ClientUpdated:
                case NotificationType.ClientDeleted:
                    // Refresh if needed
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            // Pošalji poruku kroz notification sistem
            Console.WriteLine($"ClientForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }

        private void UpdateUndoRedoButtons()
        {
            if (btnUndo != null && btnRedo != null)
            {
                btnUndo.Enabled = _commandManager.CanUndo;
                btnRedo.Enabled = _commandManager.CanRedo;

                btnUndo.Text = _commandManager.CanUndo ? $"↩️ Undo ({_commandManager.ExecutedCommandsCount})" : "↩️ Undo";
                btnRedo.Text = _commandManager.CanRedo ? $"↪️ Redo ({_commandManager.UndoneCommandsCount})" : "↪️ Redo";
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            try
            {
                var success = await _commandManager.UndoAsync();
                if (success)
                {
                    LoadClients(); // Refresh client list
                    UpdateStatusMessage("Poslednja akcija je poništena.");
                }
                else
                {
                    UpdateStatusMessage("Nema akcija za poništavanje.");
                }

                UpdateUndoRedoButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri poništavanju akcije: {ex.Message}",
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRedo_Click(object sender, EventArgs e)
        {
            try
            {
                var success = await _commandManager.RedoAsync();
                if (success)
                {
                    LoadClients(); // Refresh client list
                    UpdateStatusMessage("Akcija je ponovljena.");
                }
                else
                {
                    UpdateStatusMessage("Nema akcija za ponavljanje.");
                }

                UpdateUndoRedoButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri ponavljanju akcije: {ex.Message}",
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
