namespace TuristickaAgencija.Forms
{
    partial class ReservationForm
    {
        private System.ComponentModel.IContainer components = null;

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

        private void InitializeComponent()
        {
            this.dataGridViewReservations = new System.Windows.Forms.DataGridView();
            this.btnAddReservation = new System.Windows.Forms.Button();
            this.btnEditReservation = new System.Windows.Forms.Button();
            this.btnCancelReservation = new System.Windows.Forms.Button();
            this.btnDeleteReservation = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservations)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // dataGridViewReservations
            // 
            this.dataGridViewReservations.AllowUserToAddRows = false;
            this.dataGridViewReservations.AllowUserToDeleteRows = false;
            this.dataGridViewReservations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewReservations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReservations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewReservations.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewReservations.MultiSelect = false;
            this.dataGridViewReservations.Name = "dataGridViewReservations";
            this.dataGridViewReservations.ReadOnly = true;
            this.dataGridViewReservations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewReservations.Size = new System.Drawing.Size(1184, 459);
            this.dataGridViewReservations.TabIndex = 0;
            this.dataGridViewReservations.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridViewReservations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewReservations.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightSteelBlue;
            this.dataGridViewReservations.EnableHeadersVisualStyles = false;
            this.dataGridViewReservations.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // btnAddReservation
            // 
            this.btnAddReservation.Location = new System.Drawing.Point(15, 12);
            this.btnAddReservation.Name = "btnAddReservation";
            this.btnAddReservation.Size = new System.Drawing.Size(120, 35);
            this.btnAddReservation.TabIndex = 1;
            this.btnAddReservation.Text = "➕ Nova rezervacija";
            this.btnAddReservation.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnAddReservation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddReservation.UseVisualStyleBackColor = false;
            this.btnAddReservation.Click += new System.EventHandler(this.btnAddReservation_Click);
            
            // 
            // btnEditReservation
            // 
            this.btnEditReservation.Location = new System.Drawing.Point(145, 12);
            this.btnEditReservation.Name = "btnEditReservation";
            this.btnEditReservation.Size = new System.Drawing.Size(120, 35);
            this.btnEditReservation.TabIndex = 2;
            this.btnEditReservation.Text = "✏️ Izmeni rezervaciju";
            this.btnEditReservation.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnEditReservation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEditReservation.UseVisualStyleBackColor = false;
            this.btnEditReservation.Click += new System.EventHandler(this.btnEditReservation_Click);
            
            // 
            // btnCancelReservation
            // 
            this.btnCancelReservation.Location = new System.Drawing.Point(275, 12);
            this.btnCancelReservation.Name = "btnCancelReservation";
            this.btnCancelReservation.Size = new System.Drawing.Size(120, 35);
            this.btnCancelReservation.TabIndex = 3;
            this.btnCancelReservation.Text = "❌ Otkaži rezervaciju";
            this.btnCancelReservation.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnCancelReservation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancelReservation.UseVisualStyleBackColor = false;
            this.btnCancelReservation.Click += new System.EventHandler(this.btnCancelReservation_Click);
            
            // 
            // btnDeleteReservation
            // 
            this.btnDeleteReservation.Location = new System.Drawing.Point(405, 12);
            this.btnDeleteReservation.Name = "btnDeleteReservation";
            this.btnDeleteReservation.Size = new System.Drawing.Size(120, 35);
            this.btnDeleteReservation.TabIndex = 4;
            this.btnDeleteReservation.Text = "🗑️ Obriši rezervaciju";
            this.btnDeleteReservation.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.btnDeleteReservation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteReservation.UseVisualStyleBackColor = false;
            this.btnDeleteReservation.Click += new System.EventHandler(this.btnDeleteReservation_Click);
            
            // 
            // btnUndo
            // 
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnUndo.Location = new System.Drawing.Point(535, 12);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(80, 35);
            this.btnUndo.TabIndex = 10;
            this.btnUndo.Text = "↩️ Undo";
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUndo.UseVisualStyleBackColor = false;
            this.btnUndo.Enabled = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            
            // 
            // btnRedo
            // 
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnRedo.Location = new System.Drawing.Point(625, 12);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(80, 35);
            this.btnRedo.TabIndex = 11;
            this.btnRedo.Text = "↪️ Redo";
            this.btnRedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRedo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRedo.UseVisualStyleBackColor = false;
            this.btnRedo.Enabled = false;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(1020, 17);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(150, 25);
            this.txtSearch.TabIndex = 5;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            
            // 
            // labelSearch
            // 
            this.labelSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(960, 20);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(54, 15);
            this.labelSearch.TabIndex = 6;
            this.labelSearch.Text = "🔍 Pretraga:";
            this.labelSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelSearch.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // cmbStatus
            // 
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Svi statusi",
            "✅ Aktivna",
            "❌ Otkazana",
            "✅ Završena",
            "⏳ Čeka_Potvrdu"});
            this.cmbStatus.Location = new System.Drawing.Point(780, 17);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new Size(120, 25);
            this.cmbStatus.TabIndex = 7;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            
            // 
            // labelStatus
            // 
            this.labelStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(720, 20);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new Size(40, 15);
            this.labelStatus.TabIndex = 8;
            this.labelStatus.Text = "📊 Status:";
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnAddReservation);
            this.panel1.Controls.Add(this.btnEditReservation);
            this.panel1.Controls.Add(this.btnCancelReservation);
            this.panel1.Controls.Add(this.btnDeleteReservation);
            this.panel1.Controls.Add(this.btnUndo);
            this.panel1.Controls.Add(this.btnRedo);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Controls.Add(this.labelSearch);
            this.panel1.Controls.Add(this.cmbStatus);
            this.panel1.Controls.Add(this.labelStatus);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1184, 60);
            this.panel1.TabIndex = 9;
            this.panel1.BackColor = System.Drawing.Color.FromArgb(240, 248, 255);
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridViewReservations);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 60);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1184, 453);
            this.panel2.TabIndex = 10;
            
            // 
            // ReservationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 713);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "ReservationForm";
            this.Text = "📋 Rezervacije";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReservations)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            
            // Set default selection
            this.cmbStatus.SelectedIndex = 0;
        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewReservations;
        private System.Windows.Forms.Button btnAddReservation;
        private System.Windows.Forms.Button btnEditReservation;
        private System.Windows.Forms.Button btnCancelReservation;
        private System.Windows.Forms.Button btnDeleteReservation;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}
