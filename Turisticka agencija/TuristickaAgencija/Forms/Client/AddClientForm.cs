using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.UI;                    // ImiTheme
using TuristickaAgencija.Patterns.Decorator;    // ThemeManager
using TuristickaAgencija.Patterns.FormState;    // Memento Pattern

namespace TuristickaAgencija.Forms
{
    public partial class AddClientForm : Form, IFormStateOriginator
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Client? Client { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade _facade;
        
        // Memento Pattern fields
        private readonly FormStateCaretaker _stateCaretaker;
        private readonly Dictionary<string, string> _fieldMappings;
        private System.Windows.Forms.Timer? _saveTimer;

        private bool _suppressMemento = false;
        
        // Debug output method
        private void DebugLog(string message)
        {
            Debug.WriteLine(message);
            // Also try to write to Output Window
            try
            {
                System.Diagnostics.Debugger.Log(0, "Memento", message + Environment.NewLine);
            }
            catch { }
        }

        public AddClientForm(ITravelAgencyFacade facade, Client? client = null)
        {
            InitializeComponent();

            _facade     = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = client != null;
            Client      = client;
            
            // Initialize Memento Pattern
            _stateCaretaker = new FormStateCaretaker(10); // Max 10 states
            _fieldMappings = new Dictionary<string, string>
            {
                { "txtIme", "Ime" },
                { "txtPrezime", "Prezime" },
                { "txtBrojPasosa", "BrojPasosa" },
                { "dateTimePicker", "DatumRodjenja" },
                { "txtEmail", "Email" },
                { "txtBrojTelefona", "BrojTelefona" }
            };

            InitializeForm();

            // 1) Tema → provera dark/light
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }
            bool preferDark = IsDark(this.BackColor);

            // 2) IMIEvent stil
            ApplyImiEventBase();

            // 3) Paleta
            if (preferDark) ApplyDarkPalette();
            else            ApplyLightPalette();

            SetButtonCaptions();
            ArrangeLayout();
            Resize += (_, __) => ArrangeLayout();

            // Ako želiš dark DateTimePicker, koristi helper:
            // ReplaceWithDarkDateTimePicker();

            if (_isEditMode && Client != null)
                LoadClientData();
            else
            {
                dateTimePicker.MaxDate = DateTime.Today.AddDays(-1);
                dateTimePicker.Value   = new DateTime(2003, 1, 1);
            }

            SaveCurrentState();
            SetupStateSaving();
        }

        private void InitializeForm()
        {
            Text            = _isEditMode ? "Izmeni klijenta" : "Dodaj novog klijenta";
            Size            = new Size(560, 520);
            MinimumSize     = new Size(560, 520);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            MinimizeBox     = false;
            Padding         = new Padding(12);

            // UX: Enter samo tabuje; Esc otkazuje
            AcceptButton = null;
            CancelButton = btnCancel;
            KeyPreview  = true;

            dateTimePicker.MaxDate      = DateTime.Today.AddDays(-1);
            dateTimePicker.Format       = DateTimePickerFormat.Custom;
            dateTimePicker.CustomFormat = "dd.MM.yyyy.";
        }

        // Ako želiš DarkDateTimePicker varijantu, bezbedna zamena:
        private void ReplaceWithDarkDateTimePicker()
        {
            var old = dateTimePicker;
            var dark = new TuristickaAgencija.UI.DarkDateTimePicker
            {
                Name         = old.Name,
                Location     = old.Location,
                Size         = old.Size,
                Anchor       = old.Anchor,
                Format       = old.Format,
                CustomFormat = old.CustomFormat,
                MaxDate      = old.MaxDate,
                Value        = old.Value
            };

            this.Controls.Remove(old);
            dateTimePicker = dark;
            this.Controls.Add(dateTimePicker);
            dateTimePicker.BringToFront();
        }

        // =============== Tema i stil ===============

        private void ApplyImiEventBase()
        {
            ImiTheme.Apply(this);

            headerPanel.BackColor = ImiTheme.Primary;
            lblHeader.ForeColor   = Color.White;
            lblHeader.Font        = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            ImiTheme.StylePrimary(btnSave);
            ImiTheme.StyleSecondary(btnCancel);

            foreach (var lbl in new[] { labelIme, labelPrezime, labelBrojPasosa, labelDatumRodjenja, labelEmail, labelBrojTelefona })
                ImiTheme.Highlight(lbl);

            foreach (var tb in new[] { txtIme, txtPrezime, txtBrojPasosa, txtEmail, txtBrojTelefona })
                tb.BorderStyle = BorderStyle.FixedSingle;
        }

        private void ApplyDarkPalette()
        {
            this.BackColor         = Color.FromArgb(33, 37, 43);
            footerPanel.BackColor  = Color.FromArgb(41, 45, 52);

            Color textLight        = Color.Gainsboro;
            foreach (var lbl in new[] { labelIme, labelPrezime, labelBrojPasosa, labelDatumRodjenja, labelEmail, labelBrojTelefona })
                lbl.ForeColor = textLight;

            Color boxBg            = Color.FromArgb(52, 56, 63);
            foreach (var tb in new[] { txtIme, txtPrezime, txtBrojPasosa, txtEmail, txtBrojTelefona })
            {
                tb.BackColor = boxBg;
                tb.ForeColor = textLight;
            }

            dateTimePicker.BackColor               = boxBg;
            dateTimePicker.ForeColor               = textLight;
            dateTimePicker.CalendarMonthBackground = Color.FromArgb(45, 48, 54);
            dateTimePicker.CalendarForeColor       = textLight;
            dateTimePicker.CalendarTitleBackColor  = Color.FromArgb(30, 33, 38);
            dateTimePicker.CalendarTitleForeColor  = Color.White;
            dateTimePicker.CalendarTrailingForeColor = Color.DimGray;

            foreach (var b in new[] { btnSave, btnCancel })
            {
                b.UseVisualStyleBackColor = false;
                b.FlatStyle = FlatStyle.Flat;
            }
        }

        private void ApplyLightPalette()
        {
            this.BackColor        = Color.FromArgb(245, 247, 250);
            footerPanel.BackColor = Color.FromArgb(238, 241, 245);
        }

        private static bool IsDark(Color c)
        {
            double L = (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
            return L < 0.5;
        }

        private void SetButtonCaptions()
        {
            btnSave.Text   = _isEditMode ? "💾 Sačuvaj" : "➕ Dodaj";
            btnCancel.Text = "❌ Otkaži";
            lblHeader.Text = _isEditMode ? "✏️ Izmeni klijenta" : "➕ Dodaj klijenta";
        }

        // =============== Raspored ===============

        private void ArrangeLayout()
        {
            int mx    = 24;
            int gapMd = 12;

            int contentW = ClientSize.Width - mx * 2;
            int colW     = (contentW - gapMd) / 2;

            int y = headerPanel.Bottom + gapMd;

            // Leva kolona
            labelIme.Location        = new Point(mx, y);
            txtIme.Location          = new Point(mx, labelIme.Bottom + 4);
            txtIme.Width             = colW;

            labelBrojPasosa.Location = new Point(mx, txtIme.Bottom + gapMd);
            txtBrojPasosa.Location   = new Point(mx, labelBrojPasosa.Bottom + 4);
            txtBrojPasosa.Width      = colW;

            labelEmail.Location      = new Point(mx, txtBrojPasosa.Bottom + gapMd);
            txtEmail.Location        = new Point(mx, labelEmail.Bottom + 4);
            txtEmail.Width           = colW;

            // Desna kolona
            int rightX = mx + colW + gapMd;

            labelPrezime.Location       = new Point(rightX, y);
            txtPrezime.Location         = new Point(rightX, labelPrezime.Bottom + 4);
            txtPrezime.Width            = colW;

            labelDatumRodjenja.Location = new Point(rightX, txtPrezime.Bottom + gapMd);
            dateTimePicker.Location     = new Point(rightX, labelDatumRodjenja.Bottom + 4);
            dateTimePicker.Width        = colW;

            labelBrojTelefona.Location  = new Point(rightX, dateTimePicker.Bottom + gapMd);
            txtBrojTelefona.Location    = new Point(rightX, labelBrojTelefona.Bottom + 4);
            txtBrojTelefona.Width       = colW;

            // Footer dugmad
            int btnY = (footerPanel.Height - btnSave.Height) / 2;
            btnCancel.Location = new Point(footerPanel.Width - mx - btnCancel.Width, btnY);
            btnSave.Location   = new Point(btnCancel.Left - 12 - btnSave.Width,   btnY);

            btnSave.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        // =============== UX taste ===============
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            if (keyData == (Keys.Control | Keys.Enter) || keyData == (Keys.Control | Keys.S))
            {
                btnSave.PerformClick();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                btnCancel.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // =============== Podaci ===============
        private void LoadClientData()
        {
            if (Client == null) return;

            txtIme.Text          = Client.Ime;
            txtPrezime.Text      = Client.Prezime;
            txtBrojPasosa.Text   = Client.BrojPasosa;
            dateTimePicker.Value = Client.DatumRodjenja;
            txtEmail.Text        = Client.Email;
            txtBrojTelefona.Text = Client.BrojTelefona;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var ime           = txtIme.Text.Trim();
                var prezime       = txtPrezime.Text.Trim();
                var brojPasosa    = (txtBrojPasosa.Text ?? string.Empty).Trim();
                var datumRodjenja = dateTimePicker.Value.Date;
                var email         = txtEmail.Text.Trim();
                var telefon       = txtBrojTelefona.Text.Trim();

                var excludeId      = _isEditMode && Client != null ? Client.Id : (int?)null;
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
                    Client.Ime           = ime;
                    Client.Prezime       = prezime;
                    Client.BrojPasosa    = brojPasosa;
                    Client.DatumRodjenja = datumRodjenja;
                    Client.Email         = email;
                    Client.BrojTelefona  = telefon;

                    Client = await _facade.UpdateClientAsync(Client);
                }
                else
                {
                    var novi = new Client
                    {
                        Ime = ime,
                        Prezime = prezime,
                        BrojPasosa = brojPasosa,
                        DatumRodjenja = datumRodjenja,
                        Email = email,
                        BrojTelefona = telefon,
                        DatumRegistracije = DateTime.Now
                    };

                    Client = await _facade.AddClientAsync(novi);
                }

                // markiraj uspeh, pa zatvori – sprečava "lažni error"
                this.Tag = Client;
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }
            catch (Exception ex)
            {
                // ako smo već označili uspeh, ne prikazuj error
                if (this.DialogResult == DialogResult.OK) return;

                MessageBox.Show($"Greška pri čuvanju klijenta: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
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
                MessageBox.Show(
                    "Molimo vas da ispravite sledeće greške:\n\n" + string.Join("\n", errors),
                    "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try { return new System.Net.Mail.MailAddress(email).Address == email; }
            catch { return false; }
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
            var p = txtBrojPasosa.Text.Trim();
            if (!string.IsNullOrWhiteSpace(p) && (p.Length < 6 || p.Length > 20))
            {
                MessageBox.Show("Broj pasoša mora imati između 6 i 20 karaktera.",
                                "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBrojPasosa.Focus();
            }
        }

        #region Memento Pattern Implementation

        public IFormStateMemento CreateMemento()
        {
            var state = GetCurrentState();
            return new FormStateMemento(state, $"Stanje forme - {DateTime.Now:HH:mm:ss}");
        }

        public void RestoreFromMemento(IFormStateMemento memento)
        {
            // Ne zovi direktno helper – idi preko SetState koji gasi snimanje
            SetState(memento.GetState());
        }

        public Dictionary<string, object> GetCurrentState()
        {
            var state = FormStateHelper.ExtractFormState(this, _fieldMappings);
            DebugLog($"📋 Trenutno stanje: {string.Join(", ", state.Select(kvp => $"{kvp.Key}={kvp.Value}"))}");
            return state;
        }

        public void SetState(Dictionary<string, object> state)
        {
            _suppressMemento = true;
            try
            {
                DebugLog($"🔄 Postavljanje stanja: {string.Join(", ", state.Select(kvp => $"{kvp.Key}={kvp.Value}"))}");
                FormStateHelper.RestoreFormState(this, state, _fieldMappings);
            }
            finally
            {
                _suppressMemento = false;
            }
        }

        public void SaveCurrentState()
        {
            if (_suppressMemento) return; // ⬅️ ključna linija
            var memento = CreateMemento();
            _stateCaretaker.SaveState(memento);
            DebugLog($"💾 Sačuvano stanje: {memento.Description} - Polja: {string.Join(", ", memento.FieldNames)}");
        }

        public bool UndoState()
        {
            var memento = _stateCaretaker.Undo();
            if (memento != null)
            {
                DebugLog($"↩️ Undo: {memento.Description} - Polja: {string.Join(", ", memento.FieldNames)}");
                RestoreFromMemento(memento);
                return true;
            }
            DebugLog("❌ Undo: Nema dostupnih stanja");
            return false;
        }

        public bool RedoState()
        {
            var memento = _stateCaretaker.Redo();
            if (memento != null)
            {
                DebugLog($"↪️ Redo: {memento.Description} - Polja: {string.Join(", ", memento.FieldNames)}");
                RestoreFromMemento(memento);
                return true;
            }
            DebugLog("❌ Redo: Nema dostupnih stanja");
            return false;
        }

        public bool CanUndo => _stateCaretaker.CanUndo;
        public bool CanRedo => _stateCaretaker.CanRedo;

        private void SetupStateSaving()
        {
            // Save state every 2 seconds (with debouncing)
            _saveTimer = new System.Windows.Forms.Timer { Interval = 2000 }; // 2 SEKUNDE!
            _saveTimer.Tick += (s, e) => {
                _saveTimer.Stop();
                SaveCurrentState();
                DebugLog($"🔄 Automatsko čuvanje stanja (svake 2s) - Undo: {_stateCaretaker.UndoCount}, Redo: {_stateCaretaker.RedoCount}");
            };

            // Restart timer on text change (debouncing)
            txtIme.TextChanged += (s, e) => { 
                _saveTimer.Stop(); 
                _saveTimer.Start(); 
                DebugLog($"📝 txtIme.TextChanged: '{txtIme.Text}' - Timer restartovan");
            };
            txtPrezime.TextChanged += (s, e) => { _saveTimer.Stop(); _saveTimer.Start(); };
            txtBrojPasosa.TextChanged += (s, e) => { _saveTimer.Stop(); _saveTimer.Start(); };
            txtEmail.TextChanged += (s, e) => { _saveTimer.Stop(); _saveTimer.Start(); };
            txtBrojTelefona.TextChanged += (s, e) => { _saveTimer.Stop(); _saveTimer.Start(); };
            dateTimePicker.ValueChanged += (s, e) => { _saveTimer.Stop(); _saveTimer.Start(); };
        }

        #endregion

        #region Undo/Redo Event Handlers

        private void btnUndo_Click(object sender, EventArgs e)
        {
            DebugLog($"🔍 Undo kliknut - CanUndo: {CanUndo}, UndoCount: {_stateCaretaker.UndoCount}");
            if (UndoState())
            {
                MessageBox.Show("Stanje forme je vraćeno na prethodno.", 
                    "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Nema dostupnih stanja za vraćanje.", 
                    "Undo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            DebugLog($"🔍 Redo kliknut - CanRedo: {CanRedo}, RedoCount: {_stateCaretaker.RedoCount}");
            if (RedoState())
            {
                MessageBox.Show("Stanje forme je vraćeno na sledeće.", 
                    "Redo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Nema dostupnih stanja za ponavljanje.", 
                    "Redo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion
    }
}
