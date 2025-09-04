namespace TuristickaAgencija.Forms
{
    partial class AddPackageForm
    {
        private System.ComponentModel.IContainer? components = null;

        private TextBox txtNaziv = null!;
        private NumericUpDown nudCena = null!;
        private ComboBox cmbVrstaPaketa = null!;
        private TextBox txtOpis = null!;
        private ComboBox cmbDestinacija = null!;
        private Button btnAddDestination = null!;
        private ComboBox cmbTipPrevoza = null!;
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

            txtNaziv = new TextBox();
            nudCena = new NumericUpDown();
            cmbVrstaPaketa = new ComboBox();
            txtOpis = new TextBox();
            cmbDestinacija = new ComboBox();
            btnAddDestination = new Button();
            cmbTipPrevoza = new ComboBox();
            nudBrojDana = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)nudCena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).BeginInit();
            SuspendLayout();

            // txtNaziv
            txtNaziv.Location = new Point(30, 30);
            txtNaziv.Size = new Size(260, 23);
            txtNaziv.PlaceholderText = "Naziv paketa";

            // nudCena
            nudCena.Location = new Point(30, 70);
            nudCena.Size = new Size(120, 23);
            nudCena.DecimalPlaces = 2;
            nudCena.Maximum = 100000000;

            // cmbVrstaPaketa
            cmbVrstaPaketa.Location = new Point(30, 110);
            cmbVrstaPaketa.Size = new Size(260, 23);
            cmbVrstaPaketa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVrstaPaketa.Items.AddRange(new object[] { "More", "Planine", "Ekskurzija", "Krstarenje" });

            // txtOpis
            txtOpis.Location = new Point(30, 150);
            txtOpis.Size = new Size(260, 60);
            txtOpis.Multiline = true;
            txtOpis.PlaceholderText = "Opis (opciono)";

            // cmbDestinacija
            cmbDestinacija.Location = new Point(30, 230);
            cmbDestinacija.Size = new Size(200, 23);
            cmbDestinacija.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnAddDestination
            btnAddDestination.Location = new Point(240, 230);
            btnAddDestination.Size = new Size(50, 23);
            btnAddDestination.Text = "+";
            btnAddDestination.Click += btnAddDestination_Click;

            // cmbTipPrevoza
            cmbTipPrevoza.Location = new Point(30, 270);
            cmbTipPrevoza.Size = new Size(260, 23);
            cmbTipPrevoza.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipPrevoza.Items.AddRange(new object[] { "Autobus", "Avion", "Brod", "Vlastiti prevoz" });

            // nudBrojDana
            nudBrojDana.Location = new Point(30, 310);
            nudBrojDana.Size = new Size(120, 23);
            nudBrojDana.Maximum = 365;

            // btnSave
            btnSave.Location = new Point(30, 360);
            btnSave.Size = new Size(120, 30);
            btnSave.Text = "Sačuvaj";
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new Point(170, 360);
            btnCancel.Size = new Size(120, 30);
            btnCancel.Text = "Otkaži";
            btnCancel.Click += btnCancel_Click;

            // AddPackageForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 420);
            Controls.AddRange(new Control[]
            {
                txtNaziv, nudCena, cmbVrstaPaketa, txtOpis,
                cmbDestinacija, btnAddDestination, cmbTipPrevoza,
                nudBrojDana, btnSave, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj paket";

            ((System.ComponentModel.ISupportInitialize)nudCena).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
