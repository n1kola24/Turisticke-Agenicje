using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class AddDestinationForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel headerPanel = null!;
        private Label lblHeader = null!;
        private TableLayoutPanel tbl = null!;
        private Panel footerPanel = null!;
        private FlowLayoutPanel footerFlow = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        private Label lblNaziv = null!;
        private TextBox txtNaziv = null!;
        private Label lblZemlja = null!;
        private TextBox txtZemlja = null!;
        private Label lblRegion = null!;
        private TextBox txtRegion = null!;
        private Label lblOpis = null!;
        private TextBox txtOpis = null!;
        private CheckBox chkPopularna = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            headerPanel = new Panel();
            lblHeader   = new Label();
            footerPanel = new Panel();
            footerFlow  = new FlowLayoutPanel();
            btnSave     = new Button();
            btnCancel   = new Button();

            tbl = new TableLayoutPanel();

            lblNaziv  = new Label();
            txtNaziv  = new TextBox();
            lblZemlja = new Label();
            txtZemlja = new TextBox();
            lblRegion = new Label();
            txtRegion = new TextBox();
            lblOpis   = new Label();
            txtOpis   = new TextBox();
            chkPopularna = new CheckBox();

            SuspendLayout();

            // HEADER
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 58;
            headerPanel.Padding = new Padding(16, 12, 16, 10);
            headerPanel.BackColor = Color.FromArgb(58, 88, 126);

            lblHeader.AutoSize = true;
            lblHeader.Text = "➕ Dodaj destinaciju";
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            headerPanel.Controls.Add(lblHeader);

            // TABLE
            tbl.Dock = DockStyle.Fill;
            tbl.ColumnCount = 2;
            tbl.RowCount = 6;
            tbl.Padding = new Padding(16);
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++)
                tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Naziv
            lblNaziv.Text = "Naziv:";
            lblNaziv.AutoSize = true;
            lblNaziv.Margin = new Padding(0, 6, 8, 6);
            txtNaziv.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNaziv.BorderStyle = BorderStyle.FixedSingle;
            txtNaziv.Margin = new Padding(0, 2, 0, 6);
            txtNaziv.MaxLength = 150;

            // Zemlja
            lblZemlja.Text = "Zemlja:";
            lblZemlja.AutoSize = true;
            lblZemlja.Margin = new Padding(0, 6, 8, 6);
            txtZemlja.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtZemlja.BorderStyle = BorderStyle.FixedSingle;
            txtZemlja.Margin = new Padding(0, 2, 0, 6);

            // Region
            lblRegion.Text = "Region:";
            lblRegion.AutoSize = true;
            lblRegion.Margin = new Padding(0, 6, 8, 6);
            txtRegion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtRegion.BorderStyle = BorderStyle.FixedSingle;
            txtRegion.Margin = new Padding(0, 2, 0, 6);

            // Opis
            lblOpis.Text = "Opis:";
            lblOpis.AutoSize = true;
            lblOpis.Margin = new Padding(0, 6, 8, 6);
            txtOpis.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtOpis.BorderStyle = BorderStyle.FixedSingle;
            txtOpis.Margin = new Padding(0, 2, 0, 6);
            txtOpis.Multiline = true;
            txtOpis.Height = 70;

            // Popularna
            chkPopularna.Text = "⭐ Popularna destinacija";
            chkPopularna.AutoSize = true;
            chkPopularna.Margin = new Padding(0, 6, 0, 6);
            // razvući kroz drugu kolonu
            tbl.SetColumnSpan(chkPopularna, 2);

            // Add to table
            int r = 0;
            tbl.Controls.Add(lblNaziv,  0, r);
            tbl.Controls.Add(txtNaziv,  1, r++);
            tbl.Controls.Add(lblZemlja, 0, r);
            tbl.Controls.Add(txtZemlja, 1, r++);
            tbl.Controls.Add(lblRegion, 0, r);
            tbl.Controls.Add(txtRegion, 1, r++);
            tbl.Controls.Add(lblOpis,   0, r);
            tbl.Controls.Add(txtOpis,   1, r++);
            tbl.Controls.Add(chkPopularna, 0, r++);

            // FOOTER
            footerPanel.Dock = DockStyle.Bottom;
            footerPanel.Height = 58;
            footerPanel.Padding = new Padding(16, 10, 16, 12);
            footerPanel.BackColor = Color.FromArgb(36, 44, 54);

            footerFlow.Dock = DockStyle.Fill;
            footerFlow.FlowDirection = FlowDirection.RightToLeft;
            footerFlow.WrapContents = false;

            btnCancel.Text = "✖ Otkaži";
            btnCancel.Width = 120;
            btnCancel.Height = 32;
            btnCancel.Margin = new Padding(10, 0, 0, 0);
            btnCancel.Click += btnCancel_Click;

            btnSave.Text = "💾 Sačuvaj";
            btnSave.Width = 120;
            btnSave.Height = 32;
            btnSave.Margin = new Padding(10, 0, 0, 0);
            btnSave.Click += btnSave_Click;

            footerFlow.Controls.AddRange(new Control[] { btnCancel, btnSave });
            footerPanel.Controls.Add(footerFlow);

            // FORM
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 420);
            Controls.Add(tbl);
            Controls.Add(footerPanel);
            Controls.Add(headerPanel);
            Text = "Dodaj destinaciju";
            StartPosition = FormStartPosition.CenterParent;

            ResumeLayout(false);
        }
    }
}
