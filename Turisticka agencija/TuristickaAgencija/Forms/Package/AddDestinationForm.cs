using System.ComponentModel;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    public partial class AddDestinationForm : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Destination? DestinationEntity { get; private set; }

        private readonly bool _isEditMode;
        private readonly ITravelAgencyFacade? _facade; // opciono

        // 1) Stari potpis (kompatibilnost)
        public AddDestinationForm(Destination? destination = null)
        {
            InitializeComponent();

            _isEditMode = destination != null;
            DestinationEntity = destination;

            InitializeForm();
            if (_isEditMode && DestinationEntity != null)
                LoadDestinationData();
        }

        // 2) Novi overload: samo facade
        public AddDestinationForm(ITravelAgencyFacade facade) : this((Destination?)null)
        {
            _facade = facade;
        }

        // 3) Novi overload: facade + entity
        public AddDestinationForm(ITravelAgencyFacade facade, Destination? destination) : this(destination)
        {
            _facade = facade;
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni destinaciju" : "Dodaj destinaciju";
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

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) || string.IsNullOrWhiteSpace(txtZemlja.Text))
            {
                MessageBox.Show("Naziv i zemlja su obavezni!", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                    DestinationEntity = new Destination
                    {
                        Naziv = txtNaziv.Text.Trim(),
                        Zemlja = txtZemlja.Text.Trim(),
                        Region = txtRegion.Text.Trim(),
                        Opis = txtOpis.Text.Trim(),
                        Popularna = chkPopularna.Checked
                    };
                    if (_facade != null)
                        DestinationEntity = await _facade.AddDestinationAsync(DestinationEntity);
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
