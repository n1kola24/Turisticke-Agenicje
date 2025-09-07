using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.UI;
using TuristickaAgencija.Patterns.Decorator;

namespace TuristickaAgencija.Forms
{
    public partial class ReservationForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;
        private readonly ReservationCommandManager _commandManager;

        private List<Reservation> _reservations = new();

        public ReservationForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);
            _commandManager = new ReservationCommandManager();

            // Tema isključivo preko dekoratora (nema ThemeChanged!)
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            ApplyTheme();
            ArrangeLayout();

            // default filter
            cmbStatus.SelectedIndex = 0;

            // Re-layout on resize
            Resize += (_, __) => ArrangeLayout();
            panelToolbar.Resize += (_, __) => ArrangeToolbar();     // <<< poravnanje desno

            LoadReservations();
        }

        private void ApplyTheme()
        {
            try
            {
                ImiTheme.Apply(this);
                // Header
                panelHeader.BackColor = ImiTheme.Primary;
                lblTitle.ForeColor = Color.White;
                lblTitle.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

                // Dugmad
                ImiTheme.StylePrimary(btnAddReservation);
                ImiTheme.StyleAccent(btnEditReservation);
                ImiTheme.StyleSecondary(btnCancelReservation);
                ImiTheme.StyleSecondary(btnDeleteReservation);
                ImiTheme.StyleSecondary(btnUndo);
                ImiTheme.StyleSecondary(btnRedo);

                // Labeli/inputs
                ImiTheme.Highlight(labelSearch);
                ImiTheme.Highlight(labelStatus);
                ImiTheme.Input(txtSearch, cmbStatus);

                // Grid
                var headerBack = ColorTranslator.FromHtml("#E7EEF8");
                dataGridViewReservations.EnableHeadersVisualStyles = false;
                dataGridViewReservations.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
                dataGridViewReservations.ColumnHeadersDefaultCellStyle.ForeColor = ImiTheme.Text;
                dataGridViewReservations.ColumnHeadersDefaultCellStyle.Font = ImiTheme.GetBaseFont(10.5f, FontStyle.Bold);
                dataGridViewReservations.DefaultCellStyle.Font = ImiTheme.GetBaseFont(10f);
                dataGridViewReservations.DefaultCellStyle.ForeColor = ImiTheme.Text;
                dataGridViewReservations.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#CBD7EA");
                dataGridViewReservations.DefaultCellStyle.SelectionForeColor = ImiTheme.Text;
                dataGridViewReservations.BackgroundColor = Color.White;
                dataGridViewReservations.BorderStyle = BorderStyle.None;
                dataGridViewReservations.GridColor = Color.Gainsboro;
                dataGridViewReservations.RowHeadersVisible = false;
                dataGridViewReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Status traka
                statusStrip.BackColor = Color.FromArgb(52, 73, 94);
                statusStrip.ForeColor = Color.White;
                statusLabel.ForeColor = Color.White;
            }
            catch { /* no-op */ }
        }

        private void ArrangeLayout()
        {
            // panelHeader je Dock=Top; panelToolbar je Dock=Top; grid je Dock=Fill; statusStrip je Dock=Bottom
            ArrangeToolbar(); // <<< poravnaj desni deo toolbara
        }

        /// <summary>
        /// Desna strana toolbara: [labelStatus][cmbStatus]  [labelSearch][txtSearch] poravnati u isti red i desno.
        /// </summary>
        private void ArrangeToolbar()
        {
            int pad = 12;
            int gap = 8;

            // širina pretrage adaptivna
            int searchWidth = Math.Max(220, ClientSize.Width / 5);
            txtSearch.Width = searchWidth;

            // vertikalno centriranje u toolbaru
            int rowH = panelToolbar.ClientSize.Height;
            int yCenter(Control c) => (rowH - c.Height) / 2;

            // raspored s desna na levo: [txtSearch] [labelSearch] [cmbStatus] [labelStatus]
            txtSearch.Top   = yCenter(txtSearch);
            txtSearch.Left  = panelToolbar.ClientSize.Width - pad - txtSearch.Width;

            labelSearch.Top  = yCenter(labelSearch);
            labelSearch.Left = txtSearch.Left - gap - labelSearch.PreferredWidth;

            cmbStatus.Top    = yCenter(cmbStatus);
            cmbStatus.Left   = labelSearch.Left - gap - cmbStatus.Width;

            labelStatus.Top  = yCenter(labelStatus);
            labelStatus.Left = cmbStatus.Left - gap - labelStatus.PreferredWidth;
        }

        private async void LoadReservations()
        {
            try
            {
                var reservations = await _facade.GetAllReservationsAsync();
                _reservations = reservations.ToList();

                RefreshReservationList(_reservations);
                UpdateStatusMessage($"Učitano je {_reservations.Count} rezervacija iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju rezervacija: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _reservations = new List<Reservation>();
                RefreshReservationList(_reservations);
            }
        }

        private void RefreshReservationList(IEnumerable<Reservation> list)
        {
            dataGridViewReservations.DataSource = null;
            dataGridViewReservations.DataSource = list.ToList();

            var cols = dataGridViewReservations?.Columns;
            if (cols == null || cols.Count == 0) return;

            void SetHeader(string name, string header)
            {
                if (cols.Contains(name)) cols[name].HeaderText = header;
            }

            SetHeader("Id", "ID");
            SetHeader("ClientName", "Klijent");
            SetHeader("PackageName", "Paket");
            SetHeader("PackageDestination", "Destinacija");
            SetHeader("DatumRezervacije", "Datum rezervacije");
            SetHeader("BrojPutnika", "Putnici");
            SetHeader("UkupnaCena", "Ukupna cena (RSD)");
            SetHeader("Status", "Status");

            if (cols.Contains("UkupnaCena"))
                cols["UkupnaCena"].DefaultCellStyle.Format = "N2";
            if (cols.Contains("DatumRezervacije"))
                cols["DatumRezervacije"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

            string[] hide =
            {
                "ClientId","PackageId","Client","Package","Packages","Napomene","DatumPutovanja",
                "DatumOtkazivanja","RazlogOtkazivanja","ClientEmail","ClientPhone","PackageType",
                "PackagePrice","IsActive","IsCancelled","IsCompleted"
            };
            foreach (var h in hide)
                if (cols.Contains(h)) cols[h].Visible = false;
        }

        // ===== Toolbar akcije =====

        private async void btnAddReservation_Click(object sender, EventArgs e)
        {
            using (var add = new AddReservationForm(_facade))
            {
                if (add.ShowDialog(this) == DialogResult.OK)
                {
                    LoadReservations();
                    if (add.Reservation != null)
                    {
                        var saved = add.Reservation;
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
                }
            }
        }

        private async void btnEditReservation_Click(object sender, EventArgs e)
        {
            if (dataGridViewReservations.CurrentRow?.DataBoundItem is Reservation selected)
            {
                using (var edit = new AddReservationForm(_facade, selected))
                {
                    if (edit.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadReservations();
                        _notificationService.SendNotification(
                            NotificationType.ReservationCreated,
                            $"Rezervacija #{selected.Id} je ažurirana.",
                            selected);
                        UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno ažurirana.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo odaberite rezervaciju za izmenu.",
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
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var cancelCmd = new CancelReservationCommand(_facade, selected, "Otkazano od strane korisnika");
                    var success = await _commandManager.ExecuteCommandAsync(cancelCmd);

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
            }
            else
            {
                MessageBox.Show("Molimo odaberite rezervaciju za otkazivanje.",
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
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var deleteCommand = new RemoveReservationCommand(_facade, selected);
                        var success = await _commandManager.ExecuteCommandAsync(deleteCommand);

                        if (success)
                        {
                            LoadReservations();
                            UpdateStatusMessage($"Rezervacija #{selected.Id} je uspešno obrisana. (Undo je dostupan)");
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
                MessageBox.Show("Molimo odaberite rezervaciju za brisanje.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                RefreshReservationList(_reservations);
                return;
            }

            try
            {
                if (q.Length >= 2)
                {
                    var search = await _facade.SearchReservationsAsync(q);
                    RefreshReservationList(search);
                    UpdateStatusMessage($"Pronađeno {search.Count()} rezervacija za „{q}”.");
                }
                else
                {
                    var filtered = _reservations.Where(r =>
                        (r.ClientName ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        (r.PackageName ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        (r.PackageDestination ?? "").Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        (r.Status ?? "").Contains(q, StringComparison.OrdinalIgnoreCase));
                    RefreshReservationList(filtered);
                }
            }
            catch
            {
                RefreshReservationList(_reservations);
            }
        }

        private async void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cmbStatus.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selected) || selected == "Svi statusi")
            {
                RefreshReservationList(_reservations);
                return;
            }

            try
            {
                var filtered = await _facade.GetReservationsByStatusAsync(selected);
                RefreshReservationList(filtered);
                UpdateStatusMessage($"Prikazano {filtered.Count()} rezervacija (status: {selected}).");
            }
            catch
            {
                RefreshReservationList(_reservations);
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            var ok = await _commandManager.UndoAsync();
            if (ok)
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

        private async void btnRedo_Click(object sender, EventArgs e)
        {
            var ok = await _commandManager.RedoAsync();
            if (ok)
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

        private void UpdateUndoRedoButtons()
        {
            if (InvokeRequired) { BeginInvoke(new Action(UpdateUndoRedoButtons)); return; }

            btnUndo.Enabled = _commandManager.CanUndo;
            btnRedo.Enabled = _commandManager.CanRedo;

            btnUndo.Text = _commandManager.CanUndo
                ? $"↩️ Undo ({_commandManager.ExecutedCommandsCount})" : "↩️ Undo";
            btnRedo.Text = _commandManager.CanRedo
                ? $"↪️ Redo ({_commandManager.UndoneCommandsCount})" : "↪️ Redo";
        }

        public void Update(Notification notification)
        {
            if (InvokeRequired) { BeginInvoke(new Action<Notification>(Update), notification); return; }
            // po potrebi: LoadReservations();
            UpdateUndoRedoButtons();
        }

        private void UpdateStatusMessage(string message)
        {
            try { statusLabel.Text = message; } catch { /* no-op */ }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
