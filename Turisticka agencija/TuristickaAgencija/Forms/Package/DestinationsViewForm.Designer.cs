using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class DestinationsViewForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblTitle;
        private Button btnAddDestination;
        private Button btnEditDestination;
        private Button btnDeleteDestination;
        private Label labelSearch;
        private TextBox txtSearch;
        private DataGridView dataGridViewDestinations;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            btnAddDestination = new Button();
            btnEditDestination = new Button();
            btnDeleteDestination = new Button();
            labelSearch = new Label();
            txtSearch = new TextBox();
            dataGridViewDestinations = new DataGridView();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();

            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewDestinations)).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // header
            panelHeader.BackColor = Color.FromArgb(45, 95, 150);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 60;
            panelHeader.Controls.Add(lblTitle);

            lblTitle.Text = "🌍 Lista destinacija";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;

            // buttons/search (pozicioniranje radi ArrangeLayout)
            btnAddDestination.Text = "➕ Dodaj";
            btnAddDestination.Size = new Size(100, 35);
            btnAddDestination.FlatStyle = FlatStyle.Flat;
            btnAddDestination.Click += btnAddDestination_Click;

            btnEditDestination.Text = "✏️ Izmeni";
            btnEditDestination.Size = new Size(100, 35);
            btnEditDestination.FlatStyle = FlatStyle.Flat;
            btnEditDestination.Click += btnEditDestination_Click;

            btnDeleteDestination.Text = "🗑️ Obriši";
            btnDeleteDestination.Size = new Size(100, 35);
            btnDeleteDestination.FlatStyle = FlatStyle.Flat;
            btnDeleteDestination.Click += btnDeleteDestination_Click;

            labelSearch.Text = "🔍 Pretraga:";
            labelSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelSearch.ForeColor = Color.FromArgb(52, 73, 94);
            labelSearch.AutoSize = true;

            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // grid
            dataGridViewDestinations.AllowUserToAddRows = false;
            dataGridViewDestinations.AllowUserToDeleteRows = false;
            dataGridViewDestinations.ReadOnly = true;
            dataGridViewDestinations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDestinations.MultiSelect = false;
            dataGridViewDestinations.BackgroundColor = Color.WhiteSmoke;
            dataGridViewDestinations.BorderStyle = BorderStyle.None;
            dataGridViewDestinations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // status
            statusStrip.Items.Add(statusLabel);
            statusLabel.Text = "Spremno";

            // form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(dataGridViewDestinations);
            Controls.Add(btnAddDestination);
            Controls.Add(btnEditDestination);
            Controls.Add(btnDeleteDestination);
            Controls.Add(labelSearch);
            Controls.Add(txtSearch);
            Controls.Add(panelHeader);
            Controls.Add(statusStrip);
            Text = "Pregled destinacija";

            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(dataGridViewDestinations)).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
