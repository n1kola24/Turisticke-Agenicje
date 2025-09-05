using System.ComponentModel;
using System.Linq; // zbog .Any()
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za dodavanje/izmenu klijenta (radi preko ITravelAgencyFacade)
    /// </summary>
    public partial class AddClientForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Client? Client { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade _facade;

        public AddClientForm(ITravelAgencyFacade facade, Client? client = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = client != null;
            Client = client;

            InitializeForm();

            if (_isEditMode && Client != null)
            {
                LoadClientData();
            }
            else
            {
                // podesi defaulte za novi unos
                dateTimePicker.MaxDate = DateTime.Today.AddDays(-1);
                dateTimePicker.Value = new DateTime(1995, 1, 1);
            }
        }

        private void InitializeForm()
        {
            this.Text = _isEditMode ? "Izmeni klijenta" : "Dodaj novog klijenta";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // UX sitnice
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            dateTimePicker.MaxDate = DateTime.Today.AddDays(-1);
            dateTimePicker.Format = DateTimePickerFormat.Custom;
            dateTimePicker.CustomFormat = "dd.MM.yyyy.";
        }

        private void LoadClientData()
        {
            if (Client == null) return;

            txtIme.Text = Client.Ime;
            txtPrezime.Text = Client.Prezime;
            txtBrojPasosa.Text = Client.BrojPasosa;
            dateTimePicker.Value = Client.DatumRodjenja;
            txtEmail.Text = Client.Email;
            txtBrojTelefona.Text = Client.BrojTelefona;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var ime = txtIme.Text.Trim();
                var prezime = txtPrezime.Text.Trim();
                var brojPasosa = txtBrojPasosa.Text.Trim();
                var datumRodjenja = dateTimePicker.Value.Date;
                var email = txtEmail.Text.Trim();
                var telefon = txtBrojTelefona.Text.Trim();

                // Provera duplikata pasoša (izuzmi trenutnog klijenta ako edit)
                var excludeId = _isEditMode && Client != null ? Client.Id : (int?)null;
                var passportExists = await _facade.PassportExistsAsync(brojPasosa, excludeId);
                if (passportExists)
                {
                    MessageBox.Show("Broj pasoša već postoji u sistemu.", "Validacija",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBrojPasosa.Focus();
                    txtBrojPasosa.SelectAll();
                    return;
                }

                if (_isEditMode && Client != null)
                {
                    // Update
                    Client.Ime = ime;
                    Client.Prezime = prezime;
                    Client.BrojPasosa = brojPasosa;
                    Client.DatumRodjenja = datumRodjenja;
                    Client.Email = email;
                    Client.BrojTelefona = telefon;

                    Client = await _facade.UpdateClientAsync(Client);
                }
                else
                {
                    // Create
                    var novi = new Client
                    {
                        Ime = ime,
                        Prezime = prezime,
                        BrojPasosa = brojPasosa,
                        DatumRodjenja = datumRodjenja,
                        Email = email,
                        BrojTelefona = telefon,
                        // Pošto tvoj repo inseruje DatumRegistracije iz modela:
                        DatumRegistracije = DateTime.Now
                    };

                    Client = await _facade.AddClientAsync(novi);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju klijenta: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool ValidateInput()
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(txtIme.Text))
                errors.Add("Ime je obavezno polje.");

            if (string.IsNullOrWhiteSpace(txtPrezime.Text))
                errors.Add("Prezime je obavezno polje.");

            if (string.IsNullOrWhiteSpace(txtBrojPasosa.Text))
                errors.Add("Broj pasoša je obavezno polje.");
            else
            {
                var p = txtBrojPasosa.Text.Trim();
                if (p.Length < 6 || p.Length > 20)
                    errors.Add("Broj pasoša mora imati između 6 i 20 karaktera.");
            }

            if (dateTimePicker.Value.Date >= DateTime.Now.Date)
                errors.Add("Datum rođenja mora biti u prošlosti.");

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
                errors.Add("Email je obavezno polje.");
            else if (!IsValidEmail(txtEmail.Text))
                errors.Add("Email adresa nije u validnom formatu.");

            if (string.IsNullOrWhiteSpace(txtBrojTelefona.Text))
                errors.Add("Broj telefona je obavezno polje.");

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

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Email adresa nije u validnom formatu.",
                                "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
            }
        }

        private void txtBrojPasosa_Leave(object sender, EventArgs e)
        {
            var passportNumber = txtBrojPasosa.Text.Trim();
            if (!string.IsNullOrWhiteSpace(passportNumber))
            {
                if (passportNumber.Length < 6 || passportNumber.Length > 20)
                {
                    MessageBox.Show("Broj pasoša mora imati između 6 i 20 karaktera.",
                                    "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtBrojPasosa.Focus();
                }
            }
        }
    }
}
