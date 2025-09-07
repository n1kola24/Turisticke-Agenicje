using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;
using TuristickaAgencija.Patterns.Decorator; // ThemeManager
using TuristickaAgencija.UI;                   // ImiTheme helpers

namespace TuristickaAgencija.Forms
{
    /// Form za upravljanje paketima (radi preko ITravelAgencyFacade)
    public partial class PackageForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;
        private List<Package> _packages;
        // CHANGED: use ICommand-based manager
        private readonly ClientCommandManager _commandManager = new ClientCommandManager();

        public PackageForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);

            _packages = new List<Package>();

            InitializeForm();

            // Tema + raspored + grid izgled (ista logika kao u ClientForm)
            ApplyTheme();
            ArrangeLayout();
            StyleGrid();
            StyleTabs();

            this.Resize += (_, __) => ArrangeLayout();

            // Prepusti vašem ThemeManager-u dark/light prebacivanje
            try { ThemeManager.Instance.ApplyCurrentTheme(this); } catch { /* no-op */ }

            LoadPackages();
            UpdateUndoRedoButtons();
        }

        private void InitializeForm()
        {
            Text = "Upravljanje paketima";
            Size = new Size(1100, 710);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(12);

            // početne vrednosti filtera
            if (cmbPackageType.Items.Count > 0) cmbPackageType.SelectedIndex = 0;
        }

        private void ApplyTheme()
        {
            ImiTheme.Apply(this);

            // Header traka
            panelHeader.BackColor = ImiTheme.Primary;
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = ImiTheme.GetBaseFont(16f, FontStyle.Bold);

            // Gornji “toolbar”
            filterBar.BackColor = ImiTheme.SurfaceAlt;

            // Dugmad
            ImiTheme.StylePrimary(btnAddPackage);
            ImiTheme.StyleAccent(btnEditPackage);
            ImiTheme.StyleSecondary(btnDeletePackage);
            ImiTheme.StyleSecondary(btnViewDestinations);

            // Labelice
            ImiTheme.Highlight(lblPopular);
            ImiTheme.Highlight(lblType);
            ImiTheme.Highlight(lblSearch);

            // Tekstbox + combobox (da ne ostanu sivi/beli u dark)
            ImiTheme.Input(txtSearch);
            ImiTheme.Input(cmbPackageType);

            // Status bar
            statusStrip.BackColor = ImiTheme.Primary;
            statusStrip.ForeColor = Color.White;
            statusLabel.ForeColor = Color.White;

            // TabControl – boje (crta se owner-draw u StyleTabs)
            tabControl.Font = ImiTheme.GetBaseFont(10f, FontStyle.Bold);
            tabTable.BackColor = ImiTheme.Surface;
            tabCards.BackColor = ImiTheme.Surface;
            flowLayoutPackages.BackColor = ImiTheme.Surface;
        }

        private void ArrangeLayout()
        {
            // header je Dock=Top
            // filterBar je Dock=Top
            var pad = 12;
            var y = 12;

            // LEVI blok dugmadi
            var x = 12;
            var h = 35;
            btnAddPackage.SetBounds(x, y, 120, h);
            btnEditPackage.SetBounds(btnAddPackage.Right + 10, y, 120, h);
            btnDeletePackage.SetBounds(btnEditPackage.Right + 10, y, 120, h);
            btnViewDestinations.SetBounds(btnDeletePackage.Right + 10, y, 120, h);

            // “Popularne destinacije” (checkbox bez teksta + label desno)
            cbPopularDestinations.Size = new Size(18, 18);
            cbPopularDestinations.Left = btnViewDestinations.Right + 20;
            // vertikalno centriranje u odnosu na dugmad
            cbPopularDestinations.Top = y + (h - cbPopularDestinations.Height) / 2 + 1;
            lblPopular.Left = cbPopularDestinations.Right + 6;
            lblPopular.Top = y + (h - lblPopular.PreferredHeight) / 2 + 1;

            // Tip paketa
            lblType.Left = lblPopular.Right + 20;
            lblType.Top = y + (h - lblType.PreferredHeight) / 2 + 1;

            cmbPackageType.Width = 140;
            cmbPackageType.Left = lblType.Right + 8;
            cmbPackageType.Top = y + (h - cmbPackageType.Height) / 2 + 1;

            // Pretraga (desno)
            txtSearch.Width = Math.Max(220, ClientSize.Width / 5);
            txtSearch.Left = filterBar.ClientSize.Width - pad - txtSearch.Width;
            txtSearch.Top = y + (h - txtSearch.Height) / 2 + 1;

            lblSearch.Left = txtSearch.Left - 8 - lblSearch.PreferredWidth;
            lblSearch.Top = y + (h - lblSearch.PreferredHeight) / 2 + 1;

            // osveži pri promeni veličine
            filterBar.Resize += (_, __) => ArrangeLayout();
        }

        private void StyleGrid()
        {
            var isDark = ImiTheme.IsDark;
            var headerBack = isDark ? ColorTranslator.FromHtml("#3C4A5C") : ColorTranslator.FromHtml("#E7EEF8");
            var headerFore = Color.White;

            dataGridViewPackages.EnableHeadersVisualStyles = false;
            dataGridViewPackages.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dataGridViewPackages.ColumnHeadersDefaultCellStyle.ForeColor = headerFore;
            dataGridViewPackages.ColumnHeadersDefaultCellStyle.Font = ImiTheme.GetBaseFont(10.5f, FontStyle.Bold);

            dataGridViewPackages.DefaultCellStyle.Font = ImiTheme.GetBaseFont(10f);
            dataGridViewPackages.DefaultCellStyle.ForeColor = ImiTheme.Text;
            dataGridViewPackages.DefaultCellStyle.BackColor = ImiTheme.Surface;
            dataGridViewPackages.DefaultCellStyle.SelectionBackColor = isDark
                ? ColorTranslator.FromHtml("#4C6A8A")
                : ColorTranslator.FromHtml("#CBD7EA");
            dataGridViewPackages.DefaultCellStyle.SelectionForeColor = ImiTheme.Text;

            dataGridViewPackages.BackgroundColor = ImiTheme.Surface;
            dataGridViewPackages.BorderStyle = BorderStyle.None;
            dataGridViewPackages.GridColor = isDark ? ColorTranslator.FromHtml("#44505E") : Color.Gainsboro;
            dataGridViewPackages.RowHeadersVisible = false;
            dataGridViewPackages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPackages.AlternatingRowsDefaultCellStyle.BackColor = isDark
                ? ColorTranslator.FromHtml("#2F3944")
                : ColorTranslator.FromHtml("#F6F8FC");
        }

        private void StyleTabs()
        {
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.ItemSize = new Size(120, 30);

            tabControl.DrawItem -= TabControl_DrawItem;
            tabControl.DrawItem += TabControl_DrawItem;
        }

        private void TabControl_DrawItem(object? sender, DrawItemEventArgs e)
        {
            var isDark = ImiTheme.IsDark;
            var g = e.Graphics;
            var page = tabControl.TabPages[e.Index];

            var back = isDark ? ColorTranslator.FromHtml("#2C3440") : Color.White;
            var fore = isDark ? Color.White : Color.Black;

            using var b = new SolidBrush(back);
            g.FillRectangle(b, e.Bounds);

            TextRenderer.DrawText(
                g,
                page.Text,
                ImiTheme.GetBaseFont(10f, FontStyle.Bold),
                e.Bounds,
                fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );

            // border
            using var p = new Pen(isDark ? ColorTranslator.FromHtml("#3E4A58") : Color.Gainsboro);
            g.DrawRectangle(p, e.Bounds.X, e.Bounds.Y, e.Bounds.Width - 1, e.Bounds.Height - 1);
        }

        // --------------------------
        //    Data loading / actions
        // --------------------------
        private async void LoadPackages()
        {
            try
            {
                var packages = await _facade.GetAllPackagesAsync();
                _packages = packages.ToList();
                RefreshPackageList();
                UpdateStatusMessage($"Učitano je {_packages.Count} paketa iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju paketa iz baze: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _packages = new List<Package>();
                RefreshPackageList();
            }
        }

        private void RefreshPackageList()
        {
            dataGridViewPackages.DataSource = null;
            dataGridViewPackages.DataSource = _packages;

            if (dataGridViewPackages.Columns.Count > 0)
            {
                dataGridViewPackages.Columns["Id"].HeaderText = "ID";
                dataGridViewPackages.Columns["Naziv"].HeaderText = "Naziv";
                dataGridViewPackages.Columns["VrstaPaketa"].HeaderText = "Tip";
                dataGridViewPackages.Columns["Destinacija"].HeaderText = "Destinacija";
                dataGridViewPackages.Columns["Cena"].HeaderText = "Cena (RSD)";
                dataGridViewPackages.Columns["BrojDana"].HeaderText = "Dani";
                dataGridViewPackages.Columns["TipPrevoza"].HeaderText = "Prevoz";

                if (dataGridViewPackages.Columns["Cena"] is DataGridViewColumn cenaColumn)
                {
                    cenaColumn.DefaultCellStyle.Format = "N2";
                }

                if (dataGridViewPackages.Columns["Rezervacije"] != null)
                    dataGridViewPackages.Columns["Rezervacije"].Visible = false;
                if (dataGridViewPackages.Columns["DatumKreiranja"] != null)
                    dataGridViewPackages.Columns["DatumKreiranja"].Visible = false;
                if (dataGridViewPackages.Columns["Aktivan"] != null)
                    dataGridViewPackages.Columns["Aktivan"].Visible = false;
                if (dataGridViewPackages.Columns["Opis"] != null)
                    dataGridViewPackages.Columns["Opis"].Visible = false;
            }
        }

        private void UpdateUndoRedoButtons()
        {
            if (btnUndo != null && btnRedo != null)
            {
                btnUndo.Enabled = _commandManager.CanUndo;
                btnRedo.Enabled = _commandManager.CanRedo;

                btnUndo.Text = _commandManager.CanUndo ? $"↩️ Undo ({_commandManager.ExecutedCommandsCount})" : "↩️ Undo";
                btnRedo.Text = _commandManager.CanRedo ? $"↪️ Redo ({_commandManager.UndoneCommandsCount})" : "↪️ Redo";
            }
        }

        private async void btnUndo_Click(object sender, EventArgs e)
        {
            var ok = await _commandManager.UndoAsync();
            if (ok) LoadPackages();
            UpdateUndoRedoButtons();
        }

        private async void btnRedo_Click(object sender, EventArgs e)
        {
            var ok = await _commandManager.RedoAsync();
            if (ok) LoadPackages();
            UpdateUndoRedoButtons();
        }

        private async void btnAddPackage_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddPackageForm(_facade))
            {
                if (addForm.ShowDialog() == DialogResult.OK && addForm.Package != null)
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var cmd = new AddPackageFacadeCommand(_facade, addForm.Package);
                        var ok = await _commandManager.ExecuteCommandAsync(cmd);
                        if (ok) LoadPackages();
                        UpdateUndoRedoButtons();

                        var saved = addForm.Package;
                        if (saved != null)
                        {
                            _notificationService.SendNotification(
                                NotificationType.PackageAdded,
                                $"Novi paket {saved.Naziv} je dodat u bazu.",
                                saved);
                            UpdateStatusMessage($"Paket {saved.Naziv} je uspešno dodat.");
                        }
                    }
                }
            }
        }

        private async void btnEditPackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is not Package selectedPackage)
            {
                MessageBox.Show("Molimo vas da odaberete paket za izmenu.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var before = ClonePackage(selectedPackage);

            try
            {
                using (var editForm = new AddPackageForm(_facade, selectedPackage))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var cmd = new UpdatePackageFacadeCommand(_facade, before, editForm.Package);
                        var ok = await _commandManager.ExecuteCommandAsync(cmd);
                        if (ok) LoadPackages();
                        UpdateUndoRedoButtons();

                        _notificationService.SendNotification(
                            NotificationType.PackageUpdated,
                            $"Paket {selectedPackage.Naziv} je ažuriran u bazi.",
                            selectedPackage);

                        UpdateStatusMessage($"Paket {selectedPackage.Naziv} je uspešno ažuriran.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri ažuriranju paketa: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeletePackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is not Package selectedPackage)
            {
                MessageBox.Show("Molimo vas da odaberete paket za brisanje.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da deaktivirate paket {selectedPackage.Naziv}?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                var success = await _facade.DeletePackageAsync(selectedPackage.Id);

                if (success)
                {
                    var cmd = new RemovePackageFacadeCommand(_facade, selectedPackage);
                    var ok = await _commandManager.ExecuteCommandAsync(cmd);
                    if (ok)
                    {
                        _packages.Remove(selectedPackage);
                        RefreshPackageList();
                    }
                    UpdateUndoRedoButtons();

                    _notificationService.SendNotification(
                        NotificationType.PackageDeleted,
                        $"Paket {selectedPackage.Naziv} je deaktiviran.",
                        selectedPackage);
                    UpdateStatusMessage($"Paket {selectedPackage.Naziv} je uspešno deaktiviran.");
                }
                else
                {
                    MessageBox.Show("Paket nije mogao biti deaktiviran.",
                                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri deaktiviranju paketa: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Package ClonePackage(Package source)
        {
            // Create a new instance of the concrete runtime type and copy common properties
            var instance = (Package)Activator.CreateInstance(source.GetType())!;
            instance.Id = source.Id;
            instance.Naziv = source.Naziv;
            instance.Cena = source.Cena;
            instance.VrstaPaketa = source.VrstaPaketa;
            instance.Opis = source.Opis;
            instance.Destinacija = source.Destinacija;
            instance.TipPrevoza = source.TipPrevoza;
            instance.BrojDana = source.BrojDana;
            instance.DatumKreiranja = source.DatumKreiranja;
            instance.Aktivan = source.Aktivan;
            return instance;
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) => await ApplyFilters();
        private async void cmbPackageType_SelectedIndexChanged(object sender, EventArgs e) => await ApplyFilters();
        private async void cbPopularDestinations_CheckedChanged(object sender, EventArgs e) => await ApplyFilters();

        private async Task ApplyFilters()
        {
            try
            {
                var filtered = _packages.AsEnumerable();

                // Tip paketa
                if (cmbPackageType.SelectedItem != null &&
                    cmbPackageType.SelectedItem.ToString() != "Svi tipovi")
                {
                    var selectedTypeWithEmoji = cmbPackageType.SelectedItem!.ToString()!;
                    // Ukloni emoji i uzmi samo naziv tipa (npr. "🏖️ More" -> "More")
                    var selectedType = selectedTypeWithEmoji.Contains(" ") 
                        ? selectedTypeWithEmoji.Substring(selectedTypeWithEmoji.IndexOf(" ") + 1).Trim()
                        : selectedTypeWithEmoji;
                    
                    try
                    {
                        var typeFiltered = await _facade.GetPackagesByTypeAsync(selectedType);
                        var ids = typeFiltered.Select(p => p.Id).ToHashSet();
                        filtered = filtered.Where(p => ids.Contains(p.Id));
                    }
                    catch
                    {
                        filtered = filtered.Where(p =>
                            string.Equals(p.VrstaPaketa, selectedType, StringComparison.OrdinalIgnoreCase));
                    }
                }

                // Popularne destinacije
                if (cbPopularDestinations.Checked)
                {
                    try
                    {
                        var allDestinations = await _facade.GetAllDestinationsAsync();
                        var popular = allDestinations.Where(d => d.Popularna)
                                                    .Select(d => d.Naziv)
                                                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                        filtered = popular.Any()
                            ? filtered.Where(p => popular.Contains(p.Destinacija))
                            : Enumerable.Empty<Package>();
                    }
                    catch
                    {
                        // Ako ne možemo da učitamo destinacije, ignoriši filter
                        Console.WriteLine("Greška pri učitavanju destinacija za popularne destinacije filter");
                    }
                }

                // Pretraga
                var searchText = txtSearch.Text.Trim();
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    if (searchText.Length >= 2)
                    {
                        try
                        {
                            var searchResults = await _facade.SearchPackagesAsync(searchText);
                            var ids = searchResults.Select(sr => sr.Id).ToHashSet();
                            filtered = filtered.Where(p => ids.Contains(p.Id));
                        }
                        catch
                        {
                            filtered = filtered.Where(p =>
                                (p.Naziv ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                                (p.Destinacija ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                                (p.VrstaPaketa ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase));
                        }
                    }
                    else
                    {
                        filtered = filtered.Where(p =>
                            (p.Naziv ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                            (p.Destinacija ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                            (p.VrstaPaketa ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase));
                    }
                }

                var resultList = filtered.ToList();
                dataGridViewPackages.DataSource = resultList;

                var parts = new List<string>();
                if (cmbPackageType.SelectedItem != null && cmbPackageType.SelectedItem.ToString() != "Svi tipovi")
                {
                    var selectedTypeWithEmoji = cmbPackageType.SelectedItem.ToString()!;
                    var selectedType = selectedTypeWithEmoji.Contains(" ") 
                        ? selectedTypeWithEmoji.Substring(selectedTypeWithEmoji.IndexOf(" ") + 1).Trim()
                        : selectedTypeWithEmoji;
                    parts.Add($"tip: {selectedType}");
                }
                if (cbPopularDestinations.Checked)
                    parts.Add("popularne destinacije");
                if (!string.IsNullOrWhiteSpace(searchText))
                    parts.Add($"pretraga: '{searchText}'");

                UpdateStatusMessage(parts.Any()
                    ? $"Prikazano {resultList.Count} paketa ({string.Join(", ", parts)})"
                    : $"Prikazano {resultList.Count} paketa");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error applying filters: {ex.Message}");
                RefreshPackageList();
            }
        }

        public void Update(Notification notification)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Notification>(Update), notification);
                return;
            }

            switch (notification.Type)
            {
                case NotificationType.PackageAdded:
                case NotificationType.PackageUpdated:
                case NotificationType.PackageDeleted:
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            statusLabel.Text = message;
            Console.WriteLine($"PackageForm: {message}");
        }

        private void btnViewDestinations_Click(object sender, EventArgs e)
        {
            try
            {
                using var destinationsForm = new DestinationsViewForm(_facade);
                ThemeManager.Instance.ApplyCurrentTheme(destinationsForm);
                destinationsForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri prikazivanju destinacija: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
