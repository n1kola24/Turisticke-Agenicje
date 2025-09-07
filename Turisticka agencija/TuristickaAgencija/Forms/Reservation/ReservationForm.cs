using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje rezervacijama (preko ITravelAgencyFacade).
    /// Za Cancel/Delete koristi se Command pattern (Undo/Redo) preko ReservationCommandManager-a i facade-a.
    /// </summary>
    public partial class ReservationForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;
        private readonly ReservationCommandManager _commandManager;

        private List<Reservation> _reservations;

        public ReservationForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);
            _commandManager = new ReservationCommandManager();

            _reservations = new List<Reservation>();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje rezervacijama";
            this.Size = new Size(1200, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            UpdateUndoRedoButtons();
            LoadReservations();
        }

        private async void LoadReservations()
        {
            try
            {
                var reservations = await _facade.GetAllReservationsAsync();
                _reservations = reservations.ToList();

                // Debug log svake rezervacije (zadržano iz vaših izmena)
                Debug.WriteLine("Reservations loaded:");
                foreach (var reservation in _reservations)
                {
                    Debug.WriteLine(
                        $"ID: {reservation.Id}, " +
                        $"Client: {reservation.ClientName}, " +
                        $"Package: {reservation.PackageName}, " +
                        $"Destination: {reservation.PackageDestination}, " +
                        $"Date: {reservation.DatumRezervacije}, " +
                        $"TravelDate: {reservation.DatumPutovanja}, " +
                        $"Passengers: {reservation.BrojPutnika}, " +
                        $"Total Price: {reservation.UkupnaCena}, " +
                        $"Status: {reservation.Status}"
                    );
                }

                RefreshReservationList();
                UpdateStatusMessage($"Učitano je {_reservations.Count} rezervacija iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju rezervacija iz baze: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _reservations = new List<Reservation>();
                RefreshReservationList();
            }
        }

        private void RefreshReservationList()
        {
            dataGridViewReservations.DataSource = null;
            dataGridViewReservations.DataSource = _reservations;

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

                if (dataGridViewReservations.Columns["UkupnaCena"] is DataGridViewColumn cenaColumn)
                    cenaColumn.DefaultCellStyle.Format = "N2";
                if (dataGridViewReservations.Columns["DatumRezervacije"] is DataGridViewColumn datumColumn)
                    datumColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                // HEAD prioritet: centralizovano sakrij nepotrebna polja
                string[] hide =
                {
                    "ClientId","PackageId","Client","Package","Packages","Napomene","DatumPutovanja",
                    "DatumOtkazivanja","RazlogOtkazivanja","ClientEmail","ClientPhone","PackageType",
                    "PackagePrice","IsActive","IsCancelled","IsCompleted"
                };
                foreach (var col in hide)
                    if (dataGridViewReservations.Columns[col] != null)
                        dataGridViewReservations.Columns[col].Visible = false;
            }
        }

        private async void btnAddReservation_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddReservationForm(_facade))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // Forma je već snimila preko facade-a i izložila kreirani model
                        var saved = addForm.Reservation;
                        if (saved != null)
                        {
                            // Upis u istoriju: komanda koja beleži već izvršenu ADD operaciju
                            var cmd = new RecordAddReservationCommand(_facade, saved);
                            var tracked = await _commandManager.ExecuteCommandAsync(cmd);

                            LoadReservations();

                            if (tracked)
                            {
                                _notificationService.SendNotification(
                                    NotificationType.ReservationCreated,
                                    $"Nova rezervacija #{saved.Id} je kreirana.",
                                    saved);

                                UpdateStatusMessage($"Rezervacija #{saved.Id} je uspešno kreirana. (Undo dostupan)");
                                UpdateUndoRedoButtons();
                            }
                            else
                            {
                                UpdateStatusMessage($"Rezervacija #{saved.Id} je kreirana, ali nije zabeležena za Undo.");
                            }
                        }
                        else
                        {
                            // Fallback ako forma nije setovala Reservation
                            LoadReservations();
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
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selected)
            {
                try
                {
                    using (var editForm = new AddReservationForm(_facade, selected))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // Forma je već ažurirala preko facade-a
                            LoadReservations();

                            _notificationService.SendNotification(
                                NotificationType.ReservationCreated,
                                $"Rezervacija #{selected.Id} je ažurirana.",
                                selected);

                            UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno ažurirana.");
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
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selected)
            {
                if (string.Equals(selected.Status, "Otkazana", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Rezervacija je već otkazana.",
                        "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da otkažete rezervaciju #{selected.Id}?\n\nKlijent: {selected.ClientName}\nPaket: {selected.PackageName}",
                    "Potvrda otkazivanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Command pattern (Undo/Redo) preko facade-a
                        var cancelCommand = new CancelReservationCommand(_facade, selected, "Otkazano od strane korisnika");
                        var success = await _commandManager.ExecuteCommandAsync(cancelCommand);

                        if (success)
                        {
                            LoadReservations();

                            _notificationService.SendNotification(
                                NotificationType.ReservationCancelled,
                                $"Rezervacija #{selected.Id} je otkazana.",
                                selected);

                            UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno otkazana. (Undo dostupan)");
                            UpdateUndoRedoButtons();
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
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selected)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete rezervaciju #{selected.Id}?\n\nKlijent: {selected.ClientName}\nPaket: {selected.PackageName}",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Command pattern (Undo/Redo) preko facade-a
                        var deleteCommand = new RemoveReservationCommand(_facade, selected);
                        var success = await _commandManager.ExecuteCommandAsync(deleteCommand);

                        if (success)
                        {
                            LoadReservations();
                            UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno obrisana. (Undo dostupan)");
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
                return;
            }

            try
            {
                if (searchText.Length >= 2)
                {
                    var searchResults = await _facade.SearchReservationsAsync(searchText);
                    dataGridViewReservations.DataSource = searchResults.ToList();
                    UpdateStatusMessage($"Pronađeno {searchResults.Count()} rezervacija za pretragu '{searchText}'.");
                }
                else
                {
                    var filtered = _reservations.Where(r =>
                        (r.ClientName ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (r.PackageName ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (r.PackageDestination ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (r.Status ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    ).ToList();

                    dataGridViewReservations.DataSource = filtered;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during search: {ex.Message}");
                RefreshReservationList();
            }
        }

        private async void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedItem == null) return;

            var selectedStatus = cmbStatus.SelectedItem.ToString();
            if (selectedStatus == "Svi statusi")
            {
                RefreshReservationList();
                return;
            }

            try
            {
                var filtered = await _facade.GetReservationsByStatusAsync(selectedStatus!);
                dataGridViewReservations.DataSource = filtered.ToList();
                UpdateStatusMessage($"Prikazano {filtered.Count()} rezervacija sa statusom '{selectedStatus}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering by status: {ex.Message}");
                RefreshReservationList();
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            try
            {
                var success = await _commandManager.UndoAsync();
                if (success)
                {
                    LoadReservations();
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
                    LoadReservations();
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
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Notification>(Update), notification);
                return;
            }

            switch (notification.Type)
            {
                case NotificationType.ReservationCreated:
                case NotificationType.ReservationCancelled:
                case NotificationType.ReservationCompleted:
                    UpdateUndoRedoButtons();
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"ReservationForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
