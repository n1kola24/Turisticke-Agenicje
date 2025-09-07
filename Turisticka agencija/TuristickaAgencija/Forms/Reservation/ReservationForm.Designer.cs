using System.Drawing;
using System.Windows.Forms;

namespace TuristickaAgencija.Forms
{
    partial class ReservationForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblTitle;

        private Panel panelToolbar;
        private Button btnAddReservation;
        private Button btnEditReservation;
        private Button btnCancelReservation;
        private Button btnDeleteReservation;
        private Button btnUndo;
        private Button btnRedo;

        private Label labelSearch;
        private TextBox txtSearch;

        private Label labelStatus;
        private ComboBox cmbStatus;

        private Panel panelContent;
        private DataGridView dataGridViewReservations;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            panelHeader = new Panel();
            lblTitle = new Label();

            panelToolbar = new Panel();
            btnAddReservation = new Button();
            btnEditReservation = new Button();
            btnCancelReservation = new Button();
            btnDeleteReservation = new Button();
            btnUndo = new Button();
            btnRedo = new Button();
            labelSearch = new Label();
            txtSearch = new TextBox();
            labelStatus = new Label();
            cmbStatus = new ComboBox();

            panelContent = new Panel();
            dataGridViewReservations = new DataGridView();

            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();

            // ===== Header =====
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 60;
            panelHeader.BackColor = Color.FromArgb(45, 95, 150);
            panelHeader.Controls.Add(lblTitle);

            lblTitle.Text = "Upravljanje rezervacijama";
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 15);

            // ===== Toolbar =====
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Height = 60;
            panelToolbar.BackColor = Color.FromArgb(240, 248, 255);
            panelToolbar.Padding = new Padding(10);

            btnAddReservation.Text = "➕ Dodaj";
            btnAddReservation.Size = new Size(110, 35);
            btnAddReservation.Location = new Point(15, 12);
            btnAddReservation.Click += btnAddReservation_Click;

            btnEditReservation.Text = "✏️ Izmeni";
            btnEditReservation.Size = new Size(110, 35);
            btnEditReservation.Location = new Point(135, 12);
            btnEditReservation.Click += btnEditReservation_Click;

            btnCancelReservation.Text = "❌ Otkaži";
            btnCancelReservation.Size = new Size(110, 35);
            btnCancelReservation.Location = new Point(255, 12);
            btnCancelReservation.Click += btnCancelReservation_Click;

            btnDeleteReservation.Text = "🗑️ Obriši";
            btnDeleteReservation.Size = new Size(110, 35);
            btnDeleteReservation.Location = new Point(375, 12);
            btnDeleteReservation.Click += btnDeleteReservation_Click;

            btnUndo.Text = "↩️ Undo";
            btnUndo.Size = new Size(85, 35);
            btnUndo.Location = new Point(495, 12);
            btnUndo.Enabled = false;
            btnUndo.Click += btnUndo_Click;

            btnRedo.Text = "↪️ Redo";
            btnRedo.Size = new Size(85, 35);
            btnRedo.Location = new Point(585, 12);
            btnRedo.Enabled = false;
            btnRedo.Click += btnRedo_Click;

            // Desna strana: status + search
            labelStatus.Text = "📊 Status:";
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(700, 20);

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[]
            {
                "Svi statusi", "Aktivna", "Otkazana", "Završena", "Čeka_Potvrdu"
            });
            cmbStatus.Size = new Size(130, 25);
            cmbStatus.Location = new Point(760, 16);
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;

            labelSearch.Text = "🔍 Pretraga:";
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(905, 20);

            txtSearch.Size = new Size(200, 25);
            txtSearch.Location = new Point(970, 16);
            txtSearch.TextChanged += txtSearch_TextChanged;

            panelToolbar.Controls.Add(btnAddReservation);
            panelToolbar.Controls.Add(btnEditReservation);
            panelToolbar.Controls.Add(btnCancelReservation);
            panelToolbar.Controls.Add(btnDeleteReservation);
            panelToolbar.Controls.Add(btnUndo);
            panelToolbar.Controls.Add(btnRedo);
            panelToolbar.Controls.Add(labelStatus);
            panelToolbar.Controls.Add(cmbStatus);
            panelToolbar.Controls.Add(labelSearch);
            panelToolbar.Controls.Add(txtSearch);

            // ===== Content (grid) =====
            panelContent.Dock = DockStyle.Fill;
            panelContent.Controls.Add(dataGridViewReservations);

            dataGridViewReservations.Dock = DockStyle.Fill;
            dataGridViewReservations.AllowUserToAddRows = false;
            dataGridViewReservations.AllowUserToDeleteRows = false;
            dataGridViewReservations.ReadOnly = true;
            dataGridViewReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReservations.MultiSelect = false;
            dataGridViewReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReservations.BackgroundColor = Color.WhiteSmoke;
            dataGridViewReservations.BorderStyle = BorderStyle.None;

            // ===== Status strip =====
            statusStrip.Items.Add(statusLabel);
            statusLabel.Text = "Spremno";

            // ===== Form =====
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(panelContent);
            Controls.Add(panelToolbar);
            Controls.Add(panelHeader);
            Controls.Add(statusStrip);
            Name = "ReservationForm";
            Text = "Upravljanje rezervacijama";
            StartPosition = FormStartPosition.CenterParent;
        }
    }
}
