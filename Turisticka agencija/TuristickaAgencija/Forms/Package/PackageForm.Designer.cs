namespace TuristickaAgencija.Forms
{
    partial class PackageForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewPackages;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.ComboBox cmbPackageType;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.CheckBox chkPopularDestinations;
        private System.Windows.Forms.Button btnAddPackage;
        private System.Windows.Forms.Button btnEditPackage;
        private System.Windows.Forms.Button btnDeletePackage;
        private System.Windows.Forms.Button btnViewDestinations;
        private System.Windows.Forms.Button btnUndo;  // ADDED
        private System.Windows.Forms.Button btnRedo;  // ADDED
        private System.Windows.Forms.Panel panel1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewPackages = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.cmbPackageType = new System.Windows.Forms.ComboBox();
            this.labelType = new System.Windows.Forms.Label();
            this.chkPopularDestinations = new System.Windows.Forms.CheckBox();
            this.btnAddPackage = new System.Windows.Forms.Button();
            this.btnEditPackage = new System.Windows.Forms.Button();
            this.btnDeletePackage = new System.Windows.Forms.Button();
            this.btnViewDestinations = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();   // ADDED
            this.btnRedo = new System.Windows.Forms.Button();   // ADDED
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1 (top controls)
            // 
            this.panel1.Controls.Add(this.labelSearch);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.labelType);
            this.panel1.Controls.Add(this.cmbPackageType);
            this.panel1.Controls.Add(this.chkPopularDestinations);
            this.panel1.Controls.Add(this.btnAddPackage);
            this.panel1.Controls.Add(this.btnEditPackage);
            this.panel1.Controls.Add(this.btnDeletePackage);
            this.panel1.Controls.Add(this.btnViewDestinations);
            this.panel1.Controls.Add(this.btnUndo);  // ADDED
            this.panel1.Controls.Add(this.btnRedo);  // ADDED
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Height = 60;
            this.panel1.Name = "panel1";
            // 
            // labelSearch
            // 
            this.labelSearch.Location = new System.Drawing.Point(10, 20);
            this.labelSearch.AutoSize = true;
            this.labelSearch.Text = "Pretraga";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(70, 16);
            this.txtSearch.Width = 180;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // labelType
            // 
            this.labelType.Location = new System.Drawing.Point(260, 20);
            this.labelType.AutoSize = true;
            this.labelType.Text = "Tip";
            // 
            // cmbPackageType
            // 
            this.cmbPackageType.Location = new System.Drawing.Point(290, 16);
            this.cmbPackageType.Width = 140;
            this.cmbPackageType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPackageType.SelectedIndexChanged += new System.EventHandler(this.cmbPackageType_SelectedIndexChanged);
            // 
            // chkPopularDestinations
            // 
            this.chkPopularDestinations.Location = new System.Drawing.Point(440, 18);
            this.chkPopularDestinations.AutoSize = true;
            this.chkPopularDestinations.Text = "Popularne destinacije";
            this.chkPopularDestinations.CheckedChanged += new System.EventHandler(this.chkPopularDestinations_CheckedChanged);
            // 
            // btnAddPackage
            // 
            this.btnAddPackage.Location = new System.Drawing.Point(640, 14);
            this.btnAddPackage.Size = new System.Drawing.Size(75, 28);
            this.btnAddPackage.Text = "Dodaj";
            this.btnAddPackage.Click += new System.EventHandler(this.btnAddPackage_Click);
            // 
            // btnEditPackage
            // 
            this.btnEditPackage.Location = new System.Drawing.Point(720, 14);
            this.btnEditPackage.Size = new System.Drawing.Size(75, 28);
            this.btnEditPackage.Text = "Izmeni";
            this.btnEditPackage.Click += new System.EventHandler(this.btnEditPackage_Click);
            // 
            // btnDeletePackage
            // 
            this.btnDeletePackage.Location = new System.Drawing.Point(800, 14);
            this.btnDeletePackage.Size = new System.Drawing.Size(75, 28);
            this.btnDeletePackage.Text = "Obriši";
            this.btnDeletePackage.Click += new System.EventHandler(this.btnDeletePackage_Click);
            // 
            // btnViewDestinations
            // 
            this.btnViewDestinations.Location = new System.Drawing.Point(880, 14);
            this.btnViewDestinations.Size = new System.Drawing.Size(90, 28);
            this.btnViewDestinations.Text = "Destinacije";
            this.btnViewDestinations.Click += new System.EventHandler(this.btnViewDestinations_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(980, 14);
            this.btnUndo.Size = new System.Drawing.Size(75, 28);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Text = "↩️ Undo";
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.Location = new System.Drawing.Point(1060, 14);
            this.btnRedo.Size = new System.Drawing.Size(75, 28);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Text = "↪️ Redo";
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // dataGridViewPackages
            // 
            this.dataGridViewPackages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPackages.ReadOnly = true;
            this.dataGridViewPackages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPackages.Name = "dataGridViewPackages";
            // 
            // PackageForm
            // 
            this.ClientSize = new System.Drawing.Size(1150, 640);
            this.Controls.Add(this.dataGridViewPackages);
            this.Controls.Add(this.panel1);
            this.Name = "PackageForm";
            this.Text = "Upravljanje paketima";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}