using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    public partial class ClientForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;
        private List<Client> _clients;
        private readonly ClientCommandManager _commandManager = new ClientCommandManager();

        public ClientForm(ITravelAgencyFacade facade)
        {
            Debug.WriteLine("🔍 ClientForm constructor called...");
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);

            _clients = new List<Client>();
            InitializeForm();
            Debug.WriteLine("✅ InitializeForm completed.");
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje klijentima";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            LoadClients();
            UpdateUndoRedoButtons(); // ensure buttons reflect initial state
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
            dgvClients.DataSource = null;
            dgvClients.DataSource = _clients;

            if (dgvClients.Columns.Count > 0)
            {
                dgvClients.Columns["Id"].HeaderText = "ID";
                dgvClients.Columns["Ime"].HeaderText = "Ime";
                dgvClients.Columns["Prezime"].HeaderText = "Prezime";
                dgvClients.Columns["BrojPasosa"].HeaderText = "Broj pasoša";
                dgvClients.Columns["DatumRodjenja"].HeaderText = "Datum rođenja";
                dgvClients.Columns["Email"].HeaderText = "Email";
                dgvClients.Columns["BrojTelefona"].HeaderText = "Telefon";

                if (dgvClients.Columns["Rezervacije"] != null)
                    dgvClients.Columns["Rezervacije"].Visible = false;
                if (dgvClients.Columns["DatumRegistracije"] != null)
                    dgvClients.Columns["DatumRegistracije"].Visible = false;
            }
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
            var ok = await _commandManager.UndoAsync();
            if (ok) LoadClients();
            UpdateUndoRedoButtons();
        }

        private async void btnRedo_Click(object sender, EventArgs e)
        {
            var ok = await _commandManager.RedoAsync();
            if (ok) LoadClients();
            UpdateUndoRedoButtons();
        }

        private async void btnAddClient_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddClientForm(_facade))
            {
                if (addForm.ShowDialog() == DialogResult.OK && addForm.Client != null)
                {
                    var cmd = new AddClientFacadeCommand(_facade, addForm.Client);
                    var ok = await _commandManager.ExecuteCommandAsync(cmd);
                    if (ok) LoadClients();
                    UpdateUndoRedoButtons();
                }
            }
        }

        private async void btnEditClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client selected)
            {
                var original = new Client
                {
                    Id = selected.Id,
                    Ime = selected.Ime,
                    Prezime = selected.Prezime,
                    BrojPasosa = selected.BrojPasosa,
                    DatumRodjenja = selected.DatumRodjenja,
                    Email = selected.Email,
                    BrojTelefona = selected.BrojTelefona
                };

                using (var editForm = new AddClientForm(_facade, selected))
                {
                    if (editForm.ShowDialog() == DialogResult.OK && editForm.Client != null)
                    {
                        var cmd = new EditClientFacadeCommand(_facade, original, editForm.Client);
                        var ok = await _commandManager.ExecuteCommandAsync(cmd);
                        if (ok) LoadClients();
                        UpdateUndoRedoButtons();
                    }
                }
            }
        }

        private async void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is Client selected)
            {
                try
                {
                    var cmd = new DeleteClientFacadeCommand(_facade, selected);
                    var ok = await _commandManager.ExecuteCommandAsync(cmd);
                    if (ok)
                    {
                        _clients.Remove(selected);
                        RefreshClientList();
                    }
                }
                catch (InvalidOperationException ex)
                {
                    // Business rule (npr. aktivne rezervacije) – prikaži upozorenje
                    MessageBox.Show(ex.Message, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    // Ostale greške
                    MessageBox.Show($"Greška pri brisanju klijenta: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    UpdateUndoRedoButtons();
                }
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
                    dgvClients.DataSource = searchResults.ToList();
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

                    dgvClients.DataSource = filtered;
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
                    break;
            }
        }

        private void UpdateStatusMessage(string message) => Console.WriteLine($"ClientForm: {message}");

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
