namespace TuristickaAgencija.Forms
{
    partial class AddPackageForm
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
            this.labelNaziv = new System.Windows.Forms.Label();
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.labelCena = new System.Windows.Forms.Label();
            this.nudCena = new System.Windows.Forms.NumericUpDown();
            this.labelVrstaPaketa = new System.Windows.Forms.Label();
            this.cmbVrstaPaketa = new System.Windows.Forms.ComboBox();
            this.labelOpis = new System.Windows.Forms.Label();
            this.txtOpis = new System.Windows.Forms.TextBox();
            this.labelDestinacija = new System.Windows.Forms.Label();
            this.txtDestinacija = new System.Windows.Forms.TextBox();
            this.labelTipPrevoza = new System.Windows.Forms.Label();
            this.cmbTipPrevoza = new System.Windows.Forms.ComboBox();
            this.labelBrojDana = new System.Windows.Forms.Label();
            this.nudBrojDana = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBrojDana)).BeginInit();
            this.SuspendLayout();
            
            // 
            // labelNaziv
            // 
            this.labelNaziv.AutoSize = true;
            this.labelNaziv.Location = new System.Drawing.Point(30, 30);
            this.labelNaziv.Name = "labelNaziv";
            this.labelNaziv.Size = new System.Drawing.Size(67, 13);
            this.labelNaziv.TabIndex = 0;
            this.labelNaziv.Text = "Naziv paketa:";
            
            // 
            // txtNaziv
            // 
            this.txtNaziv.Location = new System.Drawing.Point(150, 27);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(300, 20);
            this.txtNaziv.TabIndex = 1;
            
            // 
            // labelCena
            // 
            this.labelCena.AutoSize = true;
            this.labelCena.Location = new System.Drawing.Point(30, 60);
            this.labelCena.Name = "labelCena";
            this.labelCena.Size = new System.Drawing.Size(62, 13);
            this.labelCena.TabIndex = 2;
            this.labelCena.Text = "Cena (RSD):";
            
            // 
            // nudCena
            // 
            this.nudCena.DecimalPlaces = 2;
            this.nudCena.Location = new System.Drawing.Point(150, 58);
            this.nudCena.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudCena.Name = "nudCena";
            this.nudCena.Size = new System.Drawing.Size(120, 20);
            this.nudCena.TabIndex = 3;
            this.nudCena.ThousandsSeparator = true;
            
            // 
            // labelVrstaPaketa
            // 
            this.labelVrstaPaketa.AutoSize = true;
            this.labelVrstaPaketa.Location = new System.Drawing.Point(30, 90);
            this.labelVrstaPaketa.Name = "labelVrstaPaketa";
            this.labelVrstaPaketa.Size = new System.Drawing.Size(67, 13);
            this.labelVrstaPaketa.TabIndex = 4;
            this.labelVrstaPaketa.Text = "Vrsta paketa:";
            
            // 
            // cmbVrstaPaketa
            // 
            this.cmbVrstaPaketa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVrstaPaketa.FormattingEnabled = true;
            this.cmbVrstaPaketa.Items.AddRange(new object[] {
            "More",
            "Planine",
            "Ekskurzija",
            "Krstarenje"});
            this.cmbVrstaPaketa.Location = new System.Drawing.Point(150, 87);
            this.cmbVrstaPaketa.Name = "cmbVrstaPaketa";
            this.cmbVrstaPaketa.Size = new System.Drawing.Size(150, 21);
            this.cmbVrstaPaketa.TabIndex = 5;
            
            // 
            // labelOpis
            // 
            this.labelOpis.AutoSize = true;
            this.labelOpis.Location = new System.Drawing.Point(30, 120);
            this.labelOpis.Name = "labelOpis";
            this.labelOpis.Size = new System.Drawing.Size(31, 13);
            this.labelOpis.TabIndex = 6;
            this.labelOpis.Text = "Opis:";
            
            // 
            // txtOpis
            // 
            this.txtOpis.Location = new System.Drawing.Point(150, 117);
            this.txtOpis.Multiline = true;
            this.txtOpis.Name = "txtOpis";
            this.txtOpis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOpis.Size = new System.Drawing.Size(300, 80);
            this.txtOpis.TabIndex = 7;
            
            // 
            // labelDestinacija
            // 
            this.labelDestinacija.AutoSize = true;
            this.labelDestinacija.Location = new System.Drawing.Point(30, 210);
            this.labelDestinacija.Name = "labelDestinacija";
            this.labelDestinacija.Size = new System.Drawing.Size(62, 13);
            this.labelDestinacija.TabIndex = 8;
            this.labelDestinacija.Text = "Destinacija:";
            
            // 
            // txtDestinacija
            // 
            this.txtDestinacija.Location = new System.Drawing.Point(150, 207);
            this.txtDestinacija.Name = "txtDestinacija";
            this.txtDestinacija.Size = new System.Drawing.Size(200, 20);
            this.txtDestinacija.TabIndex = 9;
            
            // 
            // labelTipPrevoza
            // 
            this.labelTipPrevoza.AutoSize = true;
            this.labelTipPrevoza.Location = new System.Drawing.Point(30, 240);
            this.labelTipPrevoza.Name = "labelTipPrevoza";
            this.labelTipPrevoza.Size = new System.Drawing.Size(67, 13);
            this.labelTipPrevoza.TabIndex = 10;
            this.labelTipPrevoza.Text = "Tip prevoza:";
            
            // 
            // cmbTipPrevoza
            // 
            this.cmbTipPrevoza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipPrevoza.FormattingEnabled = true;
            this.cmbTipPrevoza.Items.AddRange(new object[] {
            "Autobus",
            "Avion",
            "Voz",
            "Automobil",
            "Brod"});
            this.cmbTipPrevoza.Location = new System.Drawing.Point(150, 237);
            this.cmbTipPrevoza.Name = "cmbTipPrevoza";
            this.cmbTipPrevoza.Size = new System.Drawing.Size(150, 21);
            this.cmbTipPrevoza.TabIndex = 11;
            
            // 
            // labelBrojDana
            // 
            this.labelBrojDana.AutoSize = true;
            this.labelBrojDana.Location = new System.Drawing.Point(30, 270);
            this.labelBrojDana.Name = "labelBrojDana";
            this.labelBrojDana.Size = new System.Drawing.Size(57, 13);
            this.labelBrojDana.TabIndex = 12;
            this.labelBrojDana.Text = "Broj dana:";
            
            // 
            // nudBrojDana
            // 
            this.nudBrojDana.Location = new System.Drawing.Point(150, 268);
            this.nudBrojDana.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudBrojDana.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBrojDana.Name = "nudBrojDana";
            this.nudBrojDana.Size = new System.Drawing.Size(80, 20);
            this.nudBrojDana.TabIndex = 13;
            this.nudBrojDana.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(250, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Sačuvaj";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(360, 330);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 15;
            this.btnCancel.Text = "Otkaži";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(330, 12);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(100, 30);
            this.btnUndo.TabIndex = 8;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            
            // 
            // btnRedo
            // 
            this.btnRedo.Location = new System.Drawing.Point(436, 12);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(100, 30);
            this.btnRedo.TabIndex = 9;
            this.btnRedo.Text = "Redo";
            this.btnRedo.UseVisualStyleBackColor = true;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            
            // 
            // AddPackageForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.btnRedo);
            this.Controls.Add(this.btnUndo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.nudBrojDana);
            this.Controls.Add(this.labelBrojDana);
            this.Controls.Add(this.cmbTipPrevoza);
            this.Controls.Add(this.labelTipPrevoza);
            this.Controls.Add(this.txtDestinacija);
            this.Controls.Add(this.labelDestinacija);
            this.Controls.Add(this.txtOpis);
            this.Controls.Add(this.labelOpis);
            this.Controls.Add(this.cmbVrstaPaketa);
            this.Controls.Add(this.labelVrstaPaketa);
            this.Controls.Add(this.nudCena);
            this.Controls.Add(this.labelCena);
            this.Controls.Add(this.txtNaziv);
            this.Controls.Add(this.labelNaziv);
            this.Name = "AddPackageForm";
            this.Text = "Dodaj paket";
            ((System.ComponentModel.ISupportInitialize)(this.nudCena)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBrojDana)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelNaziv;
        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.Label labelCena;
        private System.Windows.Forms.NumericUpDown nudCena;
        private System.Windows.Forms.Label labelVrstaPaketa;
        private System.Windows.Forms.ComboBox cmbVrstaPaketa;
        private System.Windows.Forms.Label labelOpis;
        private System.Windows.Forms.TextBox txtOpis;
        private System.Windows.Forms.Label labelDestinacija;
        private System.Windows.Forms.TextBox txtDestinacija;
        private System.Windows.Forms.Label labelTipPrevoza;
        private System.Windows.Forms.ComboBox cmbTipPrevoza;
        private System.Windows.Forms.Label labelBrojDana;
        private System.Windows.Forms.NumericUpDown nudBrojDana;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;
    }
}
