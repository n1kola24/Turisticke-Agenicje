using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class AddClientForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel   headerPanel;
        private Label   lblHeader;
        private Panel   footerPanel;
        private Button  btnSave;
        private Button  btnCancel;
        private Button  btnUndo;
        private Button  btnRedo;

        private Label   labelIme;
        private TextBox txtIme;
        private Label   labelPrezime;
        private TextBox txtPrezime;
        private Label   labelBrojPasosa;
        private TextBox txtBrojPasosa;
        private Label   labelDatumRodjenja;
        private DateTimePicker dateTimePicker;
        private Label   labelEmail;
        private TextBox txtEmail;
        private Label   labelBrojTelefona;
        private TextBox txtBrojTelefona;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.headerPanel       = new System.Windows.Forms.Panel();
            this.lblHeader         = new System.Windows.Forms.Label();
            this.footerPanel       = new System.Windows.Forms.Panel();
            this.btnSave           = new System.Windows.Forms.Button();
            this.btnCancel         = new System.Windows.Forms.Button();
            this.btnUndo           = new System.Windows.Forms.Button();
            this.btnRedo           = new System.Windows.Forms.Button();
            this.labelIme          = new System.Windows.Forms.Label();
            this.txtIme            = new System.Windows.Forms.TextBox();
            this.txtIme.Name       = "txtIme";
            this.labelPrezime      = new System.Windows.Forms.Label();
            this.txtPrezime        = new System.Windows.Forms.TextBox();
            this.txtPrezime.Name    = "txtPrezime";
            this.labelBrojPasosa   = new System.Windows.Forms.Label();
            this.txtBrojPasosa     = new System.Windows.Forms.TextBox();
            this.txtBrojPasosa.Name = "txtBrojPasosa";
            this.labelDatumRodjenja= new System.Windows.Forms.Label();
            this.dateTimePicker    = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker.Name = "dateTimePicker";
            this.labelEmail        = new System.Windows.Forms.Label();
            this.txtEmail          = new System.Windows.Forms.TextBox();
            this.txtEmail.Name     = "txtEmail";
            this.labelBrojTelefona = new System.Windows.Forms.Label();
            this.txtBrojTelefona   = new System.Windows.Forms.TextBox();
            this.txtBrojTelefona.Name = "txtBrojTelefona";
            this.headerPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblHeader);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(560, 60);
            this.headerPanel.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(20, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(124, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "➕ Dodaj klijenta";
            // 
            // footerPanel
            // 
            this.footerPanel.Controls.Add(this.btnSave);
            this.footerPanel.Controls.Add(this.btnCancel);
            this.footerPanel.Controls.Add(this.btnUndo);
            this.footerPanel.Controls.Add(this.btnRedo);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 460);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(560, 60);
            this.footerPanel.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(340, 14);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 32);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "➕ Dodaj";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(446, 14);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 32);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "❌ Otkaži";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(12, 14);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(80, 32);
            this.btnUndo.TabIndex = 9;
            this.btnUndo.Text = "↩️ Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnRedo
            // 
            this.btnRedo.Location = new System.Drawing.Point(98, 14);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(80, 32);
            this.btnRedo.TabIndex = 10;
            this.btnRedo.Text = "↪️ Redo";
            this.btnRedo.UseVisualStyleBackColor = true;
            this.btnRedo.Click += new System.EventHandler(this.btnRedo_Click);
            // 
            // labels/inputs – raspored je u ArrangeLayout()
            // 
            this.labelIme.AutoSize = true;           this.labelIme.Text = "Ime:";
            this.labelPrezime.AutoSize = true;       this.labelPrezime.Text = "Prezime:";
            this.labelBrojPasosa.AutoSize = true;    this.labelBrojPasosa.Text = "Broj pasoša:";
            this.labelDatumRodjenja.AutoSize = true; this.labelDatumRodjenja.Text = "Datum rođenja:";
            this.labelEmail.AutoSize = true;         this.labelEmail.Text = "Email:";
            this.labelBrojTelefona.AutoSize = true;  this.labelBrojTelefona.Text = "Broj telefona:";

            // Set TabIndex for proper tab navigation order
            this.txtIme.TabIndex = 1;
            this.txtPrezime.TabIndex = 2;
            this.txtBrojPasosa.TabIndex = 3;
            this.dateTimePicker.TabIndex = 4;
            this.txtEmail.TabIndex = 5;
            this.txtBrojTelefona.TabIndex = 6;

            this.txtEmail.Leave       += new System.EventHandler(this.txtEmail_Leave);
            this.txtBrojPasosa.Leave  += new System.EventHandler(this.txtBrojPasosa_Leave);

            // 
            // AddClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 520);
            this.Controls.Add(this.labelBrojTelefona);
            this.Controls.Add(this.txtBrojTelefona);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.labelDatumRodjenja);
            this.Controls.Add(this.dateTimePicker);
            this.Controls.Add(this.labelBrojPasosa);
            this.Controls.Add(this.txtBrojPasosa);
            this.Controls.Add(this.labelPrezime);
            this.Controls.Add(this.txtPrezime);
            this.Controls.Add(this.labelIme);
            this.Controls.Add(this.txtIme);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.headerPanel);
            this.Name = "AddClientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
