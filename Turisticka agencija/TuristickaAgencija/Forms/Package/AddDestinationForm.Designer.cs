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
            txtNaziv.Size = new Size(260, 25);
            txtNaziv.PlaceholderText = "Naziv *";
            txtNaziv.Font = new Font("Segoe UI", 9F);
            txtNaziv.BorderStyle = BorderStyle.FixedSingle;

            // txtZemlja
            txtZemlja.Location = new Point(30, 70);
            txtZemlja.Size = new Size(260, 25);
            txtZemlja.PlaceholderText = "Zemlja *";
            txtZemlja.Font = new Font("Segoe UI", 9F);
            txtZemlja.BorderStyle = BorderStyle.FixedSingle;

            // txtRegion
            txtRegion.Location = new Point(30, 110);
            txtRegion.Size = new Size(260, 25);
            txtRegion.PlaceholderText = "Region (opciono)";
            txtRegion.Font = new Font("Segoe UI", 9F);
            txtRegion.BorderStyle = BorderStyle.FixedSingle;

            // txtOpis
            txtOpis.Location = new Point(30, 150);
            txtOpis.Size = new Size(260, 80);
            txtOpis.Multiline = true;
            txtOpis.PlaceholderText = "Opis (opciono)";
            txtOpis.Font = new Font("Segoe UI", 9F);
            txtOpis.BorderStyle = BorderStyle.FixedSingle;

            // chkPopularna
            chkPopularna.Location = new Point(30, 240);
            chkPopularna.Size = new Size(200, 24);
            chkPopularna.Text = "⭐ Popularna destinacija";
            chkPopularna.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkPopularna.ForeColor = Color.FromArgb(52, 73, 94);

            // btnSave
            btnSave.Location = new Point(30, 290);
            btnSave.Size = new Size(120, 35);
            btnSave.Text = "💾 Sačuvaj";
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.TextAlign = ContentAlignment.MiddleCenter;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new Point(170, 290);
            btnCancel.Size = new Size(120, 35);
            btnCancel.Text = "❌ Otkaži";
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.TextAlign = ContentAlignment.MiddleCenter;
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 380);
            Controls.AddRange(new Control[]
            {
                txtNaziv, txtZemlja, txtRegion, txtOpis, chkPopularna, btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "🌍 Dodaj destinaciju";
            BackColor = Color.FromArgb(248, 249, 250);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
