using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;
using System.Diagnostics;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje rezervacijama
    /// </summary>
    public partial class ReservationForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ReservationRepository _reservationRepository;
        private readonly ClientRepository _clientRepository;
        private readonly PackageRepository _packageRepository;
        private readonly ReservationCommandManager _commandManager;
        private List<Reservation> _reservations;

        public ReservationForm()
        {
            InitializeComponent();
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);
            _reservations = new List<Reservation>();
            
            // Initialize database connections and repositories
            var config = ConfigurationManager.Instance;
            var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _reservationRepository = new ReservationRepository(dbConnection);
            _clientRepository = new ClientRepository(dbConnection);
            _packageRepository = new PackageRepository(dbConnection);
            _commandManager = new ReservationCommandManager();
            
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje rezervacijama";
            this.Size = new Size(1200, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            
            UpdateUndoRedoButtons(); // Inicijalno postavi dugmad
            LoadReservations();
        }

        private async void LoadReservations()
        {
            try
            {
                // Load reservations from database
                var reservations = await _reservationRepository.GetAllAsync();
                _reservations = reservations.ToList();

                // Log each reservation
                Debug.WriteLine("Reservations loaded:");
                foreach (var reservation in _reservations)
                {
                    Debug.WriteLine($"ID: {reservation.Id}, Client: {reservation.ClientName}, Package: {reservation.PackageName}, " +
                                    $"Destination: {reservation.PackageDestination}, Date: {reservation.DatumRezervacije}, " +
                                    $"Passengers: {reservation.BrojPutnika}, Total Price: {reservation.UkupnaCena}, Status: {reservation.Status},, Status: {reservation.DatumPutovanja}");
                }

                RefreshReservationList();

                UpdateStatusMessage($"Učitano je {_reservations.Count} rezervacija iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju rezervacija iz baze: {ex.Message}", 
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Fallback - prikaži praznu listu
                _reservations = new List<Reservation>();
                RefreshReservationList();
            }
        }

        private void RefreshReservationList()
        {
            dataGridViewReservations.DataSource = null;
            dataGridViewReservations.DataSource = _reservations;
            
            // Configure columns
            if (dataGridViewReservations.Columns.Count > 0)
            {
                dataGridViewReservations.Columns["Id"].HeaderText = "ID";
                dataGridViewReservations.Columns["ClientName"].HeaderText = "Klijent";
                dataGridViewReservations.Columns["PackageName"].HeaderText = "Paket";
                dataGridViewReservations.Columns["PackageDestination"].HeaderText = "Destinacija";
                dataGridViewReservations.Columns["DatumRezervacije"].HeaderText = "Datum rezervacije";
                dataGridViewReservations.Columns["BrojPutnika"].HeaderText = "Putnici";
                dataGridViewReservations.Columns["UkupnaCena"].HeaderText = "Ukupna cena (RSD)";
                dataGridViewReservations.Columns["Status"].HeaderText = "Status";
                
                // Format cena column
                if (dataGridViewReservations.Columns["UkupnaCena"] is DataGridViewColumn cenaColumn)
                {
                    cenaColumn.DefaultCellStyle.Format = "N2";
                }
                
                // Format date column
                if (dataGridViewReservations.Columns["DatumRezervacije"] is DataGridViewColumn datumColumn)
                {
                    datumColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
                
                // Hide unnecessary columns
                if (dataGridViewReservations.Columns["ClientId"] != null)
                    dataGridViewReservations.Columns["ClientId"].Visible = false;
                if (dataGridViewReservations.Columns["PackageId"] != null)
                    dataGridViewReservations.Columns["PackageId"].Visible = false;
                if (dataGridViewReservations.Columns["Client"] != null)
                    dataGridViewReservations.Columns["Client"].Visible = false;
                if (dataGridViewReservations.Columns["Package"] != null)
                    dataGridViewReservations.Columns["Package"].Visible = false;
                if (dataGridViewReservations.Columns["Packages"] != null)
                    dataGridViewReservations.Columns["Packages"].Visible = false;
                if (dataGridViewReservations.Columns["Napomene"] != null)
                    dataGridViewReservations.Columns["Napomene"].Visible = false;
                if (dataGridViewReservations.Columns["DatumPutovanja"] != null)
                    dataGridViewReservations.Columns["DatumPutovanja"].Visible = true;
                if (dataGridViewReservations.Columns["DatumOtkazivanja"] != null)
                    dataGridViewReservations.Columns["DatumOtkazivanja"].Visible = false;
                if (dataGridViewReservations.Columns["RazlogOtkazivanja"] != null)
                    dataGridViewReservations.Columns["RazlogOtkazivanja"].Visible = false;
                if (dataGridViewReservations.Columns["ClientEmail"] != null)
                    dataGridViewReservations.Columns["ClientEmail"].Visible = false;
                if (dataGridViewReservations.Columns["ClientPhone"] != null)
                    dataGridViewReservations.Columns["ClientPhone"].Visible = false;
                if (dataGridViewReservations.Columns["PackageType"] != null)
                    dataGridViewReservations.Columns["PackageType"].Visible = false;
                if (dataGridViewReservations.Columns["PackagePrice"] != null)
                    dataGridViewReservations.Columns["PackagePrice"].Visible = false;
                if (dataGridViewReservations.Columns["IsActive"] != null)
                    dataGridViewReservations.Columns["IsActive"].Visible = false;
                if (dataGridViewReservations.Columns["IsCancelled"] != null)
                    dataGridViewReservations.Columns["IsCancelled"].Visible = false;
                if (dataGridViewReservations.Columns["IsCompleted"] != null)
                    dataGridViewReservations.Columns["IsCompleted"].Visible = false;
            }
        }

        private async void btnAddReservation_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddReservationForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var newReservation = addForm.Reservation;
                        if (newReservation != null)
                        {
                            // Create and execute the AddReservationCommand
                            var addCommand = new AddReservationCommand(_reservationRepository, newReservation);
                            var success = await _commandManager.ExecuteCommandAsync(addCommand);

                            if (success)
                            {
                                // Reload reservations to reflect the new addition
                                LoadReservations();

                                _notificationService.SendNotification(
                                    NotificationType.ReservationCreated,
                                    $"Nova rezervacija #{newReservation.Id} je kreirana.",
                                    newReservation);

                                UpdateStatusMessage($"Rezervacija #{newReservation.Id} je uspešno kreirana.");

                            }
                            else
                            {
                                MessageBox.Show("Greška pri dodavanju rezervacije.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju rezervacije: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditReservation_Click(object sender, EventArgs e)
        {
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selectedReservation)
            {
                try
                {
                    using (var editForm = new AddReservationForm(selectedReservation))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            var updatedReservation = editForm.Reservation;
                            if (updatedReservation != null)
                            {
                                // Update in database
                                await _reservationRepository.UpdateAsync(selectedReservation);

                                // Refresh local list
                                LoadReservations();

                                _notificationService.SendNotification(
                                    NotificationType.ReservationCreated,
                                    $"Rezervacija #{selectedReservation.Id} je ažurirana.",
                                    selectedReservation);

                                UpdateStatusMessage($"Rezervacija #{selectedReservation.Id} je uspešno ažurirana.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri ažuriranju rezervacije: {ex.Message}",
                                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete rezervaciju za izmenu.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnCancelReservation_Click(object sender, EventArgs e)
        {
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selectedReservation)
            {
                if (selectedReservation.Status == "Otkazana")
                {
                    MessageBox.Show("Rezervacija je već otkazana.", 
                                  "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da otkažete rezervaciju #{selectedReservation.Id}?\n\nKlijent: {selectedReservation.ClientName}\nPaket: {selectedReservation.PackageName}",
                    "Potvrda otkazivanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Koristi Command Pattern za otkazivanje rezervacije
                        var cancelCommand = new CancelReservationCommand(_reservationRepository, selectedReservation, "Otkazano od strane korisnika");
                        var success = await _commandManager.ExecuteCommandAsync(cancelCommand);
                        
                        if (success)
                        {
                            // Refresh list
                            LoadReservations();
                            
                            _notificationService.SendNotification(
                                NotificationType.ReservationCancelled, 
                                $"Rezervacija #{selectedReservation.Id} je otkazana.",
                                selectedReservation);
                                
                            UpdateStatusMessage($"Rezervacija #{selectedReservation.Id} je uspešno otkazana. (Undo dostupan)");
                        }
                        else
                        {
                            MessageBox.Show("Rezervacija nije mogla biti otkazana.", 
                                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri otkazivanju rezervacije: {ex.Message}", 
                                      "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete rezervaciju za otkazivanje.", 
                              "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDeleteReservation_Click(object sender, EventArgs e)
        {
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selectedReservation)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete rezervaciju #{selectedReservation.Id}?\n\nOVA AKCIJA SE NE MOŽE PONIŠTITI!\n\nKlijent: {selectedReservation.ClientName}\nPaket: {selectedReservation.PackageName}",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Koristi Command Pattern za brisanje rezervacije
                        var deleteCommand = new RemoveReservationCommand(_reservationRepository, selectedReservation);
                        var success = await _commandManager.ExecuteCommandAsync(deleteCommand);
                        
                        if (success)
                        {
                            _reservations.Remove(selectedReservation);
                            RefreshReservationList();
                            UpdateStatusMessage($"Rezervacija #{selectedReservation.Id} je uspešno obrisana. (Undo dostupan)");
                            UpdateUndoRedoButtons();
                        }
                        else
                        {
                            MessageBox.Show("Rezervacija nije mogla biti obrisana.", 
                                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri brisanju rezervacije: {ex.Message}", 
                                      "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete rezervaciju za brisanje.", 
                              "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshReservationList();
            }
            else
            {
                try
                {
                    // Koristi database search ako je search text dovoljno dugačak
                    if (searchText.Length >= 2)
                    {
                        var searchResults = await _reservationRepository.SearchAsync(searchText);
                        dataGridViewReservations.DataSource = searchResults.ToList();
                        UpdateStatusMessage($"Pronađeno {searchResults.Count()} rezervacija za pretragu '{searchText}'.");
                    }
                    else
                    {
                        // Za kratke search termine koristi lokalnu pretragu
                        var filteredReservations = _reservations.Where(r =>
                            r.ClientName.ToLower().Contains(searchText.ToLower()) ||
                            r.PackageName.ToLower().Contains(searchText.ToLower()) ||
                            r.PackageDestination.ToLower().Contains(searchText.ToLower()) ||
                            r.Status.ToLower().Contains(searchText.ToLower())
                        ).ToList();

                        dataGridViewReservations.DataSource = filteredReservations;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during search: {ex.Message}");
                    // Fallback na lokalnu pretragu
                    RefreshReservationList();
                }
            }
        }

        private async void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedItem != null)
            {
                var selectedStatus = cmbStatus.SelectedItem.ToString();
                
                if (selectedStatus == "Svi statusi")
                {
                    RefreshReservationList();
                }
                else
                {
                    try
                    {
                        var filteredReservations = await _reservationRepository.GetByStatusAsync(selectedStatus);
                        dataGridViewReservations.DataSource = filteredReservations.ToList();
                        UpdateStatusMessage($"Prikazano {filteredReservations.Count()} rezervacija sa statusom '{selectedStatus}'.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error filtering by status: {ex.Message}");
                        RefreshReservationList();
                    }
                }
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            try
            {
                var success = await _commandManager.UndoAsync();
                if (success)
                {
                    LoadReservations(); // Refresh list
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
                    LoadReservations(); // Refresh list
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

        private void UpdateUndoRedoButtons()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(UpdateUndoRedoButtons));
                return;
            }

            // Sada kada su dugmad pravilno inicijalizovana
            if (btnUndo != null && btnRedo != null)
            {
                btnUndo.Enabled = _commandManager.CanUndo;
                btnRedo.Enabled = _commandManager.CanRedo;
                
                btnUndo.Text = _commandManager.CanUndo ? $"↩️ Undo ({_commandManager.ExecutedCommandsCount})" : "↩️ Undo";
                btnRedo.Text = _commandManager.CanRedo ? $"↪️ Redo ({_commandManager.UndoneCommandsCount})" : "↪️ Redo";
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

            // Process notifications related to reservations
            switch (notification.Type)
            {
                case NotificationType.ReservationCreated:
                case NotificationType.ReservationCancelled:
                case NotificationType.ReservationCompleted:
                    // Refresh if needed
                    UpdateUndoRedoButtons();
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            // Pošalji poruku kroz notification sistem
            Console.WriteLine($"ReservationForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
