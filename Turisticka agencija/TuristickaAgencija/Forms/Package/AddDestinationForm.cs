using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns.Decorator; // ThemeManager

namespace TuristickaAgencija.Forms
{
    public partial class AddDestinationForm : Form
    {
        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade? _facade;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Destination? DestinationEntity { get; private set; }

        // Preporučen ctor
        public AddDestinationForm(ITravelAgencyFacade facade, Destination? destination = null)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _isEditMode = destination != null;
            DestinationEntity = destination;

            InitializeForm();
            ApplyTheme();

            if (_isEditMode && DestinationEntity != null)
                LoadDestinationData();
        }

        // Kompatibilni ctor (bez facade-a)
        public AddDestinationForm(Destination? destination = null)
        {
            InitializeComponent();

            _facade = null;
            _isEditMode = destination != null;
            DestinationEntity = destination;

            InitializeForm();
            ApplyTheme();

            if (_isEditMode && DestinationEntity != null)
                LoadDestinationData();
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni destinaciju" : "Dodaj destinaciju";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private void ApplyTheme()
        {
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            headerPanel.BackColor = Color.FromArgb(58, 88, 126);
            lblHeader.ForeColor = Color.White;
            footerPanel.BackColor = Color.FromArgb(36, 44, 54);

            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void LoadDestinationData()
        {
            if (DestinationEntity == null) return;

            txtNaziv.Text = DestinationEntity.Naziv;
            txtZemlja.Text = DestinationEntity.Zemlja;
            txtRegion.Text = DestinationEntity.Region ?? string.Empty;
            txtOpis.Text = DestinationEntity.Opis ?? string.Empty;
            chkPopularna.Checked = DestinationEntity.Popularna;
        }

        private bool ValidateInput(out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
                error = "Naziv je obavezan.";
            else if (string.IsNullOrWhiteSpace(txtZemlja.Text))
                error = "Zemlja je obavezna.";

            if (!string.IsNullOrEmpty(error))
            {
                MessageBox.Show(error, "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out _)) return;

            try
            {
                if (_isEditMode && DestinationEntity != null)
                {
                    DestinationEntity.Naziv = txtNaziv.Text.Trim();
                    DestinationEntity.Zemlja = txtZemlja.Text.Trim();
                    DestinationEntity.Region = txtRegion.Text.Trim();
                    DestinationEntity.Opis = txtOpis.Text.Trim();
                    DestinationEntity.Popularna = chkPopularna.Checked;

                    if (_facade != null)
                        DestinationEntity = await _facade.UpdateDestinationAsync(DestinationEntity);
                }
                else
                {
                    var d = new Destination
                    {
                        Naziv = txtNaziv.Text.Trim(),
                        Zemlja = txtZemlja.Text.Trim(),
                        Region = txtRegion.Text.Trim(),
                        Opis = txtOpis.Text.Trim(),
                        Popularna = chkPopularna.Checked
                    };

                    if (_facade != null)
                        d = await _facade.AddDestinationAsync(d);

                    DestinationEntity = d;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri čuvanju destinacije: {ex.Message}", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
