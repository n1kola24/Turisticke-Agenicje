namespace TuristickaAgencija.Forms
{
    partial class PackageForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewPackages = new System.Windows.Forms.DataGridView();
            this.btnAddPackage = new System.Windows.Forms.Button();
            this.btnEditPackage = new System.Windows.Forms.Button();
            this.btnDeletePackage = new System.Windows.Forms.Button();
            this.btnViewDestinations = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.cmbPackageType = new System.Windows.Forms.ComboBox();
            this.labelType = new System.Windows.Forms.Label();
            this.chkPopularDestinations = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // dataGridViewPackages
            // 
            this.dataGridViewPackages.AllowUserToAddRows = false;
            this.dataGridViewPackages.AllowUserToDeleteRows = false;
            this.dataGridViewPackages.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPackages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPackages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPackages.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewPackages.MultiSelect = false;
            this.dataGridViewPackages.Name = "dataGridViewPackages";
            this.dataGridViewPackages.ReadOnly = true;
            this.dataGridViewPackages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPackages.Size = new System.Drawing.Size(984, 459);
            this.dataGridViewPackages.TabIndex = 0;
            
            // 
            // btnAddPackage
            // 
            this.btnAddPackage.Location = new System.Drawing.Point(12, 12);
            this.btnAddPackage.Name = "btnAddPackage";
            this.btnAddPackage.Size = new System.Drawing.Size(100, 30);
            this.btnAddPackage.TabIndex = 1;
            this.btnAddPackage.Text = "Dodaj paket";
            this.btnAddPackage.UseVisualStyleBackColor = true;
            this.btnAddPackage.Click += new System.EventHandler(this.btnAddPackage_Click);
            
            // 
            // btnEditPackage
            // 
            this.btnEditPackage.Location = new System.Drawing.Point(118, 12);
            this.btnEditPackage.Name = "btnEditPackage";
            this.btnEditPackage.Size = new System.Drawing.Size(100, 30);
            this.btnEditPackage.TabIndex = 2;
            this.btnEditPackage.Text = "Izmeni paket";
            this.btnEditPackage.UseVisualStyleBackColor = true;
            this.btnEditPackage.Click += new System.EventHandler(this.btnEditPackage_Click);
            
            // 
            // btnDeletePackage
            // 
            this.btnDeletePackage.Location = new System.Drawing.Point(224, 12);
            this.btnDeletePackage.Name = "btnDeletePackage";
            this.btnDeletePackage.Size = new System.Drawing.Size(100, 30);
            this.btnDeletePackage.TabIndex = 3;
            this.btnDeletePackage.Text = "Obriši paket";
            this.btnDeletePackage.UseVisualStyleBackColor = true;
            this.btnDeletePackage.Click += new System.EventHandler(this.btnDeletePackage_Click);
            
            // 
            // btnViewDestinations
            // 
            this.btnViewDestinations.Location = new System.Drawing.Point(350, 12);
            this.btnViewDestinations.Name = "btnViewDestinations";
            this.btnViewDestinations.Size = new System.Drawing.Size(120, 30);
            this.btnViewDestinations.TabIndex = 4;
            this.btnViewDestinations.Text = "Pregled destinacija";
            this.btnViewDestinations.UseVisualStyleBackColor = true;
            this.btnViewDestinations.Click += new System.EventHandler(this.btnViewDestinations_Click);
            
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(832, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(140, 20);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            
            // 
            // labelSearch
            // 
            this.labelSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(780, 20);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(46, 13);
            this.labelSearch.TabIndex = 5;
            this.labelSearch.Text = "Pretraga:";
            
            // 
            // cmbPackageType
            // 
            this.cmbPackageType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPackageType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPackageType.FormattingEnabled = true;
            this.cmbPackageType.Items.AddRange(new object[] {
            "Svi tipovi",
            "More",
            "Planine",
            "Ekskurzija",
            "Krstarenje"});
            this.cmbPackageType.Location = new System.Drawing.Point(590, 17);
            this.cmbPackageType.Name = "cmbPackageType";
            this.cmbPackageType.Size = new System.Drawing.Size(120, 21);
            this.cmbPackageType.TabIndex = 6;
            this.cmbPackageType.SelectedIndexChanged += new System.EventHandler(this.cmbPackageType_SelectedIndexChanged);
            
            // 
            // chkPopularDestinations
            // 
            this.chkPopularDestinations.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPopularDestinations.AutoSize = true;
            this.chkPopularDestinations.Location = new System.Drawing.Point(480, 19);
            this.chkPopularDestinations.Name = "chkPopularDestinations";
            this.chkPopularDestinations.Size = new System.Drawing.Size(44, 17);
            this.chkPopularDestinations.TabIndex = 8;
            this.chkPopularDestinations.Text = "Popularne destinacije";
            this.chkPopularDestinations.UseVisualStyleBackColor = true;
            this.chkPopularDestinations.CheckedChanged += new System.EventHandler(this.chkPopularDestinations_CheckedChanged);
            
            // 
            // labelType
            // 
            this.labelType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(530, 20);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(54, 13);
            this.labelType.TabIndex = 7;
            this.labelType.Text = "Tip paketa:";
            
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnAddPackage);
            this.panel1.Controls.Add(this.btnEditPackage);
            this.panel1.Controls.Add(this.btnDeletePackage);
            this.panel1.Controls.Add(this.btnViewDestinations);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.labelSearch);
            this.panel1.Controls.Add(this.cmbPackageType);
            this.panel1.Controls.Add(this.labelType);
            this.panel1.Controls.Add(this.chkPopularDestinations);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(984, 54);
            this.panel1.TabIndex = 8;
            
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridViewPackages);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 54);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(984, 459);
            this.panel2.TabIndex = 9;
            
            // 
            // PackageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 513);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "PackageForm";
            this.Text = "Paketi";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPackages)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            
            // Set default selection
            this.cmbPackageType.SelectedIndex = 0;
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewPackages;
        private System.Windows.Forms.Button btnAddPackage;
        private System.Windows.Forms.Button btnEditPackage;
        private System.Windows.Forms.Button btnDeletePackage;
        private System.Windows.Forms.Button btnViewDestinations;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.ComboBox cmbPackageType;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.CheckBox chkPopularDestinations;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}
