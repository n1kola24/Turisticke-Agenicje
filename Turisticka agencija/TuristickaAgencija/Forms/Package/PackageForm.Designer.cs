namespace TuristickaAgencija.Forms
{
    partial class PackageForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAddPackage = new System.Windows.Forms.Button();
            this.btnEditPackage = new System.Windows.Forms.Button();
            this.btnDeletePackage = new System.Windows.Forms.Button();
            this.btnViewDestinations = new System.Windows.Forms.Button();
            this.labelSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelType = new System.Windows.Forms.Label();
            this.cmbPackageType = new System.Windows.Forms.ComboBox();
            this.chkPopularDestinations = new System.Windows.Forms.CheckBox();

            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTable = new System.Windows.Forms.TabPage();
            this.tabCards = new System.Windows.Forms.TabPage();
            this.dataGridViewPackages = new System.Windows.Forms.DataGridView();
            this.flowLayoutPackages = new System.Windows.Forms.FlowLayoutPanel();

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

            this.panelHeader.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabTable.SuspendLayout();
            this.tabCards.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            
            // panelHeader (header panel like ClientForm)
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(45, 95, 150);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 60;
            this.panelHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.Text = "✈️ Upravljanje paketima";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.AutoSize = true;

            // panel1 (filter panel)
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Height = 60;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.panel1.Padding = new System.Windows.Forms.Padding(10);

            // buttons
            this.btnAddPackage.Text = "➕ Dodaj paket";
            this.btnAddPackage.Size = new System.Drawing.Size(120, 35);
            this.btnAddPackage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPackage.Location = new System.Drawing.Point(15, 12);
            this.btnAddPackage.Click += new System.EventHandler(this.btnAddPackage_Click);

            this.btnEditPackage.Text = "✏️ Izmeni paket";
            this.btnEditPackage.Size = new System.Drawing.Size(120, 35);
            this.btnEditPackage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditPackage.Location = new System.Drawing.Point(145, 12);
            this.btnEditPackage.Click += new System.EventHandler(this.btnEditPackage_Click);
            
            this.btnDeletePackage.Text = "🗑️ Obriši paket";
            this.btnDeletePackage.Size = new System.Drawing.Size(120, 35);
            this.btnDeletePackage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePackage.Location = new System.Drawing.Point(275, 12);
            this.btnDeletePackage.Click += new System.EventHandler(this.btnDeletePackage_Click);
            
            this.btnViewDestinations.Text = "🌍 Destinacije";
            this.btnViewDestinations.Size = new System.Drawing.Size(120, 35);
            this.btnViewDestinations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDestinations.Location = new System.Drawing.Point(405, 12);
            this.btnViewDestinations.Click += new System.EventHandler(this.btnViewDestinations_Click);

            // search & filters
            this.labelSearch.Text = "🔍 Pretraga:";
            this.labelSearch.AutoSize = true;
            this.labelSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelSearch.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.labelSearch.Location = new System.Drawing.Point(550, 22);

            this.txtSearch.Width = 180;
            this.txtSearch.Height = 25;
            this.txtSearch.Location = new System.Drawing.Point(620, 19);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            
            this.labelType.Text = "📦 Tip paketa:";
            this.labelType.AutoSize = true;
            this.labelType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelType.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.labelType.Location = new System.Drawing.Point(820, 22);

            this.cmbPackageType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPackageType.Items.AddRange(new object[] {
            "Svi tipovi",
                "🏖️ More",
                "🏔️ Planine", 
                "🚌 Ekskurzija",
                "🚢 Krstarenje"});
            this.cmbPackageType.Location = new System.Drawing.Point(900, 19);
            this.cmbPackageType.Width = 130;
            this.cmbPackageType.Height = 25;
            this.cmbPackageType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPackageType.SelectedIndex = 0;
            this.cmbPackageType.SelectedIndexChanged += new System.EventHandler(this.cmbPackageType_SelectedIndexChanged);
            
            this.chkPopularDestinations.Text = "⭐ Popularne destinacije";
            this.chkPopularDestinations.AutoSize = true;
            this.chkPopularDestinations.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkPopularDestinations.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.chkPopularDestinations.Location = new System.Drawing.Point(1050, 21);
            this.chkPopularDestinations.CheckedChanged += new System.EventHandler(this.chkPopularDestinations_CheckedChanged);

            this.panel1.Controls.Add(this.btnAddPackage);
            this.panel1.Controls.Add(this.btnEditPackage);
            this.panel1.Controls.Add(this.btnDeletePackage);
            this.panel1.Controls.Add(this.btnViewDestinations);
            this.panel1.Controls.Add(this.labelSearch);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.labelType);
            this.panel1.Controls.Add(this.cmbPackageType);
            this.panel1.Controls.Add(this.chkPopularDestinations);

            // TabControl
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Controls.Add(this.tabTable);
            this.tabControl.Controls.Add(this.tabCards);
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl.ItemSize = new System.Drawing.Size(120, 30);
            this.tabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;

            // tabTable
            this.tabTable.Text = "📊 Tabela";
            this.tabTable.BackColor = System.Drawing.Color.White;
            this.tabTable.Controls.Add(this.dataGridViewPackages);

            // dataGridViewPackages
            this.dataGridViewPackages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPackages.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPackages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPackages.AllowUserToAddRows = false;
            this.dataGridViewPackages.AllowUserToDeleteRows = false;
            this.dataGridViewPackages.ReadOnly = true;
            this.dataGridViewPackages.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridViewPackages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewPackages.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.dataGridViewPackages.EnableHeadersVisualStyles = false;
            this.dataGridViewPackages.MultiSelect = false;
            this.dataGridViewPackages.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);

            // tabCards
            this.tabCards.Text = "🎴 Kartični prikaz";
            this.tabCards.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.flowLayoutPackages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPackages.AutoScroll = true;
            this.flowLayoutPackages.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.flowLayoutPackages.Padding = new System.Windows.Forms.Padding(10);
            this.tabCards.Controls.Add(this.flowLayoutPackages);

            // statusStrip
            this.statusStrip.Items.Add(this.statusLabel);
            this.statusStrip.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.statusStrip.ForeColor = System.Drawing.Color.White;
            this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusLabel.Text = "✅ Spreman za rad";
            this.statusLabel.ForeColor = System.Drawing.Color.White;

            // PackageForm
            this.ClientSize = new System.Drawing.Size(1100, 710);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.statusStrip);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Upravljanje paketima";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabTable.ResumeLayout(false);
            this.tabCards.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAddPackage;
        private System.Windows.Forms.Button btnEditPackage;
        private System.Windows.Forms.Button btnDeletePackage;
        private System.Windows.Forms.Button btnViewDestinations;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox cmbPackageType;
        private System.Windows.Forms.CheckBox chkPopularDestinations;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTable;
        private System.Windows.Forms.TabPage tabCards;
        private System.Windows.Forms.DataGridView dataGridViewPackages;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPackages;

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}