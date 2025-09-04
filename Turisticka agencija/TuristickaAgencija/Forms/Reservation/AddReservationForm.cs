using System.ComponentModel;
using TuristickaAgencija.Models;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns;

using PackageModel = TuristickaAgencija.Models.Package;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu rezervacije
    /// </summary>
    public partial class AddReservationForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Reservation? Reservation { get; private set; }
        
        private readonly bool _isEditMode;
        private readonly ClientRepository _clientRepository;
        private readonly PackageRepository _packageRepository;
        private List<Client> _clients;
        private List<Package> _packages;

        public AddReservationForm(Reservation? reservation = null)
        {
            InitializeComponent();
            
            _isEditMode = reservation != null;
            Reservation = reservation;
            
            // Initialize repositories
            var config = ConfigurationManager.Instance;
            var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _clientRepository = new ClientRepository(dbConnection);
            _packageRepository = new PackageRepository(dbConnection);
            
            _clients = new List<Client>();
            _packages = new List<Package>();
            
            InitializeForm();
            LoadDataAsync();
            
            if (_isEditMode && Reservation != null)
            {
                LoadReservationData();
            }
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Izmeni rezervaciju" : "Nova rezervacija";
            this.Size = new Size(560, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            // Set default values
            dtpDatumRezervacije.Value = DateTime.Now;
            dtpDatumPutovanja.Value = DateTime.Now.AddDays(7);
            nudBrojPutnika.Value = 1;
            cmbStatus.SelectedIndex = 0; // Aktivna
        }

        private async void LoadDataAsync()
        {
            try
            {
                // Load clients
                var clients = await _clientRepository.GetAllAsync();
                _clients = clients.ToList();
                
                cmbClient.DataSource = _clients;
                cmbClient.DisplayMember = "FullName";
                cmbClient.ValueMember = "Id";
                
                // Load packages
                var packages = await _packageRepository.GetAllAsync();
                _packages = packages.ToList();
                
                cmbPackage.DataSource = _packages;
                cmbPackage.DisplayMember = "Naziv";
                cmbPackage.ValueMember = "Id";
                
                // Update package info when selection changes
                cmbPackage.SelectedIndexChanged += CmbPackage_SelectedIndexChanged;
                
                if (cmbPackage.Items.Count > 0)
                {
                    cmbPackage.SelectedIndex = 0;
                    UpdatePackageInfo();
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

            // Set client
            var client = _clients.FirstOrDefault(c => c.Id == Reservation.ClientId);
            if (client != null)
            {
                cmbClient.SelectedItem = client;
            }
            
            // Set package
            var package = _packages.FirstOrDefault(p => p.Id == Reservation.PackageId);
            if (package != null)
            {
                cmbPackage.SelectedItem = package;
            }
            
            dtpDatumRezervacije.Value = Reservation.DatumRezervacije;
            dtpDatumPutovanja.Value = Reservation.DatumPutovanja;
            nudBrojPutnika.Value = Reservation.BrojPutnika;
            nudUkupnaCena.Value = Reservation.UkupnaCena;
            cmbStatus.SelectedItem = Reservation.Status;
            txtNapomene.Text = Reservation.Napomene;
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
                lblPackageInfo.Text = $"Tip: {selectedPackage.VrstaPaketa}\n" +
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
            if (ValidateInput())
            {
                try
                {
                    if (_isEditMode && Reservation != null)
                    {
                        // Update existing reservation
                        UpdateReservationData();
                    }
                    else
                    {
                        // Create new reservation
                        CreateNewReservation();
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
        }

        private void UpdateReservationData()
        {
            if (Reservation == null) return;

            Reservation.ClientId = (int)cmbClient.SelectedValue;
            Reservation.PackageId = (int)cmbPackage.SelectedValue;
            Reservation.DatumRezervacije = dtpDatumRezervacije.Value;
            Reservation.DatumPutovanja = dtpDatumPutovanja.Value;
            Reservation.BrojPutnika = (int)nudBrojPutnika.Value;
            Reservation.UkupnaCena = nudUkupnaCena.Value;
            Reservation.Status = cmbStatus.SelectedItem?.ToString() ?? "Aktivna";
            Reservation.Napomene = txtNapomene.Text.Trim();
        }

        private void CreateNewReservation()
        {
            Reservation = new Reservation
            {
                ClientId = (int)cmbClient.SelectedValue,
                PackageId = (int)cmbPackage.SelectedValue,
                DatumRezervacije = dtpDatumRezervacije.Value,
                DatumPutovanja = dtpDatumPutovanja.Value,
                BrojPutnika = (int)nudBrojPutnika.Value,
                UkupnaCena = nudUkupnaCena.Value,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Aktivna",
                Napomene = txtNapomene.Text.Trim()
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
                var errorMessage = "Molimo vas da ispravite sledeće greške:\n\n" + 
                                 string.Join("\n", errors);
                MessageBox.Show(errorMessage, "Validacija", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}
