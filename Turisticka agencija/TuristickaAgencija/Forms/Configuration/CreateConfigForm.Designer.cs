using System.ComponentModel;

namespace TuristickaAgencija.Forms
{
    partial class CreateConfigForm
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
            this.labelAgencyName = new System.Windows.Forms.Label();
            this.txtAgencyName = new System.Windows.Forms.TextBox();
            this.labelDatabaseType = new System.Windows.Forms.Label();
            this.cmbDatabaseType = new System.Windows.Forms.ComboBox();
            this.labelConnectionString = new System.Windows.Forms.Label();
            this.txtConnectionString = new System.Windows.Forms.TextBox();
            this.labelExample = new System.Windows.Forms.Label();
            this.labelFileName = new System.Windows.Forms.Label();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(25, 118, 210); // plava boja
            this.labelTitle.Text = "✨ Kreiranje nove konfiguracije";
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(200, 20);
            this.labelTitle.TabIndex = 0;
            
            // 
            // labelAgencyName
            // 
            this.labelAgencyName.AutoSize = true;
            this.labelAgencyName.Location = new System.Drawing.Point(20, 60);
            this.labelAgencyName.Name = "labelAgencyName";
            this.labelAgencyName.Size = new System.Drawing.Size(85, 13);
            this.labelAgencyName.TabIndex = 1;
            this.labelAgencyName.Text = "Naziv agencije:";
            
            // 
            // txtAgencyName
            // 
            this.txtAgencyName.Location = new System.Drawing.Point(130, 57);
            this.txtAgencyName.Name = "txtAgencyName";
            this.txtAgencyName.Size = new System.Drawing.Size(280, 20);
            this.txtAgencyName.TabIndex = 2;
            
            // 
            // labelDatabaseType
            // 
            this.labelDatabaseType.AutoSize = true;
            this.labelDatabaseType.Location = new System.Drawing.Point(20, 90);
            this.labelDatabaseType.Name = "labelDatabaseType";
            this.labelDatabaseType.Size = new System.Drawing.Size(55, 13);
            this.labelDatabaseType.TabIndex = 3;
            this.labelDatabaseType.Text = "Tip baze:";
            
            // 
            // cmbDatabaseType
            // 
            this.cmbDatabaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDatabaseType.FormattingEnabled = true;
            this.cmbDatabaseType.Items.AddRange(new object[] {
                "SQLite",
                "MySQL"});
            this.cmbDatabaseType.Location = new System.Drawing.Point(130, 87);
            this.cmbDatabaseType.Name = "cmbDatabaseType";
            this.cmbDatabaseType.Size = new System.Drawing.Size(120, 21);
            this.cmbDatabaseType.TabIndex = 4;
            //this.cmbDatabaseType.SelectedIndexChanged += new System.EventHandler(this.cmbDatabaseType_SelectedIndexChanged);
            
            // 
            // labelConnectionString
            // 
            this.labelConnectionString.AutoSize = true;
            this.labelConnectionString.Location = new System.Drawing.Point(20, 120);
            this.labelConnectionString.Name = "labelConnectionString";
            this.labelConnectionString.Size = new System.Drawing.Size(95, 13);
            this.labelConnectionString.TabIndex = 5;
            this.labelConnectionString.Text = "Connection String:";
            
            // 
            // txtConnectionString
            // 
            this.txtConnectionString.Location = new System.Drawing.Point(130, 117);
            this.txtConnectionString.Multiline = true;
            this.txtConnectionString.Name = "txtConnectionString";
            this.txtConnectionString.Size = new System.Drawing.Size(280, 40);
            this.txtConnectionString.TabIndex = 6;
            
            // 
            // labelExample
            // 
            this.labelExample.AutoSize = true;
            this.labelExample.ForeColor = System.Drawing.SystemColors.GrayText;
            this.labelExample.Location = new System.Drawing.Point(130, 160);
            this.labelExample.Name = "labelExample";
            this.labelExample.Size = new System.Drawing.Size(45, 13);
            this.labelExample.TabIndex = 7;
            this.labelExample.Text = "Primer: ";
            
            // 
            // labelFileName
            // 
            this.labelFileName.AutoSize = true;
            this.labelFileName.Location = new System.Drawing.Point(20, 190);
            this.labelFileName.Name = "labelFileName";
            this.labelFileName.Size = new System.Drawing.Size(58, 13);
            this.labelFileName.TabIndex = 8;
            this.labelFileName.Text = "Ime fajla:";
            
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(130, 187);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(200, 20);
            this.txtFileName.TabIndex = 9;
            this.txtFileName.Text = "config_nova.txt";
            
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(130, 220);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(120, 30);
            this.btnTest.TabIndex = 10;
            this.btnTest.Text = "Testiraj konekciju";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Text = "💾 Sačuvaj";
            this.btnSave.Location = new System.Drawing.Point(250, 220);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 11;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            // 
            // btnCancel
            // 
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.BackColor = System.Drawing.Color.LightGray;
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Text = "✖ Otkaži";
            this.btnCancel.Location = new System.Drawing.Point(340, 220);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // 
            // CreateConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Size = new System.Drawing.Size(700, 500);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.labelFileName);
            this.Controls.Add(this.labelExample);
            this.Controls.Add(this.txtConnectionString);
            this.Controls.Add(this.labelConnectionString);
            this.Controls.Add(this.cmbDatabaseType);
            this.Controls.Add(this.labelDatabaseType);
            this.Controls.Add(this.txtAgencyName);
            this.Controls.Add(this.labelAgencyName);
            this.Controls.Add(this.labelTitle);
            this.Name = "CreateConfigForm";
            this.Text = "Kreiranje konfiguracije";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelAgencyName;
        private System.Windows.Forms.TextBox txtAgencyName;
        private System.Windows.Forms.Label labelDatabaseType;
        private System.Windows.Forms.ComboBox cmbDatabaseType;
        private System.Windows.Forms.Label labelConnectionString;
        private System.Windows.Forms.TextBox txtConnectionString;
        private System.Windows.Forms.Label labelExample;
        private System.Windows.Forms.Label labelFileName;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
