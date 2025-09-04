using TuristickaAgencija.Models;

namespace TuristickaAgencija.Forms
{
    public partial class AddDestinationForm : Form
    {
        private readonly bool _isEditMode;

        public AddDestinationForm(Destination? destination = null)
        {
            InitializeComponent();
            
            _isEditMode = destination != null;
            if (_isEditMode && destination != null)
            {
                Destination = destination;
                LoadDestinationData();
            }
            
            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = _isEditMode ? "Izmeni destinaciju" : "Dodaj destinaciju";
        }

        private void LoadDestinationData()
        {
            if (Destination == null) return;

            txtNaziv.Text = Destination.Naziv;
            txtZemlja.Text = Destination.Zemlja;
            txtRegion.Text = Destination.Region ?? string.Empty;
            txtOpis.Text = Destination.Opis ?? string.Empty;
            chkPopularna.Checked = Destination.Popularna;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) || string.IsNullOrWhiteSpace(txtZemlja.Text))
            {
                MessageBox.Show("Naziv i zemlja su obavezni!", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isEditMode && Destination != null)
            {
                // Update existing destination
                Destination.Naziv = txtNaziv.Text.Trim();
                Destination.Zemlja = txtZemlja.Text.Trim();
                Destination.Region = txtRegion.Text.Trim();
                Destination.Opis = txtOpis.Text.Trim();
                Destination.Popularna = chkPopularna.Checked;
            }
            else
            {
                // Create new destination
                Destination = new Destination
                {
                    Naziv = txtNaziv.Text.Trim(),
                    Zemlja = txtZemlja.Text.Trim(),
                    Region = txtRegion.Text.Trim(),
                    Opis = txtOpis.Text.Trim(),
                    Popularna = chkPopularna.Checked,
                };
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
