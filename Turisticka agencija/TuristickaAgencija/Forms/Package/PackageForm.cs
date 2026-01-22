using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.Patterns.Facade;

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
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje paketima";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            LoadPackages();
            UpdateUndoRedoButtons();
        }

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
                    var cmd = new AddPackageFacadeCommand(_facade, addForm.Package);
                    var ok = await _commandManager.ExecuteCommandAsync(cmd);
                    if (ok) LoadPackages();
                    UpdateUndoRedoButtons();
                }
            }
        }

        private async void btnEditPackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is Package selected)
            {
                var before = ClonePackage(selected);

                using (var editForm = new AddPackageForm(_facade, selected))
                {
                    if (editForm.ShowDialog() == DialogResult.OK && editForm.Package != null)
                    {
                        var cmd = new UpdatePackageFacadeCommand(_facade, before, editForm.Package);
                        var ok = await _commandManager.ExecuteCommandAsync(cmd);
                        if (ok) LoadPackages();
                        UpdateUndoRedoButtons();
                    }
                }
            }
        }

        private async void btnDeletePackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is Package selected)
            {
                var cmd = new RemovePackageFacadeCommand(_facade, selected);
                var ok = await _commandManager.ExecuteCommandAsync(cmd);
                if (ok)
                {
                    _packages.Remove(selected);
                    RefreshPackageList();
                }
                UpdateUndoRedoButtons();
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
        private async void chkPopularDestinations_CheckedChanged(object sender, EventArgs e) => await ApplyFilters();

        private async Task ApplyFilters()
        {
            try
            {
                var filtered = _packages.AsEnumerable();

                if (cmbPackageType.SelectedItem != null &&
                    cmbPackageType.SelectedItem.ToString() != "Svi tipovi")
                {
                    var selectedType = cmbPackageType.SelectedItem!.ToString()!;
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

                if (chkPopularDestinations.Checked)
                {
                    try
                    {
                        var allDestinations = await _facade.GetAllDestinationsAsync();
                        var popular = allDestinations.Where(d => d.Popularna).Select(d => d.Naziv)
                                                     .ToHashSet(StringComparer.OrdinalIgnoreCase);

                        filtered = popular.Any()
                            ? filtered.Where(p => popular.Contains(p.Destinacija))
                            : Enumerable.Empty<Package>();
                    }
                    catch
                    {
                    }
                }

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
                    parts.Add($"tip: {cmbPackageType.SelectedItem}");
                if (chkPopularDestinations.Checked)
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
            Console.WriteLine($"PackageForm: {message}");
        }

        private void btnViewDestinations_Click(object sender, EventArgs e)
        {
            try
            {
                using var destinationsForm = new DestinationsViewForm(_facade);
                TuristickaAgencija.Patterns.Decorator.ThemeManager.Instance.ApplyCurrentTheme(destinationsForm);
                destinationsForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri prikazivanju destinacija: {ex.Message}\n\nDetalji: {ex.StackTrace}",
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
