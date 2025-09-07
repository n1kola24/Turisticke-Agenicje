using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.UI;
using TuristickaAgencija.Patterns.Decorator;

namespace TuristickaAgencija.Forms
{
    public partial class DestinationsViewForm : Form
    {
        private readonly ITravelAgencyFacade _facade;
        private System.Collections.Generic.List<Destination> _destinations = new();

        public DestinationsViewForm(ITravelAgencyFacade facade)
        {
            _facade = facade ?? throw new System.ArgumentNullException(nameof(facade));
            InitializeComponent();

            InitializeForm();
            ApplyTheme();
            ArrangeLayout();
            StyleGrid();

            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            this.Resize += (_, __) => ArrangeLayout();
        }

        protected override void OnShown(System.EventArgs e)
        {
            base.OnShown(e);
            LoadDestinations();
        }

        private void InitializeForm()
        {
            Text = "Pregled destinacija";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(12);
        }

        private void ApplyTheme()
        {
            ImiTheme.Apply(this);

            panelHeader.BackColor = ImiTheme.Primary;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            ImiTheme.StylePrimary(btnAddDestination);
            ImiTheme.StyleAccent(btnEditDestination);
            ImiTheme.StyleSecondary(btnDeleteDestination);

            ImiTheme.Highlight(labelSearch);
        }

        private void ArrangeLayout()
        {
            int mx = 16, gap = 12;
            int y = panelHeader.Bottom + gap;

            btnAddDestination.Location = new Point(mx, y);
            btnEditDestination.Location = new Point(btnAddDestination.Right + 8, y);
            btnDeleteDestination.Location = new Point(btnEditDestination.Right + 8, y);

            int right = 16;
            txtSearch.Width = System.Math.Max(220, ClientSize.Width / 4);
            txtSearch.Location = new Point(ClientSize.Width - right - txtSearch.Width, y + 4);
            labelSearch.Location = new Point(txtSearch.Left - labelSearch.PreferredWidth - 8, y + 8);

            y = btnAddDestination.Bottom + gap;
            dataGridViewDestinations.Location = new Point(mx, y);
            dataGridViewDestinations.Size = new Size(ClientSize.Width - mx - mx, ClientSize.Height - y - statusStrip.Height - 16);
            dataGridViewDestinations.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            statusStrip.Dock = DockStyle.Bottom;
        }

        private void StyleGrid()
        {
            var headerBack = ColorTranslator.FromHtml("#E7EEF8");
            var headerFore = ImiTheme.Text;

            dataGridViewDestinations.EnableHeadersVisualStyles = false;
            dataGridViewDestinations.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dataGridViewDestinations.ColumnHeadersDefaultCellStyle.ForeColor = headerFore;
            dataGridViewDestinations.ColumnHeadersDefaultCellStyle.Font = ImiTheme.GetBaseFont(10.5f, FontStyle.Bold);

            dataGridViewDestinations.DefaultCellStyle.Font = ImiTheme.GetBaseFont(10f);
            dataGridViewDestinations.DefaultCellStyle.ForeColor = ImiTheme.Text;
            dataGridViewDestinations.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#CBD7EA");
            dataGridViewDestinations.DefaultCellStyle.SelectionForeColor = ImiTheme.Text;

            dataGridViewDestinations.BackgroundColor = Color.WhiteSmoke;
            dataGridViewDestinations.BorderStyle = BorderStyle.None;
            dataGridViewDestinations.RowHeadersVisible = false;
            dataGridViewDestinations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDestinations.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F6F8FC");
        }

        private async void LoadDestinations()
        {
            try
            {
                var list = await _facade.GetAllDestinationsAsync();
                _destinations = list.ToList();
                RefreshDestinationList();
                statusLabel.Text = $"Učitano je {_destinations.Count} destinacija iz baze podataka.";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju destinacija: {ex.Message}", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _destinations = new();
                RefreshDestinationList();
            }
        }

        private void RefreshDestinationList()
        {
            dataGridViewDestinations.DataSource = null;
            dataGridViewDestinations.DataSource = _destinations;

            if (dataGridViewDestinations.Columns.Count > 0)
            {
                dataGridViewDestinations.Columns["Id"].HeaderText = "ID";
                dataGridViewDestinations.Columns["Naziv"].HeaderText = "Naziv";
                dataGridViewDestinations.Columns["Zemlja"].HeaderText = "Zemlja";
                dataGridViewDestinations.Columns["Region"].HeaderText = "Region";
                dataGridViewDestinations.Columns["Opis"].HeaderText = "Opis";
                dataGridViewDestinations.Columns["Popularna"].HeaderText = "Popularna";
            }
        }

        private void btnAddDestination_Click(object? sender, System.EventArgs e)
        {
            using var f = new AddDestinationForm(_facade);
            ThemeManager.Instance.ApplyCurrentTheme(f);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadDestinations();
                if (f.DestinationEntity != null)
                    statusLabel.Text = $"Destinacija {f.DestinationEntity.Naziv} je uspešno dodata.";
            }
        }

        private void btnEditDestination_Click(object? sender, System.EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is not Destination d)
            {
                MessageBox.Show("Izaberi destinaciju.", "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var copy = new Destination
            {
                Id = d.Id, Naziv = d.Naziv, Zemlja = d.Zemlja, Region = d.Region,
                Opis = d.Opis, Popularna = d.Popularna
            };

            using var f = new AddDestinationForm(_facade, copy);
            ThemeManager.Instance.ApplyCurrentTheme(f);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadDestinations();
                statusLabel.Text = $"Destinacija {copy.Naziv} je uspešno ažurirana.";
            }
        }

        private async void btnDeleteDestination_Click(object? sender, System.EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is not Destination d)
            {
                MessageBox.Show("Izaberi destinaciju.", "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Obrisati destinaciju {d.Naziv}?", "Potvrda",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var ok = await _facade.DeleteDestinationAsync(d.Id);
            if (ok)
            {
                _destinations.Remove(d);
                RefreshDestinationList();
                statusLabel.Text = $"Destinacija {d.Naziv} je obrisana.";
            }
            else
            {
                MessageBox.Show("Brisanje nije uspelo.", "Greška",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void txtSearch_TextChanged(object? sender, System.EventArgs e)
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                RefreshDestinationList();
                return;
            }

            try
            {
                if (q.Length >= 2)
                {
                    var res = await _facade.SearchDestinationsAsync(q);
                    dataGridViewDestinations.DataSource = res.ToList();
                    statusLabel.Text = $"Pronađeno {res.Count()} destinacija za '{q}'.";
                }
                else
                {
                    var filtered = _destinations.Where(x =>
                        (x.Naziv ?? "").Contains(q, System.StringComparison.OrdinalIgnoreCase) ||
                        (x.Zemlja ?? "").Contains(q, System.StringComparison.OrdinalIgnoreCase) ||
                        (x.Region ?? "").Contains(q, System.StringComparison.OrdinalIgnoreCase)).ToList();

                    dataGridViewDestinations.DataSource = filtered;
                }
            }
            catch
            {
                RefreshDestinationList();
            }
        }
    }
}
