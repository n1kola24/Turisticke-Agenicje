using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing; // zbog Size
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;            // NotificationService, INotificationObserver
using TuristickaAgencija.Patterns.Facade;     // ITravelAgencyFacade

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje rezervacijama (preko ITravelAgencyFacade) + lokalni Undo/Redo za cancel/delete
    /// </summary>
    public partial class ReservationForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;

        private List<Reservation> _reservations = new();

        // jednostavan undo/redo stek
        private readonly Stack<(Func<Task> Undo, Func<Task> Redo, string Label)> _undoStack = new();
        private readonly Stack<(Func<Task> Undo, Func<Task> Redo, string Label)> _redoStack = new();

        public ReservationForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);

            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje rezervacijama";
            this.Size = new Size(1200, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            UpdateUndoRedoButtons();
            _ = LoadReservationsAsync();
        }

        private async Task LoadReservationsAsync()
        {
            try
            {
                var list = await Task.Run(() =>
                    (_facade.GetAllReservations() ?? Enumerable.Empty<Reservation>()).ToList()
                );

                _reservations = list;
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

            if (dataGridViewReservations?.Columns?.Count > 0)
            {
                SetCol(nameof(Reservation.Id),                "ID",                 60);
                SetCol(nameof(Reservation.ClientName),        "Klijent",           180);
                SetCol(nameof(Reservation.PackageName),       "Paket",             200);
                SetCol(nameof(Reservation.PackageDestination),"Destinacija",       140);
                SetCol(nameof(Reservation.DatumRezervacije),  "Datum rezervacije", 140, "dd.MM.yyyy HH:mm");
                SetCol(nameof(Reservation.BrojPutnika),       "Putnici",            80);
                SetCol(nameof(Reservation.UkupnaCena),        "Ukupna cena (RSD)", 120, "N2");
                SetCol(nameof(Reservation.Status),            "Status",            110);

                HideIf("ClientId");
                HideIf("PackageId");
                HideIf("Client");
                HideIf("Package");
                HideIf("Packages");
                HideIf("Napomene");
                HideIf("DatumPutovanja");
                HideIf("DatumOtkazivanja");
                HideIf("RazlogOtkazivanja");
                HideIf("ClientEmail");
                HideIf("ClientPhone");
                HideIf("PackageType");
                HideIf("PackagePrice");
                HideIf("IsActive");
                HideIf("IsCancelled");
                HideIf("IsCompleted");
            }

            void SetCol(string name, string header, int width, string? format = null)
            {
                if (dataGridViewReservations.Columns[name] is DataGridViewColumn col)
                {
                    col.HeaderText = header;
                    col.Width = width;
                    if (!string.IsNullOrEmpty(format))
                        col.DefaultCellStyle.Format = format;
                }
            }

            void HideIf(string name)
            {
                if (dataGridViewReservations.Columns[name] != null)
                    dataGridViewReservations.Columns[name].Visible = false;
            }
        }

        private async void btnAddReservation_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddReservationForm(_facade))
                {
                    if (addForm.ShowDialog() == DialogResult.OK && addForm.Reservation != null)
                    {
                        // AddReservationForm već poziva _facade.AddReservation
                        await ReloadFromDbAsync();

                        _notificationService.SendNotification(
                            NotificationType.ReservationCreated,
                            $"Nova rezervacija #{addForm.Reservation.Id} je kreirana.",
                            addForm.Reservation);

                        UpdateStatusMessage($"Rezervacija #{addForm.Reservation.Id} je uspešno kreirana.");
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
                    var copy = DeepCopy(selected);

                    using (var editForm = new AddReservationForm(_facade, copy))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // AddReservationForm je već uradio _facade.UpdateReservation(copy)
                            await ReloadFromDbAsync();

                            _notificationService.SendNotification(
                                NotificationType.ReservationCreated,
                                $"Rezervacija #{copy.Id} je ažurirana.",
                                copy);

                            UpdateStatusMessage($"Rezervacija #{copy.Id} je uspešno ažurirana.");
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
                        var before = DeepCopy(selected);

                        // primeni otkazivanje
                        selected.Status = "Otkazana";
                        selected.DatumOtkazivanja = DateTime.Now;
                        selected.RazlogOtkazivanja = "Otkazano od strane korisnika";

                        await Task.Run(() => _facade.UpdateReservation(selected));
                        await ReloadFromDbAsync();

                        // pripremi undo/redo
                        PushUndo(
                            undo: async () =>
                            {
                                await Task.Run(() => _facade.UpdateReservation(before));
                                await ReloadFromDbAsync();
                            },
                            redo: async () =>
                            {
                                var again = DeepCopy(before);
                                again.Status = "Otkazana";
                                again.DatumOtkazivanja = DateTime.Now;
                                again.RazlogOtkazivanja = "Otkazano (redo)";
                                await Task.Run(() => _facade.UpdateReservation(again));
                                await ReloadFromDbAsync();
                            },
                            label: $"Cancel #{selected.Id}"
                        );

                        _notificationService.SendNotification(
                            NotificationType.ReservationCancelled,
                            $"Rezervacija #{selected.Id} je otkazana.",
                            selected);

                        UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno otkazana. (Undo dostupan)");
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
                    $"Da li ste sigurni da želite da obrišete rezervaciju #{selected.Id}?\n\nOVA AKCIJA SE NE MOŽE PONIŠTITI!\n\nKlijent: {selected.ClientName}\nPaket: {selected.PackageName}",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var snapshot = DeepCopy(selected);

                        await Task.Run(() => _facade.DeleteReservation(selected.Id));
                        _reservations.Remove(selected);
                        RefreshReservationList();

                        // Undo/Redo: undo = ponovo dodaj (ID se može promeniti), redo = obriši opet
                        PushUndo(
                            undo: async () =>
                            {
                                var readded = await Task.Run(() => _facade.AddReservation(snapshot));
                                await ReloadFromDbAsync();
                                UpdateStatusMessage($"Vraćena rezervacija kao #{readded.Id}.");
                            },
                            redo: async () =>
                            {
                                // nađi po (novom) Id-u ili fallback po karakteristikama
                                var r = _reservations.FirstOrDefault(x => x.Id == snapshot.Id)
                                        ?? _reservations.OrderByDescending(x => x.Id).FirstOrDefault(x =>
                                            x.ClientId == snapshot.ClientId &&
                                            x.PackageId == snapshot.PackageId &&
                                            x.UkupnaCena == snapshot.UkupnaCena);
                                if (r != null)
                                {
                                    await Task.Run(() => _facade.DeleteReservation(r.Id));
                                    await ReloadFromDbAsync();
                                }
                            },
                            label: $"Delete #{selected.Id}"
                        );

                        UpdateStatusMessage($"Rezervacija #{selected.Id} je obrisana. (Undo dostupan)");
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
                    var results = await Task.Run(() =>
                        (_facade.GetAllReservations(searchText) ?? Enumerable.Empty<Reservation>()).ToList()
                    );
                    dataGridViewReservations.DataSource = results;
                    UpdateStatusMessage($"Pronađeno {results.Count} rezervacija za '{searchText}'.");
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
            catch (Exception)
            {
                RefreshReservationList();
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedItem == null) return;

            var selectedStatus = cmbStatus.SelectedItem.ToString();
            if (string.Equals(selectedStatus, "Svi statusi", StringComparison.OrdinalIgnoreCase))
            {
                RefreshReservationList();
                return;
            }

            try
            {
                // lokalni filter po statusu
                var filtered = _reservations
                    .Where(r => string.Equals(r.Status, selectedStatus, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                dataGridViewReservations.DataSource = filtered;
                UpdateStatusMessage($"Prikazano {filtered.Count} rezervacija sa statusom '{selectedStatus}'.");
            }
            catch (Exception)
            {
                RefreshReservationList();
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            try
            {
                if (_undoStack.Count == 0)
                {
                    UpdateStatusMessage("Nema akcija za poništavanje.");
                    return;
                }

                var action = _undoStack.Pop();
                await action.Undo();
                _redoStack.Push(action);

                UpdateStatusMessage($"Undo: {action.Label}");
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
                if (_redoStack.Count == 0)
                {
                    UpdateStatusMessage("Nema akcija za ponavljanje.");
                    return;
                }

                var action = _redoStack.Pop();
                await action.Redo();
                _undoStack.Push(action);

                UpdateStatusMessage($"Redo: {action.Label}");
                UpdateUndoRedoButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri ponavljanju akcije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PushUndo(Func<Task> undo, Func<Task> redo, string label)
        {
            _undoStack.Push((undo, redo, label));
            _redoStack.Clear();
            UpdateUndoRedoButtons();
        }

        private async Task ReloadFromDbAsync()
        {
            var fresh = await Task.Run(() =>
                (_facade.GetAllReservations() ?? Enumerable.Empty<Reservation>()).ToList()
            );

            _reservations = fresh;
            RefreshReservationList();
        }

        private static Reservation DeepCopy(Reservation r) => new Reservation
        {
            Id                 = r.Id,
            ClientId           = r.ClientId,
            PackageId          = r.PackageId,
            ClientName         = r.ClientName,
            PackageName        = r.PackageName,
            PackageDestination = r.PackageDestination,
            DatumRezervacije   = r.DatumRezervacije,
            DatumPutovanja     = r.DatumPutovanja,
            DatumOtkazivanja   = r.DatumOtkazivanja,
            RazlogOtkazivanja  = r.RazlogOtkazivanja,
            BrojPutnika        = r.BrojPutnika,
            UkupnaCena         = r.UkupnaCena,
            Status             = r.Status,
            Napomene           = r.Napomene
            // Ne kopirati read-only indikatore (IsActive/IsCancelled/IsCompleted) – računaju se iz Status-a/modela
        };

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

        private void UpdateUndoRedoButtons()
        {
            if (btnUndo != null && btnRedo != null)
            {
                btnUndo.Enabled = _undoStack.Count > 0;
                btnRedo.Enabled = _redoStack.Count > 0;

                btnUndo.Text = _undoStack.Count > 0 ? $"↩️ Undo ({_undoStack.Count})" : "↩️ Undo";
                btnRedo.Text = _redoStack.Count > 0 ? $"↪️ Redo ({_redoStack.Count})" : "↪️ Redo";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
