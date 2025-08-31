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
            
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(272, 20);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Izbor konfiguracije baze podataka";
            
            // 
            // labelInstructions
            // 
            this.labelInstructions.AutoSize = true;
            this.labelInstructions.Location = new System.Drawing.Point(20, 50);
            this.labelInstructions.Name = "labelInstructions";
            this.labelInstructions.Size = new System.Drawing.Size(200, 13);
            this.labelInstructions.TabIndex = 1;
            this.labelInstructions.Text = "Izaberite tip baze podataka:";
            
            // 
            // radioButtonSQLite
            // 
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
            this.labelDatabaseType.AutoSize = true;
            this.labelDatabaseType.Location = new System.Drawing.Point(10, 75);
            this.labelDatabaseType.Name = "labelDatabaseType";
            this.labelDatabaseType.Size = new System.Drawing.Size(75, 13);
            this.labelDatabaseType.TabIndex = 2;
            this.labelDatabaseType.Text = "Tip baze: N/A";
            
            // 
            // btnSelect
            // 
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