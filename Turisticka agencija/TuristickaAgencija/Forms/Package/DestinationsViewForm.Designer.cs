namespace TuristickaAgencija.Forms
{
    partial class DestinationsViewForm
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
            this.dataGridViewDestinations = new System.Windows.Forms.DataGridView();
            this.btnAddDestination = new System.Windows.Forms.Button();
            this.btnEditDestination = new System.Windows.Forms.Button();
            this.btnDeleteDestination = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDestinations)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // dataGridViewDestinations
            // 
            this.dataGridViewDestinations.AllowUserToAddRows = false;
            this.dataGridViewDestinations.AllowUserToDeleteRows = false;
            this.dataGridViewDestinations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewDestinations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDestinations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewDestinations.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewDestinations.MultiSelect = false;
            this.dataGridViewDestinations.Name = "dataGridViewDestinations";
            this.dataGridViewDestinations.ReadOnly = true;
            this.dataGridViewDestinations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDestinations.Size = new System.Drawing.Size(784, 486);
            this.dataGridViewDestinations.TabIndex = 0;
            
            // 
            // btnAddDestination
            // 
            this.btnAddDestination.Location = new System.Drawing.Point(12, 12);
            this.btnAddDestination.Name = "btnAddDestination";
            this.btnAddDestination.Size = new System.Drawing.Size(120, 30);
            this.btnAddDestination.TabIndex = 1;
            this.btnAddDestination.Text = "Dodaj destinaciju";
            this.btnAddDestination.UseVisualStyleBackColor = true;
            this.btnAddDestination.Click += new System.EventHandler(this.btnAddDestination_Click);
            
            // 
            // btnEditDestination
            // 
            this.btnEditDestination.Location = new System.Drawing.Point(138, 12);
            this.btnEditDestination.Name = "btnEditDestination";
            this.btnEditDestination.Size = new System.Drawing.Size(120, 30);
            this.btnEditDestination.TabIndex = 2;
            this.btnEditDestination.Text = "Izmeni destinaciju";
            this.btnEditDestination.UseVisualStyleBackColor = true;
            this.btnEditDestination.Click += new System.EventHandler(this.btnEditDestination_Click);
            
            // 
            // btnDeleteDestination
            // 
            this.btnDeleteDestination.Location = new System.Drawing.Point(264, 12);
            this.btnDeleteDestination.Name = "btnDeleteDestination";
            this.btnDeleteDestination.Size = new System.Drawing.Size(120, 30);
            this.btnDeleteDestination.TabIndex = 3;
            this.btnDeleteDestination.Text = "Obriši destinaciju";
            this.btnDeleteDestination.UseVisualStyleBackColor = true;
            this.btnDeleteDestination.Click += new System.EventHandler(this.btnDeleteDestination_Click);
            
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(632, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(140, 20);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            
            // 
            // labelSearch
            // 
            this.labelSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(580, 20);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(46, 13);
            this.labelSearch.TabIndex = 5;
            this.labelSearch.Text = "Pretraga:";
            
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnAddDestination);
            this.panel1.Controls.Add(this.btnEditDestination);
            this.panel1.Controls.Add(this.btnDeleteDestination);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.labelSearch);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(784, 54);
            this.panel1.TabIndex = 6;
            
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridViewDestinations);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 54);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(784, 486);
            this.panel2.TabIndex = 7;
            
            // 
            // DestinationsViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 540);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "DestinationsViewForm";
            this.Text = "Pregled destinacija";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDestinations)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewDestinations;
        private System.Windows.Forms.Button btnAddDestination;
        private System.Windows.Forms.Button btnEditDestination;
        private System.Windows.Forms.Button btnDeleteDestination;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}
