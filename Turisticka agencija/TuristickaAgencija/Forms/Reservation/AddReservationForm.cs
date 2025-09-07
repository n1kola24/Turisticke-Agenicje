using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.UI;
using TuristickaAgencija.Patterns.Decorator;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Dodavanje/izmena rezervacije – isti vizuelni stil kao Client/Package forme.
    /// Tema (dark/light) ide preko dekoratora: ThemeManager.Instance.ApplyCurrentTheme(this)
    /// </summary>
    public partial class AddReservationForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Reservation? Reservation { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade _facade;

        private List<Client> _clients = new();
        private List<Package> _packages = new();

        public AddReservationForm(ITravelAgencyFacade facade, Reservation? reservation = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = reservation != null;
            Reservation = reservation;

            // Tema isključivo preko dekoratora
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            // ImiTheme kozmetika (nema ThemeChanged eventa)
            try
            {
                ImiTheme.Apply(this);
                ImiTheme.StyleHeaderLabel(lblHeader);
                ImiTheme.Highlight(lblClient);
                ImiTheme.Highlight(lblPackage);
                ImiTheme.Highlight(lblDatumRez);
                ImiTheme.Highlight(lblDatumPut);
                ImiTheme.Highlight(lblBrojPutnika);
                ImiTheme.Highlight(lblUkupnaCena);
                ImiTheme.Highlight(lblStatus);
                ImiTheme.Highlight(lblNapomene);

                ImiTheme.Input(cmbClient, cmbPackage, dtpDatumRezervacije, dtpDatumPutovanja,
                               nudBrojPutnika, nudUkupnaCena, cmbStatus, txtNapomene);

                ImiTheme.StylePrimary(btnSave);
                ImiTheme.StyleSecondary(btnCancel);

                groupBoxPackageInfo.Font = ImiTheme.GetBaseFont(9.5f, FontStyle.Bold);
            }
            catch { /* no-op */ }

            InitializeForm();
            ArrangeLayout();
            LoadDataAsync();

            Resize += (_, __) => ArrangeLayout();
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni rezervaciju" : "Nova rezervacija";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(720, 580);

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            // default vrednosti
            dtpDatumRezervacije.Value = DateTime.Now;
            dtpDatumPutovanja.Value = DateTime.Now.AddDays(7);
            nudBrojPutnika.Value = 1;
            nudUkupnaCena.ReadOnly = true;

            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.SelectedIndex = 0; // Aktivna

            cmbPackage.SelectedIndexChanged += (_, __) => { UpdatePackageInfo(); CalculateTotalPrice(); };
            nudBrojPutnika.ValueChanged     += (_, __) => { CalculateTotalPrice(); };
        }

        /// <summary>Responsivno poravnanje – kao na ClientForm/PackageForm.</summary>
        private void ArrangeLayout()
        {
            int mx = 16;          // spoljne margine
            int gapSm = 8;        // mali razmak
            int gapMd = 12;       // srednji razmak

            int y = lblHeader.Bottom + gapMd;

            // Izmeri najširi label iz leve kolone
            int labelW = new[] {
                lblClient.PreferredWidth, lblPackage.PreferredWidth, lblDatumRez.PreferredWidth,
                lblDatumPut.PreferredWidth, lblBrojPutnika.PreferredWidth, lblUkupnaCena.PreferredWidth,
                lblStatus.PreferredWidth, lblNapomene.PreferredWidth
            }.Max() + 4;

            int inputLeft = mx + labelW + 14;
            int rightMargin = mx;

            // širine inputa
            int inputW = Math.Max(260, ClientSize.Width - inputLeft - rightMargin - 16);

            // red 1
            lblClient.Location = new Point(mx, y + 4);
            cmbClient.Location = new Point(inputLeft, y);
            cmbClient.Width = inputW;

            // red 2
            y = cmbClient.Bottom + gapSm;
            lblPackage.Location = new Point(mx, y + 4);
            cmbPackage.Location = new Point(inputLeft, y);
            cmbPackage.Width = inputW;

            // group box info
            y = cmbPackage.Bottom + gapSm;
            groupBoxPackageInfo.Location = new Point(mx, y);
            groupBoxPackageInfo.Size = new Size(ClientSize.Width - 2 * mx, 110);
            lblPackageInfo.Location = new Point(10, 22);
            lblPackageInfo.Size = new Size(groupBoxPackageInfo.Width - 20, groupBoxPackageInfo.Height - 30);

            // datumi/broj/cena/status
            y = groupBoxPackageInfo.Bottom + gapMd;
            lblDatumRez.Location = new Point(mx, y + 4);
            dtpDatumRezervacije.Location = new Point(inputLeft, y);

            y = dtpDatumRezervacije.Bottom + gapSm;
            lblDatumPut.Location = new Point(mx, y + 4);
            dtpDatumPutovanja.Location = new Point(inputLeft, y);

            y = dtpDatumPutovanja.Bottom + gapSm;
            lblBrojPutnika.Location = new Point(mx, y + 4);
            nudBrojPutnika.Location = new Point(inputLeft, y);
            nudBrojPutnika.Width = 100;

            y = nudBrojPutnika.Bottom + gapSm;
            lblUkupnaCena.Location = new Point(mx, y + 4);
            nudUkupnaCena.Location = new Point(inputLeft, y);
            nudUkupnaCena.Width = 140;

            y = nudUkupnaCena.Bottom + gapSm;
            lblStatus.Location = new Point(mx, y + 4);
            cmbStatus.Location = new Point(inputLeft, y);
            cmbStatus.Width = 160;

            // napomene (široko)
            y = cmbStatus.Bottom + gapSm;
            lblNapomene.Location = new Point(mx, y + 4);
            txtNapomene.Location = new Point(inputLeft, y);
            txtNapomene.Size = new Size(ClientSize.Width - inputLeft - rightMargin, 90);

            // dugmad – dole desno
            int btnY = txtNapomene.Bottom + gapMd;
            btnCancel.Location = new Point(ClientSize.Width - rightMargin - btnCancel.Width, btnY);
            btnSave.Location   = new Point(btnCancel.Left - gapSm - btnSave.Width, btnY);
        }

        private async void LoadDataAsync()
        {
            try
            {
                // Klijenti
                _clients = (await _facade.GetAllClientsAsync()).ToList();
                var clientItems = _clients
                    .Select(c => new { Id = c.Id, Text = $"{c.Ime} {c.Prezime}".Trim() })
                    .ToList();

                cmbClient.DataSource = clientItems;
                cmbClient.DisplayMember = "Text";
                cmbClient.ValueMember = "Id";

                // Paketi
                _packages = (await _facade.GetAllPackagesAsync()).ToList();
                var packageItems = _packages
                    .Select(p => new { Id = p.Id, Text = p.Naziv })
                    .ToList();

                cmbPackage.DataSource = packageItems;
                cmbPackage.DisplayMember = "Text";
                cmbPackage.ValueMember = "Id";

                if (!_isEditMode) cmbPackage.SelectedIndex = packageItems.Count > 0 ? 0 : -1;

                UpdatePackageInfo();
                CalculateTotalPrice();

                if (_isEditMode && Reservation != null)
                    LoadReservationData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju podataka: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReservationData()
        {
            if (Reservation == null) return;

            // Postavi postojeće vrednosti
            if (_clients.Any())
                cmbClient.SelectedValue = Reservation.ClientId;

            if (_packages.Any())
                cmbPackage.SelectedValue = Reservation.PackageId;

            dtpDatumRezervacije.Value = Reservation.DatumRezervacije == DateTime.MinValue
                ? DateTime.Now : Reservation.DatumRezervacije;
            dtpDatumPutovanja.Value = Reservation.DatumPutovanja == DateTime.MinValue
                ? DateTime.Now.AddDays(7) : Reservation.DatumPutovanja;

            nudBrojPutnika.Value = Math.Max(1, Reservation.BrojPutnika);
            nudUkupnaCena.Value = Reservation.UkupnaCena;
            cmbStatus.SelectedItem = string.IsNullOrWhiteSpace(Reservation.Status) ? "Aktivna" : Reservation.Status;
            txtNapomene.Text = Reservation.Napomene;

            UpdatePackageInfo();
            CalculateTotalPrice();
        }

        private void UpdatePackageInfo()
        {
            if (cmbPackage.SelectedValue is int id)
            {
                var p = _packages.FirstOrDefault(x => x.Id == id);
                if (p != null)
                {
                    lblPackageInfo.Text =
                        $"Tip: {p.VrstaPaketa}\n" +
                        $"Destinacija: {p.Destinacija}\n" +
                        $"Cena po osobi: {p.Cena:N2} RSD\n" +
                        $"Broj dana: {p.BrojDana}";
                    return;
                }
            }
            lblPackageInfo.Text = "Izaberite paket za više informacija.";
        }

        private void CalculateTotalPrice()
        {
            if (cmbPackage.SelectedValue is int id)
            {
                var p = _packages.FirstOrDefault(x => x.Id == id);
                if (p != null)
                {
                    nudUkupnaCena.Value = p.Cena * nudBrojPutnika.Value;
                    return;
                }
            }
            nudUkupnaCena.Value = 0;
        }

        private bool ValidateInput(out string? error)
        {
            var errs = new List<string>();
            if (cmbClient.SelectedValue == null) errs.Add("Klijent je obavezan.");
            if (cmbPackage.SelectedValue == null) errs.Add("Paket je obavezan.");
            if (dtpDatumPutovanja.Value <= dtpDatumRezervacije.Value)
                errs.Add("Datum putovanja mora biti nakon datuma rezervacije.");
            if (nudBrojPutnika.Value <= 0) errs.Add("Broj putnika mora biti pozitivan.");
            if (nudUkupnaCena.Value <= 0) errs.Add("Ukupna cena mora biti pozitivna.");
            if (cmbStatus.SelectedItem == null) errs.Add("Status je obavezan.");

            error = errs.Any() ? string.Join("\n", errs) : null;
            return error == null;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out var msg))
            {
                MessageBox.Show("Molimo ispravite sledeće greške:\n\n" + msg,
                                "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_isEditMode && Reservation != null)
                {
                    // Update
                    FillReservationFromUI(Reservation);
                    Reservation = await _facade.UpdateReservationAsync(Reservation);
                }
                else
                {
                    // Create
                    var nova = new Reservation();
                    FillReservationFromUI(nova);
                    Reservation = await _facade.AddReservationAsync(nova);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju rezervacije: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillReservationFromUI(Reservation r)
        {
            r.ClientId = (int)cmbClient.SelectedValue;
            r.PackageId = (int)cmbPackage.SelectedValue;
            r.DatumRezervacije = dtpDatumRezervacije.Value;
            r.DatumPutovanja = dtpDatumPutovanja.Value;
            r.BrojPutnika = (int)nudBrojPutnika.Value;
            r.UkupnaCena = nudUkupnaCena.Value;
            r.Status = cmbStatus.SelectedItem?.ToString() ?? "Aktivna";
            r.Napomene = txtNapomene.Text.Trim();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
