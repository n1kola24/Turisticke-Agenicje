using TuristickaAgencija.Models;

namespace TuristickaAgencija.Forms
{
    public partial class AddDestinationForm : Form
    {
        public Destination? Destination { get; private set; }

        public AddDestinationForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text) || string.IsNullOrWhiteSpace(txtZemlja.Text))
            {
                MessageBox.Show("Naziv i zemlja su obavezni!", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Destination = new Destination
            {
                Naziv = txtNaziv.Text.Trim(),
                Zemlja = txtZemlja.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                Opis = txtOpis.Text.Trim(),
                Popularna = chkPopularna.Checked,
            };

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
