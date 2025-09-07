using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class PackageForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnUndo;  // ADDED
        private System.Windows.Forms.Button btnRedo;  // ADDED
        private System.Windows.Forms.Panel panel1;

        private Panel panelHeader;
        private Label lblTitle;

        private Panel filterBar;
        private Button btnAddPackage;
        private Button btnEditPackage;
        private Button btnDeletePackage;
        private Button btnViewDestinations;

        private CheckBox cbPopularDestinations;
        private Label lblPopular;

        private Label lblType;
        private ComboBox cmbPackageType;

        private Label lblSearch;
        private TextBox txtSearch;

        private TabControl tabControl;
        private TabPage tabTable;
        private TabPage tabCards;

        private DataGridView dataGridViewPackages;
        private FlowLayoutPanel flowLayoutPackages;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelHeader = new Panel();
            lblTitle = new Label();

            filterBar = new Panel();
            btnAddPackage = new Button();
            btnEditPackage = new Button();
            btnDeletePackage = new Button();
            btnViewDestinations = new Button();

            cbPopularDestinations = new CheckBox();
            lblPopular = new Label();

            lblType = new Label();
            cmbPackageType = new ComboBox();

            lblSearch = new Label();
            txtSearch = new TextBox();

            tabControl = new TabControl();
            tabTable = new TabPage();
            tabCards = new TabPage();

            dataGridViewPackages = new DataGridView();
            flowLayoutPackages = new FlowLayoutPanel();

            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();

            SuspendLayout();

            // panelHeader
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 60;
            panelHeader.Controls.Add(lblTitle);

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(15, 16);
            lblTitle.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblTitle.Text = "✈️ Upravljanje paketima";

            // filterBar
            filterBar.Dock = DockStyle.Top;
            filterBar.Height = 60;
            filterBar.Padding = new Padding(12);

            // dugmad
            btnAddPackage.FlatStyle = FlatStyle.Flat;
            btnAddPackage.Text = "➕ Dodaj";
            btnAddPackage.Click += btnAddPackage_Click;

            btnEditPackage.FlatStyle = FlatStyle.Flat;
            btnEditPackage.Text = "✏️ Izmeni";
            btnEditPackage.Click += btnEditPackage_Click;

            btnDeletePackage.FlatStyle = FlatStyle.Flat;
            btnDeletePackage.Text = "🗑️ Obriši";
            btnDeletePackage.Click += btnDeletePackage_Click;

            btnViewDestinations.FlatStyle = FlatStyle.Flat;
            btnViewDestinations.Text = "🌍 Destinacije";
            btnViewDestinations.Click += btnViewDestinations_Click;

            // popular
            cbPopularDestinations.AutoSize = false;
            cbPopularDestinations.Text = ""; // tekst ide u label pored
            cbPopularDestinations.CheckedChanged += cbPopularDestinations_CheckedChanged;

            lblPopular.AutoSize = true;
            lblPopular.Text = "⭐ Popularne destinacije";

            // type
            lblType.AutoSize = true;
            lblType.Text = "📦 Tip paketa:";

            cmbPackageType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPackageType.Items.AddRange(new object[]
            {
                "Svi tipovi",
                "🏖️ More",
                "🏔️ Planine",
                "🚌 Ekskurzija",
                "🚢 Krstarenje"
            });
            cmbPackageType.SelectedIndexChanged += cmbPackageType_SelectedIndexChanged;

            // search
            lblSearch.AutoSize = true;
            lblSearch.Text = "🔍 Pretraga:";

            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // u filterBar (pozicije rešava ArrangeLayout)
            filterBar.Controls.AddRange(new Control[]
            {
                btnAddPackage, btnEditPackage, btnDeletePackage, btnViewDestinations,
                cbPopularDestinations, lblPopular,
                lblType, cmbPackageType,
                lblSearch, txtSearch
            });

            // tabControl
            tabControl.Dock = DockStyle.Fill;
            tabControl.Controls.Add(tabTable);
            tabControl.Controls.Add(tabCards);

            // tabTable
            tabTable.Text = "📊 Tabela";
            tabTable.Padding = new Padding(10);
            tabTable.Controls.Add(dataGridViewPackages);

            // grid
            dataGridViewPackages.Dock = DockStyle.Fill;
            dataGridViewPackages.AllowUserToAddRows = false;
            dataGridViewPackages.AllowUserToDeleteRows = false;
            dataGridViewPackages.ReadOnly = true;
            dataGridViewPackages.MultiSelect = false;
            dataGridViewPackages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPackages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPackages.BorderStyle = BorderStyle.None;
            dataGridViewPackages.BackgroundColor = Color.WhiteSmoke;
            dataGridViewPackages.EnableHeadersVisualStyles = false;
            dataGridViewPackages.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;

            // tabCards
            tabCards.Text = "🎴 Kartice";
            tabCards.Padding = new Padding(10);
            tabCards.Controls.Add(flowLayoutPackages);

            flowLayoutPackages.Dock = DockStyle.Fill;
            flowLayoutPackages.AutoScroll = true;
            flowLayoutPackages.Padding = new Padding(10);

            // statusStrip
            statusStrip.Items.Add(statusLabel);
            statusLabel.Text = "✅ Spreman za rad";

            // PackageForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 710);
            Controls.Add(tabControl);
            Controls.Add(filterBar);
            Controls.Add(panelHeader);
            Controls.Add(statusStrip);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Upravljanje paketima";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
