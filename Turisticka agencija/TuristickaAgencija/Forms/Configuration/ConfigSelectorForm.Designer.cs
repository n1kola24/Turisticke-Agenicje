namespace TuristickaAgencija.Forms
{
    partial class ConfigSelectorForm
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelInstructions = new System.Windows.Forms.Label();
            this.radioButtonSQLite = new System.Windows.Forms.RadioButton();
            this.radioButtonMySQL = new System.Windows.Forms.RadioButton();
            this.groupBoxPreview = new System.Windows.Forms.GroupBox();
            this.labelAgencyName = new System.Windows.Forms.Label();
            this.labelConnectionString = new System.Windows.Forms.Label();
            this.labelDatabaseType = new System.Windows.Forms.Label();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBoxPreview.SuspendLayout();
            this.SuspendLayout();
            
            // Form
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(135, 206, 235); // sky blue
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelTitle.Padding = new Padding(0, 10, 0, 10);
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTitle.Height = 50;
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(272, 20);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Izbor konfiguracije baze podataka";
            
            // 
            // labelInstructions
            // 
            this.labelInstructions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.labelInstructions.ForeColor = System.Drawing.Color.FromArgb(66, 66, 66);
            this.labelInstructions.AutoSize = true;
            this.labelInstructions.Location = new System.Drawing.Point(20, 50);
            this.labelInstructions.Name = "labelInstructions";
            this.labelInstructions.Size = new System.Drawing.Size(200, 13);
            this.labelInstructions.TabIndex = 1;
            this.labelInstructions.Text = "Izaberite tip baze podataka:";
            
            // 
            // radioButtonSQLite
            // 
            this.radioButtonSQLite.Font = new System.Drawing.Font("Segoe UI", 10F);
            radioButtonSQLite.ForeColor = radioButtonSQLite.Checked ? System.Drawing.Color.FromArgb(0, 120, 215) : System.Drawing.Color.FromArgb(33, 33, 33);
            this.radioButtonSQLite.AutoSize = true;
            this.radioButtonSQLite.Checked = true;
            this.radioButtonSQLite.Location = new System.Drawing.Point(40, 80);
            this.radioButtonSQLite.Name = "radioButtonSQLite";
            this.radioButtonSQLite.Size = new System.Drawing.Size(180, 17);
            this.radioButtonSQLite.TabIndex = 2;
            this.radioButtonSQLite.TabStop = true;
            this.radioButtonSQLite.Text = "SQLite baza (lokalna baza podataka)";
            this.radioButtonSQLite.UseVisualStyleBackColor = true;
            this.radioButtonSQLite.CheckedChanged += new System.EventHandler(this.OnDatabaseTypeChanged);
            
            // 
            // radioButtonMySQL
            // 
            this.radioButtonMySQL.Font = new System.Drawing.Font("Segoe UI", 10F);
            radioButtonMySQL.ForeColor = radioButtonMySQL.Checked ? System.Drawing.Color.FromArgb(0, 120, 215) : System.Drawing.Color.FromArgb(33, 33, 33);
            this.radioButtonMySQL.AutoSize = true;
            this.radioButtonMySQL.Location = new System.Drawing.Point(40, 110);
            this.radioButtonMySQL.Name = "radioButtonMySQL";
            this.radioButtonMySQL.Size = new System.Drawing.Size(190, 17);
            this.radioButtonMySQL.TabIndex = 3;
            this.radioButtonMySQL.Text = "MySQL baza (server baza podataka)";
            this.radioButtonMySQL.UseVisualStyleBackColor = true;
            this.radioButtonMySQL.CheckedChanged += new System.EventHandler(this.OnDatabaseTypeChanged);
            
            // 
            // groupBoxPreview
            //
            this.groupBoxPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxPreview.ForeColor = System.Drawing.Color.FromArgb(33, 33, 33);
            this.groupBoxPreview.BackColor = System.Drawing.Color.White;
            //this.groupBoxPreview.Padding = new System.Windows.Forms.Padding(10);
            this.groupBoxPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            // this.groupBoxPreview.Paint += (s, e) => {
            //     e.Graphics.DrawRectangle(new Pen(System.Drawing.Color.FromArgb(135, 206, 235), 2),
            //         this.groupBoxPreview.DisplayRectangle);
            // };
            this.groupBoxPreview.Controls.Add(this.labelDatabaseType);
            this.groupBoxPreview.Controls.Add(this.labelConnectionString);
            this.groupBoxPreview.Controls.Add(this.labelAgencyName);
            this.groupBoxPreview.Location = new System.Drawing.Point(20, 150);
            this.groupBoxPreview.Name = "groupBoxPreview";
            this.groupBoxPreview.Size = new System.Drawing.Size(540, 120);
            this.groupBoxPreview.TabIndex = 4;
            this.groupBoxPreview.TabStop = false;
            this.groupBoxPreview.Text = "Pregled konfiguracije";
            
            // 
            // labelAgencyName
            // 
            this.labelAgencyName.AutoSize = true;
            this.labelAgencyName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAgencyName.ForeColor = System.Drawing.Color.DimGray;
            this.labelAgencyName.Location = new System.Drawing.Point(10, 25);
            this.labelAgencyName.Name = "labelAgencyName";
            this.labelAgencyName.Size = new System.Drawing.Size(120, 13);
            this.labelAgencyName.TabIndex = 0;
            this.labelAgencyName.Text = "Naziv agencije: N/A";
            
            // 
            // labelConnectionString
            // 
            this.labelConnectionString.AutoSize = true;
            this.labelConnectionString.Location = new System.Drawing.Point(10, 50);
            this.labelConnectionString.Name = "labelConnectionString";
            this.labelConnectionString.Size = new System.Drawing.Size(130, 13);
            this.labelConnectionString.TabIndex = 1;
            this.labelConnectionString.Text = "Connection String: N/A";
            
            // 
            // labelDatabaseType
            // 
            this.labelDatabaseType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDatabaseType.ForeColor = System.Drawing.Color.DimGray;
            this.labelDatabaseType.AutoSize = true;
            this.labelDatabaseType.Location = new System.Drawing.Point(10, 75);
            this.labelDatabaseType.Name = "labelDatabaseType";
            this.labelDatabaseType.Size = new System.Drawing.Size(75, 13);
            this.labelDatabaseType.TabIndex = 2;
            this.labelDatabaseType.Text = "Tip baze: N/A";
            
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(135, 206, 235);
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelect.FlatAppearance.BorderSize = 0;
            this.btnSelect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(100, 181, 246); // svetlija plava
            this.btnSelect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSelect.Location = new System.Drawing.Point(350, 300);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(100, 30);
            this.btnSelect.TabIndex = 5;
            this.btnSelect.Text = "Izaberi";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gainsboro;
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(460, 300);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Otkaži";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // 
            // ConfigSelectorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Size = new System.Drawing.Size(600, 380);
            this.MinimumSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.groupBoxPreview);
            this.Controls.Add(this.radioButtonMySQL);
            this.Controls.Add(this.radioButtonSQLite);
            this.Controls.Add(this.labelInstructions);
            this.Controls.Add(this.labelTitle);
            this.Name = "ConfigSelectorForm";
            this.Text = "Izbor konfiguracije";
            this.groupBoxPreview.ResumeLayout(false);
            this.groupBoxPreview.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelInstructions;
        private System.Windows.Forms.RadioButton radioButtonSQLite;
        private System.Windows.Forms.RadioButton radioButtonMySQL;
        private System.Windows.Forms.GroupBox groupBoxPreview;
        private System.Windows.Forms.Label labelAgencyName;
        private System.Windows.Forms.Label labelConnectionString;
        private System.Windows.Forms.Label labelDatabaseType;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnCancel;
    }
}