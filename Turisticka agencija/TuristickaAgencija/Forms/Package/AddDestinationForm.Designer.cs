using TuristickaAgencija.Models;

namespace TuristickaAgencija.Forms
{
    partial class AddDestinationForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Destination _destination = new Destination();
        public Destination Destination 
        { 
            get => _destination; 
            private set => _destination = value; 
        }
        private TextBox txtNaziv = null!;
        private TextBox txtZemlja = null!;
        private TextBox txtRegion = null!;
        private TextBox txtOpis = null!;
        private CheckBox chkPopularna = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            txtNaziv = new TextBox();
            txtZemlja = new TextBox();
            txtRegion = new TextBox();
            txtOpis = new TextBox();
            chkPopularna = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();

            // txtNaziv
            txtNaziv.Location = new Point(30, 30);
            txtNaziv.Size = new Size(260, 23);
            txtNaziv.PlaceholderText = "Naziv *";

            // txtZemlja
            txtZemlja.Location = new Point(30, 70);
            txtZemlja.Size = new Size(260, 23);
            txtZemlja.PlaceholderText = "Zemlja *";

            // txtRegion
            txtRegion.Location = new Point(30, 110);
            txtRegion.Size = new Size(260, 23);
            txtRegion.PlaceholderText = "Region (opciono)";

            // txtOpis
            txtOpis.Location = new Point(30, 150);
            txtOpis.Size = new Size(260, 80);
            txtOpis.Multiline = true;
            txtOpis.PlaceholderText = "Opis (opciono)";

            // chkPopularna
            chkPopularna.Location = new Point(30, 240);
            chkPopularna.Size = new Size(180, 24);
            chkPopularna.Text = "Popularna destinacija";

            // btnSave
            btnSave.Location = new Point(30, 290);
            btnSave.Size = new Size(120, 30);
            btnSave.Text = "Sačuvaj";
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new Point(170, 290);
            btnCancel.Size = new Size(120, 30);
            btnCancel.Text = "Otkaži";
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 360);
            Controls.AddRange(new Control[]
            {
                txtNaziv, txtZemlja, txtRegion, txtOpis, chkPopularna, btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj destinaciju";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
