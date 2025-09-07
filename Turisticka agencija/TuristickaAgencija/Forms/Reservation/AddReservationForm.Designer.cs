using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class AddReservationForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblHeader;

        private Label lblClient;
        private ComboBox cmbClient;

        private Label lblPackage;
        private ComboBox cmbPackage;

        private GroupBox groupBoxPackageInfo;
        private Label lblPackageInfo;

        private Label lblDatumRez;
        private DateTimePicker dtpDatumRezervacije;

        private Label lblDatumPut;
        private DateTimePicker dtpDatumPutovanja;

        private Label lblBrojPutnika;
        private NumericUpDown nudBrojPutnika;

        private Label lblUkupnaCena;
        private NumericUpDown nudUkupnaCena;

        private Label lblStatus;
        private ComboBox cmbStatus;

        private Label lblNapomene;
        private TextBox txtNapomene;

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

            lblHeader = new Label();

            lblClient = new Label();
            cmbClient = new ComboBox();

            lblPackage = new Label();
            cmbPackage = new ComboBox();

            groupBoxPackageInfo = new GroupBox();
            lblPackageInfo = new Label();

            lblDatumRez = new Label();
            dtpDatumRezervacije = new DateTimePicker();

            lblDatumPut = new Label();
            dtpDatumPutovanja = new DateTimePicker();

            lblBrojPutnika = new Label();
            nudBrojPutnika = new NumericUpDown();

            lblUkupnaCena = new Label();
            nudUkupnaCena = new NumericUpDown();

            lblStatus = new Label();
            cmbStatus = new ComboBox();

            lblNapomene = new Label();
            txtNapomene = new TextBox();

            btnSave = new Button();
            btnCancel = new Button();

            SuspendLayout();

            // Header
            lblHeader.Text = "Upravljanje rezervacijama";
            lblHeader.Height = 52;
            lblHeader.Dock = DockStyle.Top;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Padding = new Padding(16, 12, 16, 12);

            // Labels (left column)
            lblClient.AutoSize = true;
            lblClient.Text = "👤 Klijent:";

            lblPackage.AutoSize = true;
            lblPackage.Text = "📦 Paket:";

            lblDatumRez.AutoSize = true;
            lblDatumRez.Text = "📅 Datum rezervacije:";

            lblDatumPut.AutoSize = true;
            lblDatumPut.Text = "✈️ Datum putovanja:";

            lblBrojPutnika.AutoSize = true;
            lblBrojPutnika.Text = "👥 Broj putnika:";

            lblUkupnaCena.AutoSize = true;
            lblUkupnaCena.Text = "💰 Ukupna cena (RSD):";

            lblStatus.AutoSize = true;
            lblStatus.Text = "📊 Status:";

            lblNapomene.AutoSize = true;
            lblNapomene.Text = "📝 Napomene:";

            // Inputs
            cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPackage.DropDownStyle = ComboBoxStyle.DropDownList;

            groupBoxPackageInfo.Text = "📋 Informacije o paketu";
            groupBoxPackageInfo.Controls.Add(lblPackageInfo);
            lblPackageInfo.Text = "Izaberite paket za više informacija.";
            lblPackageInfo.AutoEllipsis = true;

            dtpDatumRezervacije.Format = DateTimePickerFormat.Short;
            dtpDatumPutovanja.Format = DateTimePickerFormat.Short;

            nudBrojPutnika.Minimum = 1;
            nudBrojPutnika.Maximum = 50;
            nudBrojPutnika.Value = 1;

            nudUkupnaCena.DecimalPlaces = 2;
            nudUkupnaCena.Maximum = 999999;

            cmbStatus.Items.AddRange(new object[] { "Aktivna", "Otkazana", "Završena", "Čeka_Potvrdu" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            txtNapomene.Multiline = true;
            txtNapomene.ScrollBars = ScrollBars.Vertical;

            // Buttons
            btnSave.Text = "💾 Sačuvaj";
            btnSave.Size = new Size(120, 36);
            btnSave.Click += btnSave_Click;

            btnCancel.Text = "❌ Otkaži";
            btnCancel.Size = new Size(120, 36);
            btnCancel.Click += btnCancel_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 620);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);

            Controls.Add(txtNapomene);
            Controls.Add(lblNapomene);

            Controls.Add(cmbStatus);
            Controls.Add(lblStatus);

            Controls.Add(nudUkupnaCena);
            Controls.Add(lblUkupnaCena);

            Controls.Add(nudBrojPutnika);
            Controls.Add(lblBrojPutnika);

            Controls.Add(dtpDatumPutovanja);
            Controls.Add(lblDatumPut);

            Controls.Add(dtpDatumRezervacije);
            Controls.Add(lblDatumRez);

            Controls.Add(groupBoxPackageInfo);

            Controls.Add(cmbPackage);
            Controls.Add(lblPackage);

            Controls.Add(cmbClient);
            Controls.Add(lblClient);

            Controls.Add(lblHeader);

            Name = "AddReservationForm";
            Text = "Nova rezervacija";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
