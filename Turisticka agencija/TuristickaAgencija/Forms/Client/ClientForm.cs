using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.UI;
using TuristickaAgencija.Patterns.Decorator; // ThemeManager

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

            // Tema + raspored + grid izgled
            ApplyTheme();
            ArrangeLayout();
            StyleGrid();

            this.Resize += (_, __) => { ArrangeLayout(); };

            // Prepusti vašem ThemeManager-u dark/light prebacivanje
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            LoadClients();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje klijentima";
            this.Size = new Size(1000, 600);
            this.MinimumSize = new Size(900, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Padding = new Padding(12);
        }

        private void ApplyTheme()
        {
            ImiTheme.Apply(this);

            // Header traka
            panelHeader.BackColor = ImiTheme.Primary;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            // Buttons
            ImiTheme.StylePrimary(btnAddClient);
            ImiTheme.StyleAccent(btnEditClient);
            ImiTheme.StyleSecondary(btnDeleteClient);

            // Search label
            ImiTheme.Highlight(labelSearch);
        }

        private void ArrangeLayout()
        {
            int mx = 16;
            int gapSm = 8;
            int gapMd = 12;

            // Header je Dock=Top
            int y = panelHeader.Bottom + gapMd;

            // Buttons (levo)
            btnAddClient.Location = new Point(mx, y);
            btnEditClient.Location = new Point(btnAddClient.Right + 8, y);
            btnDeleteClient.Location = new Point(btnEditClient.Right + 8, y);

            // Search (desno)
            int rightMargin = 16;
            txtSearch.Width = Math.Max(240, ClientSize.Width / 4);
            txtSearch.Location = new Point(ClientSize.Width - rightMargin - txtSearch.Width, y + 4);
            labelSearch.Location = new Point(txtSearch.Left - labelSearch.PreferredWidth - 8, y + 8);

            // Grid – ispod
            y = btnAddClient.Bottom + gapMd;
            dgvClients.Location = new Point(mx, y);
            dgvClients.Size = new Size(ClientSize.Width - mx - mx, ClientSize.Height - y - statusStrip.Height - 16);
            dgvClients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            statusStrip.Dock = DockStyle.Bottom;
        }

        private void StyleGrid()
        {
            var headerBack = ColorTranslator.FromHtml("#E7EEF8");
            var headerFore = ImiTheme.Text;

            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = headerFore;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = ImiTheme.GetBaseFont(10.5f, FontStyle.Bold);

            dgvClients.DefaultCellStyle.Font = ImiTheme.GetBaseFont(10f);
            dgvClients.DefaultCellStyle.ForeColor = ImiTheme.Text;
            dgvClients.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#CBD7EA");
            dgvClients.DefaultCellStyle.SelectionForeColor = ImiTheme.Text;

            dgvClients.BackgroundColor = Color.White;
            dgvClients.BorderStyle = BorderStyle.None;
            dgvClients.GridColor = Color.Gainsboro;
            dgvClients.RowHeadersVisible = false;
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClients.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F6F8FC");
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
                // AddClientForm već SNIMA u bazi i vrati Client kroz addForm.Client
                if (addForm.ShowDialog(this) == DialogResult.OK && addForm.Client != null)
                {
                    try
                    {
                        // ❗ FIX: NE PONAVLJATI INSERT!
                        // PRE: var cmd = new AddClientFacadeCommand(_facade, addForm.Client); ExecuteCommandAsync(cmd) -> dupli insert
                        // SADA: samo inkrementalni refresh liste ili full reload

                        // Inkremetalno dodaj u lokalnu listu:
                        _clients.Add(addForm.Client);
                        RefreshClientList();

                        // (Opcionalno) ako želiš siguran sync sa bazom:
                        // LoadClients();

                        NotificationService.Instance.SendNotification(
                            NotificationType.ClientAdded,
                            $"Novi klijent {addForm.Client.Ime} {addForm.Client.Prezime} je dodat u bazu.",
                            addForm.Client);

                        UpdateStatusMessage($"Klijent {addForm.Client.Ime} {addForm.Client.Prezime} je uspešno dodat.");

                        // Undo/Redo nema šta da prati ovde jer nije korišćen command; po želji možeš imati poseban Add command mode
                        UpdateUndoRedoButtons();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri dodavanju klijenta: {ex.Message}",
                                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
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
                    if (editForm.ShowDialog(this) == DialogResult.OK && editForm.Client != null)
                    {
                        try
                        {
                            // Pošto je edit forma već snimila u bazi, ovde samo osveži prikaz
                            // Minimalno: zameni objekat u listi i refreshuj grid
                            var idx = _clients.FindIndex(c => c.Id == editForm.Client.Id);
                            if (idx >= 0)
                            {
                                _clients[idx] = editForm.Client;
                                RefreshClientList();
                            }
                            else
                            {
                                // fallback – full reload ako nije nađen
                                LoadClients();
                            }

                            NotificationService.Instance.SendNotification(
                                NotificationType.ClientUpdated,
                                $"Klijent {editForm.Client.Ime} {editForm.Client.Prezime} je ažuriran u bazi.",
                                editForm.Client);

                            UpdateStatusMessage($"Klijent {editForm.Client.Ime} {editForm.Client.Prezime} je uspešno ažuriran.");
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

        private async void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow?.DataBoundItem is not Client selectedClient)
            {
                MessageBox.Show("Molimo vas da odaberete klijenta za brisanje.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete klijenta {selectedClient.Ime} {selectedClient.Prezime}?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                // Command pattern (Undo/Redo) preko facade-a ostaje za DELETE
                var cmd = new DeleteClientFacadeCommand(_facade, selectedClient);
                var ok = await _commandManager.ExecuteCommandAsync(cmd);
                
                if (ok)
                {
                    _clients.Remove(selectedClient);
                    RefreshClientList();

                    NotificationService.Instance.SendNotification(
                        NotificationType.ClientDeleted,
                        $"Klijent {selectedClient.Ime} {selectedClient.Prezime} je obrisan iz baze.",
                        selectedClient);

                    UpdateStatusMessage($"Klijent {selectedClient.Ime} {selectedClient.Prezime} je uspešno obrisan.");
                    UpdateUndoRedoButtons();
                }
                else
                {
                    MessageBox.Show("Klijent nije mogao biti obrisan iz baze podataka.",
                                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshClientList();
                UpdateStatusMessage("Prikaz svih klijenata.");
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
                    UpdateStatusMessage($"Prikaz filtera '{searchText}' (lokalno).");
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
                    // Ako želiš da drugi prozori pogode refresh ovog grid-a:
                    LoadClients(); // po potrebi ostavi ili ukloni
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            statusLabel.Text = message;
            Console.WriteLine($"ClientForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
