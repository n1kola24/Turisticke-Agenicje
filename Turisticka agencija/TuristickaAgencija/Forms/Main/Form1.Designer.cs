﻿namespace TuristickaAgencija
{
    partial class MainForm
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
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageClients = new System.Windows.Forms.TabPage();
            this.tabPagePackages = new System.Windows.Forms.TabPage();
            this.tabPageReservations = new System.Windows.Forms.TabPage();
            this.tabPageBackup = new System.Windows.Forms.TabPage();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.statusStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 60;
            this.panelHeader.Controls.Add(this.lblTitle);
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "🏖️ Turistička Agencija";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 675);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 26);
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.White;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Text = "✅ Spreman";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageClients);
            this.tabControl1.Controls.Add(this.tabPagePackages);
            this.tabControl1.Controls.Add(this.tabPageReservations);
            this.tabControl1.Controls.Add(this.tabPageBackup);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Size = new System.Drawing.Size(1200, 615);
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.Normal;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F);
            // 
            // tabPageClients
            // 
            this.tabPageClients.Text = "👥 Klijenti";
            this.tabPageClients.BackColor = System.Drawing.Color.White;
            // 
            // tabPagePackages
            // 
            this.tabPagePackages.Text = "✈️ Paketi";
            this.tabPagePackages.BackColor = System.Drawing.Color.White;
            // 
            // tabPageReservations
            // 
            this.tabPageReservations.Text = "📋 Rezervacije";
            this.tabPageReservations.BackColor = System.Drawing.Color.White;
            // 
            // tabPageBackup
            // 
            this.tabPageBackup.Text = "💾 Backup";
            this.tabPageBackup.BackColor = System.Drawing.Color.White;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1200, 701);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.statusStrip1);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🏖️ Turistička Agencija";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region Windows Form Designer generated controls

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem klijentiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paketiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rezervacijeToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageClients;
        private System.Windows.Forms.TabPage tabPagePackages;
        private System.Windows.Forms.TabPage tabPageReservations;
        private System.Windows.Forms.TabPage tabPageBackup;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;

        #endregion
    }
}
