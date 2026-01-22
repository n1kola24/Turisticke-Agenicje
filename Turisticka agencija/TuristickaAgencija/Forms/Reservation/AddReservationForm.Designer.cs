namespace TuristickaAgencija.Forms
{
    partial class AddReservationForm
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
            this.labelClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.labelPackage = new System.Windows.Forms.Label();
            this.cmbPackage = new System.Windows.Forms.ComboBox();
            this.labelDatumRezervacije = new System.Windows.Forms.Label();
            this.dtpDatumRezervacije = new System.Windows.Forms.DateTimePicker();
            this.labelDatumPutovanja = new System.Windows.Forms.Label();
            this.dtpDatumPutovanja = new System.Windows.Forms.DateTimePicker();
            this.labelBrojPutnika = new System.Windows.Forms.Label();
            this.nudBrojPutnika = new System.Windows.Forms.NumericUpDown();
            this.labelUkupnaCena = new System.Windows.Forms.Label();
            this.nudUkupnaCena = new System.Windows.Forms.NumericUpDown();
            this.labelStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.labelNapomene = new System.Windows.Forms.Label();
            this.txtNapomene = new System.Windows.Forms.TextBox();
            this.lblPackageInfo = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBoxPackageInfo = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudBrojPutnika)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUkupnaCena)).BeginInit();
            this.groupBoxPackageInfo.SuspendLayout();
            this.SuspendLayout();
            
            // 
            // labelClient
            // 
            this.labelClient.AutoSize = true;
            this.labelClient.Location = new System.Drawing.Point(30, 30);
            this.labelClient.Name = "labelClient";
            this.labelClient.Size = new System.Drawing.Size(50, 15);
            this.labelClient.TabIndex = 0;
            this.labelClient.Text = "👤 Klijent:";
            this.labelClient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelClient.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.FormattingEnabled = true;
            this.cmbClient.Location = new System.Drawing.Point(150, 27);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(300, 25);
            this.cmbClient.TabIndex = 1;
            this.cmbClient.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // labelPackage
            // 
            this.labelPackage.AutoSize = true;
            this.labelPackage.Location = new System.Drawing.Point(30, 60);
            this.labelPackage.Name = "labelPackage";
            this.labelPackage.Size = new System.Drawing.Size(50, 15);
            this.labelPackage.TabIndex = 2;
            this.labelPackage.Text = "📦 Paket:";
            this.labelPackage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelPackage.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // cmbPackage
            // 
            this.cmbPackage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPackage.FormattingEnabled = true;
            this.cmbPackage.Location = new System.Drawing.Point(150, 57);
            this.cmbPackage.Name = "cmbPackage";
            this.cmbPackage.Size = new System.Drawing.Size(300, 25);
            this.cmbPackage.TabIndex = 3;
            this.cmbPackage.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // labelDatumRezervacije
            // 
            this.labelDatumRezervacije.AutoSize = true;
            this.labelDatumRezervacije.Location = new System.Drawing.Point(30, 210);
            this.labelDatumRezervacije.Name = "labelDatumRezervacije";
            this.labelDatumRezervacije.Size = new System.Drawing.Size(110, 15);
            this.labelDatumRezervacije.TabIndex = 4;
            this.labelDatumRezervacije.Text = "📅 Datum rezervacije:";
            this.labelDatumRezervacije.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelDatumRezervacije.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // dtpDatumRezervacije
            // 
            this.dtpDatumRezervacije.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatumRezervacije.Location = new System.Drawing.Point(150, 207);
            this.dtpDatumRezervacije.Name = "dtpDatumRezervacije";
            this.dtpDatumRezervacije.Size = new System.Drawing.Size(150, 25);
            this.dtpDatumRezervacije.TabIndex = 5;
            this.dtpDatumRezervacije.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // labelDatumPutovanja
            // 
            this.labelDatumPutovanja.AutoSize = true;
            this.labelDatumPutovanja.Location = new System.Drawing.Point(30, 240);
            this.labelDatumPutovanja.Name = "labelDatumPutovanja";
            this.labelDatumPutovanja.Size = new System.Drawing.Size(100, 15);
            this.labelDatumPutovanja.TabIndex = 6;
            this.labelDatumPutovanja.Text = "✈️ Datum putovanja:";
            this.labelDatumPutovanja.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelDatumPutovanja.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // dtpDatumPutovanja
            // 
            this.dtpDatumPutovanja.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDatumPutovanja.Location = new System.Drawing.Point(150, 237);
            this.dtpDatumPutovanja.Name = "dtpDatumPutovanja";
            this.dtpDatumPutovanja.Size = new System.Drawing.Size(150, 25);
            this.dtpDatumPutovanja.TabIndex = 7;
            this.dtpDatumPutovanja.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // labelBrojPutnika
            // 
            this.labelBrojPutnika.AutoSize = true;
            this.labelBrojPutnika.Location = new System.Drawing.Point(30, 270);
            this.labelBrojPutnika.Name = "labelBrojPutnika";
            this.labelBrojPutnika.Size = new System.Drawing.Size(80, 15);
            this.labelBrojPutnika.TabIndex = 8;
            this.labelBrojPutnika.Text = "👥 Broj putnika:";
            this.labelBrojPutnika.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelBrojPutnika.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // nudBrojPutnika
            // 
            this.nudBrojPutnika.Location = new System.Drawing.Point(150, 268);
            this.nudBrojPutnika.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudBrojPutnika.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBrojPutnika.Name = "nudBrojPutnika";
            this.nudBrojPutnika.Size = new System.Drawing.Size(80, 25);
            this.nudBrojPutnika.TabIndex = 9;
            this.nudBrojPutnika.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudBrojPutnika.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBrojPutnika.ValueChanged += new System.EventHandler(this.nudBrojPutnika_ValueChanged);
            
            // 
            // labelUkupnaCena
            // 
            this.labelUkupnaCena.AutoSize = true;
            this.labelUkupnaCena.Location = new System.Drawing.Point(30, 300);
            this.labelUkupnaCena.Name = "labelUkupnaCena";
            this.labelUkupnaCena.Size = new System.Drawing.Size(100, 15);
            this.labelUkupnaCena.TabIndex = 10;
            this.labelUkupnaCena.Text = "💰 Ukupna cena (RSD):";
            this.labelUkupnaCena.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelUkupnaCena.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // nudUkupnaCena
            // 
            this.nudUkupnaCena.DecimalPlaces = 2;
            this.nudUkupnaCena.Location = new System.Drawing.Point(150, 298);
            this.nudUkupnaCena.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudUkupnaCena.Name = "nudUkupnaCena";
            this.nudUkupnaCena.ReadOnly = true;
            this.nudUkupnaCena.Size = new System.Drawing.Size(120, 25);
            this.nudUkupnaCena.TabIndex = 11;
            this.nudUkupnaCena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudUkupnaCena.ThousandsSeparator = true;
            
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(30, 330);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(50, 15);
            this.labelStatus.TabIndex = 12;
            this.labelStatus.Text = "📊 Status:";
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "✅ Aktivna",
            "❌ Otkazana",
            "✅ Završena",
            "⏳ Čeka_Potvrdu"});
            this.cmbStatus.Location = new System.Drawing.Point(150, 327);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(150, 25);
            this.cmbStatus.TabIndex = 13;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            
            // 
            // labelNapomene
            // 
            this.labelNapomene.AutoSize = true;
            this.labelNapomene.Location = new System.Drawing.Point(30, 360);
            this.labelNapomene.Name = "labelNapomene";
            this.labelNapomene.Size = new System.Drawing.Size(70, 15);
            this.labelNapomene.TabIndex = 14;
            this.labelNapomene.Text = "📝 Napomene:";
            this.labelNapomene.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelNapomene.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // txtNapomene
            // 
            this.txtNapomene.Location = new System.Drawing.Point(150, 357);
            this.txtNapomene.Multiline = true;
            this.txtNapomene.Name = "txtNapomene";
            this.txtNapomene.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNapomene.Size = new System.Drawing.Size(300, 60);
            this.txtNapomene.TabIndex = 15;
            this.txtNapomene.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNapomene.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            
            // 
            // lblPackageInfo
            // 
            this.lblPackageInfo.Location = new System.Drawing.Point(6, 16);
            this.lblPackageInfo.Name = "lblPackageInfo";
            this.lblPackageInfo.Size = new System.Drawing.Size(580, 80);
            this.lblPackageInfo.TabIndex = 16;
            this.lblPackageInfo.Text = "Izaberite paket za više informacija.";
            
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(250, 430);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "💾 Sačuvaj";
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(380, 430);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 35);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "❌ Otkaži";
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // 
            // groupBoxPackageInfo
            // 
            this.groupBoxPackageInfo.Controls.Add(this.lblPackageInfo);
            this.groupBoxPackageInfo.Location = new System.Drawing.Point(30, 90);
            this.groupBoxPackageInfo.Name = "groupBoxPackageInfo";
            this.groupBoxPackageInfo.Size = new System.Drawing.Size(590, 100);
            this.groupBoxPackageInfo.TabIndex = 19;
            this.groupBoxPackageInfo.TabStop = false;
            this.groupBoxPackageInfo.Text = "📋 Informacije o paketu";
            this.groupBoxPackageInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxPackageInfo.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            
            // 
            // AddReservationForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(650, 600);
            this.Controls.Add(this.groupBoxPackageInfo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtNapomene);
            this.Controls.Add(this.labelNapomene);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.nudUkupnaCena);
            this.Controls.Add(this.labelUkupnaCena);
            this.Controls.Add(this.nudBrojPutnika);
            this.Controls.Add(this.labelBrojPutnika);
            this.Controls.Add(this.dtpDatumPutovanja);
            this.Controls.Add(this.labelDatumPutovanja);
            this.Controls.Add(this.dtpDatumRezervacije);
            this.Controls.Add(this.labelDatumRezervacije);
            this.Controls.Add(this.cmbPackage);
            this.Controls.Add(this.labelPackage);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.labelClient);
            this.Name = "AddReservationForm";
            this.Text = "📋 Nova rezervacija";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            ((System.ComponentModel.ISupportInitialize)(this.nudBrojPutnika)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUkupnaCena)).EndInit();
            this.groupBoxPackageInfo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label labelPackage;
        private System.Windows.Forms.ComboBox cmbPackage;
        private System.Windows.Forms.Label labelDatumRezervacije;
        private System.Windows.Forms.DateTimePicker dtpDatumRezervacije;
        private System.Windows.Forms.Label labelDatumPutovanja;
        private System.Windows.Forms.DateTimePicker dtpDatumPutovanja;
        private System.Windows.Forms.Label labelBrojPutnika;
        private System.Windows.Forms.NumericUpDown nudBrojPutnika;
        private System.Windows.Forms.Label labelUkupnaCena;
        private System.Windows.Forms.NumericUpDown nudUkupnaCena;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label labelNapomene;
        private System.Windows.Forms.TextBox txtNapomene;
        private System.Windows.Forms.Label lblPackageInfo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox groupBoxPackageInfo;
    }
}
