using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class AddPackageForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel headerPanel;
        private Label lblHeader;

        private Label lblNaziv;
        private TextBox txtNaziv;

        private Label lblCena;
        private NumericUpDown nudCena;

        private Label lblVrstaPaketa;
        private ComboBox cmbVrstaPaketa;

        private Label lblOpis;
        private TextBox txtOpis;

        private Label lblDestinacija;
        private ComboBox cmbDestinacija;

        private Label lblTipPrevoza;
        private ComboBox cmbTipPrevoza;

        private Label lblBrojDana;
        private NumericUpDown nudBrojDana;

        private Panel footerPanel;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            headerPanel     = new Panel();
            lblHeader       = new Label();

            lblNaziv        = new Label();
            txtNaziv        = new TextBox();

            lblCena         = new Label();
            nudCena         = new NumericUpDown();

            lblVrstaPaketa  = new Label();
            cmbVrstaPaketa  = new ComboBox();

            lblOpis         = new Label();
            txtOpis         = new TextBox();

            lblDestinacija  = new Label();
            cmbDestinacija  = new ComboBox();

            lblTipPrevoza   = new Label();
            cmbTipPrevoza   = new ComboBox();

            lblBrojDana     = new Label();
            nudBrojDana     = new NumericUpDown();

            footerPanel     = new Panel();
            btnSave         = new Button();
            btnCancel       = new Button();

            ((System.ComponentModel.ISupportInitialize)nudCena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).BeginInit();
            SuspendLayout();

            // header
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.Controls.Add(lblHeader);

            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(16, 18);
            lblHeader.Text = "✈️ " + (_isEditMode ? "Izmeni paket" : "Dodaj paket");
            lblHeader.Font = new Font("Segoe UI", 14f, FontStyle.Bold);

            // labels text
            lblNaziv.Text = "📦 Naziv paketa:";
            lblCena.Text = "💰 Cena (RSD):";
            lblVrstaPaketa.Text = "🏷️ Vrsta paketa:";
            lblOpis.Text = "📝 Opis:";
            lblDestinacija.Text = "🌍 Destinacija:";
            lblTipPrevoza.Text = "🚗 Tip prevoza:";
            lblBrojDana.Text = "📅 Broj dana:";

            // base sizes (ArrangeLayout će sve postaviti)
            txtNaziv.Size = new Size(240, 26);
            nudCena.Size = new Size(140, 26);
            cmbVrstaPaketa.Size = new Size(240, 26);
            txtOpis.Size = new Size(240, 90);
            txtOpis.Multiline = true;
            cmbDestinacija.Size = new Size(240, 26);
            cmbTipPrevoza.Size = new Size(240, 26);
            nudBrojDana.Size = new Size(120, 26);

            // footer (buttons)
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Height = 60;
            footerPanel.Padding = new Padding(12);

            btnSave.Text = "💾 Sačuvaj";
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "❌ Otkaži";
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += btnCancel_Click;

            footerPanel.Controls.Add(btnSave);
            footerPanel.Controls.Add(btnCancel);

            // add controls to form
            Controls.AddRange(new Control[]
            {
                // inputs (poredak nije bitan jer ArrangeLayout pozicionira)
                lblNaziv, txtNaziv,
                lblCena, nudCena,
                lblVrstaPaketa, cmbVrstaPaketa,
                lblOpis, txtOpis,
                lblDestinacija, cmbDestinacija,
                lblTipPrevoza, cmbTipPrevoza,
                lblBrojDana, nudBrojDana,

                // chrome
                footerPanel, headerPanel
            });

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 520);
            Name = "AddPackageForm";

            ((System.ComponentModel.ISupportInitialize)nudCena).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBrojDana).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
