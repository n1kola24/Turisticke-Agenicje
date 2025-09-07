namespace TuristickaAgencija.Forms
{
    partial class AddPackageForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblNaziv = null!;
        private TextBox txtNaziv = null!;
        private Label lblCena = null!;
        private NumericUpDown nudCena = null!;
        private Label lblVrstaPaketa = null!;
        private ComboBox cmbVrstaPaketa = null!;
        private Label lblOpis = null!;
        private TextBox txtOpis = null!;
        private Label lblDestinacija = null!;
        private ComboBox cmbDestinacija = null!;
        
        private Label lblTipPrevoza = null!;
        private ComboBox cmbTipPrevoza = null!;
        private Label lblBrojDana = null!;
        private NumericUpDown nudBrojDana = null!;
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

            lblNaziv = new Label();
            txtNaziv = new TextBox();
            lblCena = new Label();
            nudCena = new NumericUpDown();
            lblVrstaPaketa = new Label();
            cmbVrstaPaketa = new ComboBox();
            lblOpis = new Label();
            txtOpis = new TextBox();
            lblDestinacija = new Label();
            cmbDestinacija = new ComboBox();
            
            lblTipPrevoza = new Label();
            cmbTipPrevoza = new ComboBox();
            lblBrojDana = new Label();
            nudBrojDana = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)nudCena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).BeginInit();
            SuspendLayout();

            // lblNaziv
            lblNaziv.Location = new Point(30, 10);
            lblNaziv.Size = new Size(100, 20);
            lblNaziv.Text = "📦 Naziv paketa:";
            lblNaziv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNaziv.ForeColor = Color.FromArgb(52, 73, 94);

            // txtNaziv
            txtNaziv.Location = new Point(30, 30);
            txtNaziv.Size = new Size(260, 25);
            txtNaziv.PlaceholderText = "Unesite naziv paketa";
            txtNaziv.Font = new Font("Segoe UI", 9F);
            txtNaziv.BorderStyle = BorderStyle.FixedSingle;

            // lblCena
            lblCena.Location = new Point(30, 60);
            lblCena.Size = new Size(100, 20);
            lblCena.Text = "💰 Cena (RSD):";
            lblCena.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCena.ForeColor = Color.FromArgb(52, 73, 94);

            // nudCena
            nudCena.Location = new Point(30, 80);
            nudCena.Size = new Size(120, 25);
            nudCena.DecimalPlaces = 2;
            nudCena.Maximum = 100000000;
            nudCena.Font = new Font("Segoe UI", 9F);
            nudCena.BorderStyle = BorderStyle.FixedSingle;

            // lblVrstaPaketa
            lblVrstaPaketa.Location = new Point(30, 110);
            lblVrstaPaketa.Size = new Size(100, 20);
            lblVrstaPaketa.Text = "🏷️ Vrsta paketa:";
            lblVrstaPaketa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVrstaPaketa.ForeColor = Color.FromArgb(52, 73, 94);

            // cmbVrstaPaketa
            cmbVrstaPaketa.Location = new Point(30, 130);
            cmbVrstaPaketa.Size = new Size(260, 25);
            cmbVrstaPaketa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrstaPaketa.Items.AddRange(new object[] { "🏖️ More", "🏔️ Planine", "🚌 Ekskurzija", "🚢 Krstarenje" });
            cmbVrstaPaketa.Font = new Font("Segoe UI", 9F);

            // lblOpis
            lblOpis.Location = new Point(30, 160);
            lblOpis.Size = new Size(100, 20);
            lblOpis.Text = "📝 Opis:";
            lblOpis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOpis.ForeColor = Color.FromArgb(52, 73, 94);

            // txtOpis
            txtOpis.Location = new Point(30, 180);
            txtOpis.Size = new Size(260, 60);
            txtOpis.Multiline = true;
            txtOpis.PlaceholderText = "Unesite opis paketa (opciono)";
            txtOpis.Font = new Font("Segoe UI", 9F);
            txtOpis.BorderStyle = BorderStyle.FixedSingle;

            // lblDestinacija
            lblDestinacija.Location = new Point(30, 250);
            lblDestinacija.Size = new Size(100, 20);
            lblDestinacija.Text = "🌍 Destinacija:";
            lblDestinacija.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDestinacija.ForeColor = Color.FromArgb(52, 73, 94);

            // cmbDestinacija
            cmbDestinacija.Location = new Point(30, 270);
            cmbDestinacija.Size = new Size(260, 25);
            cmbDestinacija.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDestinacija.Font = new Font("Segoe UI", 9F);
            

            

            // lblTipPrevoza
            lblTipPrevoza.Location = new Point(30, 330);
            lblTipPrevoza.Size = new Size(100, 20);
            lblTipPrevoza.Text = "🚗 Tip prevoza:";
            lblTipPrevoza.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipPrevoza.ForeColor = Color.FromArgb(52, 73, 94);

            // cmbTipPrevoza
            cmbTipPrevoza.Location = new Point(30, 350);
            cmbTipPrevoza.Size = new Size(260, 25);
            cmbTipPrevoza.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipPrevoza.Items.AddRange(new object[] { "🚌 Autobus", "✈️ Avion", "🚢 Brod", "🚗 Vlastiti prevoz" });
            cmbTipPrevoza.Font = new Font("Segoe UI", 9F);

            // lblBrojDana
            lblBrojDana.Location = new Point(30, 380);
            lblBrojDana.Size = new Size(100, 20);
            lblBrojDana.Text = "📅 Broj dana:";
            lblBrojDana.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBrojDana.ForeColor = Color.FromArgb(52, 73, 94);

            // nudBrojDana
            nudBrojDana.Location = new Point(30, 400);
            nudBrojDana.Size = new Size(120, 25);
            nudBrojDana.Maximum = 365;
            nudBrojDana.Font = new Font("Segoe UI", 9F);
            nudBrojDana.BorderStyle = BorderStyle.FixedSingle;

            // btnSave
            btnSave.Location = new Point(30, 450);
            btnSave.Size = new Size(120, 35);
            btnSave.Text = "💾 Sačuvaj";
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new Point(170, 450);
            btnCancel.Size = new Size(120, 35);
            btnCancel.Text = "❌ Otkaži";
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.Click += btnCancel_Click;

            // AddPackageForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 540);
            Controls.AddRange(new Control[]
            {
                lblNaziv, txtNaziv, lblCena, nudCena, lblVrstaPaketa, cmbVrstaPaketa, 
                lblOpis, txtOpis, lblDestinacija, cmbDestinacija, 
                lblTipPrevoza, cmbTipPrevoza, lblBrojDana, nudBrojDana, btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "✈️ Dodaj paket";
            BackColor = Color.FromArgb(248, 249, 250);

            ((System.ComponentModel.ISupportInitialize)nudCena).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
