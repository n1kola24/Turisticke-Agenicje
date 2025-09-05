using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu rezervacije (preko ITravelAgencyFacade)
    /// </summary>
    public partial class AddReservationForm : Form
    {
        private readonly ITravelAgencyFacade _facade;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Reservation? Reservation { get; private set; }

        private readonly bool _isEditMode;
        private List<Client> _clients = new();
        private List<Package> _packages = new();

        // ⬇️ sada prima facade i opciono postojeću rezervaciju
        public AddReservationForm(ITravelAgencyFacade facade, Reservation? reservation = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = reservation != null;
            Reservation = reservation;

            InitializeForm();
            LoadDataAsync(); // async bind klijenata/paketa; kod edit-a selekcija se radi nakon učitavanja
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Izmeni rezervaciju" : "Nova rezervacija";
            this.Size = new Size(560, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // UX: onemogući slobodan unos
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // Podrazumevane vrednosti
            dtpDatumRezervacije.Value = DateTime.Now;
            dtpDatumPutovanja.Value = DateTime.Now.AddDays(7);
            nudBrojPutnika.Value = 1;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0; // npr. "Aktivna"

            // Reaguj na promene
            cmbPackage.SelectedIndexChanged += CmbPackage_SelectedIndexChanged;
            nudBrojPutnika.ValueChanged += nudBrojPutnika_ValueChanged;
        }

        private async void LoadDataAsync()
        {
            try
            {
                // Učitaj klijente i pakete u pozadini
                var clientsTask = Task.Run(() => (_facade.GetAllClients() ?? Enumerable.Empty<Client>()).ToList());
                var packagesTask = Task.Run(() => (_facade.GetAllPackages() ?? Enumerable.Empty<Package>()).ToList());

                await Task.WhenAll(clientsTask, packagesTask);

                _clients = clientsTask.Result;
                _packages = packagesTask.Result;

                // Bind klijenti
                cmbClient.DataSource = null;
                cmbClient.DataSource = _clients;
                cmbClient.DisplayMember = "FullName"; // ili prilagodi (npr. custom ToString) ako nema polja
                cmbClient.ValueMember = nameof(Client.Id);

                // Bind paketi
                cmbPackage.DataSource = null;
                cmbPackage.DataSource = _packages;
                cmbPackage.DisplayMember = nameof(Package.Naziv);
                cmbPackage.ValueMember = nameof(Package.Id);

                // Selektuj vrednosti
                if (_isEditMode && Reservation != null)
                {
                    LoadReservationData(); // sad je bezbedno — liste su učitane
                }
                else
                {
                    if (cmbPackage.Items.Count > 0) cmbPackage.SelectedIndex = 0;
                    UpdatePackageInfo();
                    CalculateTotalPrice();
                }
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

            // Klijent
            var clientIdx = _clients.FindIndex(c => c.Id == Reservation.ClientId);
            if (clientIdx >= 0) cmbClient.SelectedIndex = clientIdx;

            // Paket
            var packageIdx = _packages.FindIndex(p => p.Id == Reservation.PackageId);
            if (packageIdx >= 0) cmbPackage.SelectedIndex = packageIdx;

            dtpDatumRezervacije.Value = Reservation.DatumRezervacije;
            dtpDatumPutovanja.Value = Reservation.DatumPutovanja;
            nudBrojPutnika.Value = Reservation.BrojPutnika;
            nudUkupnaCena.Value = Reservation.UkupnaCena;
            cmbStatus.SelectedItem = Reservation.Status;
            txtNapomene.Text = Reservation.Napomene;

            UpdatePackageInfo();
        }

        private void CmbPackage_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdatePackageInfo();
            CalculateTotalPrice();
        }

        private void UpdatePackageInfo()
        {
            if (cmbPackage.SelectedItem is Package selectedPackage)
            {
                lblPackageInfo.Text =
                    $"Tip: {selectedPackage.VrstaPaketa}\n" +
                    $"Destinacija: {selectedPackage.Destinacija}\n" +
                    $"Cena po osobi: {selectedPackage.Cena:N2} RSD\n" +
                    $"Broj dana: {selectedPackage.BrojDana}";
            }
            else
            {
                lblPackageInfo.Text = "Izaberite paket za više informacija.";
            }
        }

        private void nudBrojPutnika_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            if (cmbPackage.SelectedItem is Package selectedPackage)
            {
                var totalPrice = selectedPackage.Cena * nudBrojPutnika.Value;
                nudUkupnaCena.Value = totalPrice;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isEditMode && Reservation != null)
                {
                    // Update postojeće rezervacije
                    UpdateReservationData(Reservation);
                    _facade.UpdateReservation(Reservation); // ⬅️ snimi kroz facade
                }
                else
                {
                    // Kreiraj novu i snimi
                    var nova = BuildReservationFromUI();
                    Reservation = _facade.AddReservation(nova); // ⬅️ vrati sa Id-jem
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju rezervacije: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateReservationData(Reservation r)
        {
            r.ClientId         = Convert.ToInt32(cmbClient.SelectedValue);
            r.PackageId        = Convert.ToInt32(cmbPackage.SelectedValue);
            r.DatumRezervacije = dtpDatumRezervacije.Value;
            r.DatumPutovanja   = dtpDatumPutovanja.Value;
            r.BrojPutnika      = (int)nudBrojPutnika.Value;
            r.UkupnaCena       = nudUkupnaCena.Value;
            r.Status           = cmbStatus.SelectedItem?.ToString() ?? "Aktivna";
            r.Napomene         = txtNapomene.Text.Trim();
        }

        private Reservation BuildReservationFromUI()
        {
            return new Reservation
            {
                ClientId         = Convert.ToInt32(cmbClient.SelectedValue),
                PackageId        = Convert.ToInt32(cmbPackage.SelectedValue),
                DatumRezervacije = dtpDatumRezervacije.Value,
                DatumPutovanja   = dtpDatumPutovanja.Value,
                BrojPutnika      = (int)nudBrojPutnika.Value,
                UkupnaCena       = nudUkupnaCena.Value,
                Status           = cmbStatus.SelectedItem?.ToString() ?? "Aktivna",
                Napomene         = txtNapomene.Text.Trim()
            };
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (cmbClient.SelectedItem == null)
                errors.Add("Klijent je obavezan.");

            if (cmbPackage.SelectedItem == null)
                errors.Add("Paket je obavezan.");

            if (dtpDatumPutovanja.Value <= dtpDatumRezervacije.Value)
                errors.Add("Datum putovanja mora biti nakon datuma rezervacije.");

            if (nudBrojPutnika.Value <= 0)
                errors.Add("Broj putnika mora biti pozitivan.");

            if (nudUkupnaCena.Value <= 0)
                errors.Add("Ukupna cena mora biti pozitivna.");

            if (cmbStatus.SelectedItem == null)
                errors.Add("Status je obavezan.");

            if (errors.Any())
            {
                var msg = "Molimo vas da ispravite sledeće greške:\n\n" + string.Join("\n", errors);
                MessageBox.Show(msg, "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
