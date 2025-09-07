using System.ComponentModel;
using System.Linq;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

// ostaje alias ako ti treba negde drugde u projektu
using PackageModel = TuristickaAgencija.Models.Package;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu rezervacije (radi preko ITravelAgencyFacade)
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
        private void nudBrojPutnika_ValueChanged(object? sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        public AddReservationForm(ITravelAgencyFacade facade, Reservation? reservation = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = reservation != null;
            Reservation = reservation;

            InitializeForm();
            LoadDataAsync(); // async void; nakon učitavanja pozivamo LoadReservationData() ako je edit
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

            // default vrednosti
            dtpDatumRezervacije.Value = DateTime.Now;
            dtpDatumPutovanja.Value = DateTime.Now.AddDays(7);
            nudBrojPutnika.Value = 1;
            cmbStatus.SelectedIndex = 0; // "Aktivna" u designeru

            // UX: onemogući kucanje u combo-ovima
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;

            // event-i
            cmbPackage.SelectedIndexChanged += CmbPackage_SelectedIndexChanged;
            nudBrojPutnika.ValueChanged += (_, __) => CalculateTotalPrice();
        }

        private async void LoadDataAsync()
        {
            try
            {
                // Klijenti
                _clients = (await _facade.GetAllClientsAsync()).ToList();
                // Ako nemaš Client.FullName, možeš zadržati "Ime Prezime" preko ToString() u modelu
                cmbClient.DataSource = _clients;
                cmbClient.DisplayMember = "FullName"; // pretpostavljeno da postoji
                cmbClient.ValueMember = "Id";

                // Paketi (samo aktivni, već rešava repo)
                _packages = (await _facade.GetAllPackagesAsync()).ToList();
                cmbPackage.DataSource = _packages;
                cmbPackage.DisplayMember = "Naziv";
                cmbPackage.ValueMember = "Id";

                if (_packages.Count > 0)
                {
                    if (!_isEditMode) cmbPackage.SelectedIndex = 0;
                    UpdatePackageInfo();
                }

                // Ako je edit, tek sada kada su liste učitane postavi vrednosti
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

            // Client
            var client = _clients.FirstOrDefault(c => c.Id == Reservation.ClientId);
            if (client != null) cmbClient.SelectedItem = client;

            // Package
            var package = _packages.FirstOrDefault(p => p.Id == Reservation.PackageId);
            if (package != null) cmbPackage.SelectedItem = package;

            // Proveri da li su datumi validni pre postavljanja u DateTimePicker
            dtpDatumRezervacije.Value = Reservation.DatumRezervacije == DateTime.MinValue ? DateTime.Now : Reservation.DatumRezervacije;
            dtpDatumPutovanja.Value = Reservation.DatumPutovanja == DateTime.MinValue ? DateTime.Now.AddDays(7) : Reservation.DatumPutovanja;
            nudBrojPutnika.Value = Math.Max(1, Reservation.BrojPutnika);
            nudUkupnaCena.Value = Reservation.UkupnaCena;
            cmbStatus.SelectedItem = Reservation.Status;
            txtNapomene.Text = Reservation.Napomene;

            UpdatePackageInfo();
            CalculateTotalPrice();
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

        private void CalculateTotalPrice()
        {
            if (cmbPackage.SelectedItem is Package selectedPackage)
            {
                var totalPrice = selectedPackage.Cena * nudBrojPutnika.Value;
                nudUkupnaCena.Value = totalPrice;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                if (_isEditMode && Reservation != null)
                {
                    // Update
                    UpdateReservationDataFromUI(Reservation);
                    Reservation = await _facade.UpdateReservationAsync(Reservation);
                }
                else
                {
                    // Create
                    var nova = new Reservation();
                    UpdateReservationDataFromUI(nova);
                    Reservation = await _facade.AddReservationAsync(nova);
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

        private void UpdateReservationDataFromUI(Reservation r)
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
                MessageBox.Show("Molimo vas da ispravite sledeće greške:\n\n" + string.Join("\n", errors),
                                "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
