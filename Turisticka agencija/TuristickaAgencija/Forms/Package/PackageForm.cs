using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;           // NotificationService, INotificationObserver
using TuristickaAgencija.Patterns.Facade;    // ITravelAgencyFacade

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje paketima (preko ITravelAgencyFacade za CRUD sa baze)
    /// Napomena: AddPackageForm je “stari” (bez facade u konstruktoru), pa se
    /// upis/izmena rade ovde kroz _facade nakon OK iz dialoga.
    /// </summary>
    public partial class PackageForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly ITravelAgencyFacade _facade;

        private List<Package> _packages = new();
        private List<Destination> _allDestinations = new();

        public PackageForm(ITravelAgencyFacade facade)
        {
            InitializeComponent();

            _facade = facade ?? throw new ArgumentNullException(nameof(facade));

            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);

            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = "Upravljanje paketima";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterParent;

            _ = LoadPackagesAsync();
        }

        private async Task LoadPackagesAsync()
        {
            try
            {
                var packsTask = Task.Run(() => (_facade.GetAllPackages() ?? Enumerable.Empty<Package>()).ToList());
                var destsTask = Task.Run(() => (_facade.GetAllDestinations() ?? Enumerable.Empty<Destination>()).ToList());

                await Task.WhenAll(packsTask, destsTask);

                _packages = packsTask.Result;
                _allDestinations = destsTask.Result;

                RefreshPackageList();
                UpdateStatusMessage($"Učitano je {_packages.Count} paketa iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju paketa: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _packages = new List<Package>();
                _allDestinations = new List<Destination>();
                RefreshPackageList();
            }
        }

        private void RefreshPackageList()
        {
            dataGridViewPackages.DataSource = null;
            dataGridViewPackages.DataSource = _packages;

            if (dataGridViewPackages.Columns.Count > 0)
            {
                SetHeader(nameof(Package.Id), "ID", 60);
                SetHeader(nameof(Package.Naziv), "Naziv", 180);
                SetHeader(nameof(Package.VrstaPaketa), "Tip", 110);
                SetHeader(nameof(Package.Destinacija), "Destinacija", 150);
                SetHeader(nameof(Package.Cena), "Cena (RSD)", 110, "N2");
                SetHeader(nameof(Package.BrojDana), "Dani", 70);
                SetHeader(nameof(Package.TipPrevoza), "Prevoz", 110);

                HideIfExists("Rezervacije");
                HideIfExists("DatumKreiranja");
                HideIfExists("Aktivan");
                HideIfExists("Opis");
            }

            void SetHeader(string name, string header, int width, string? format = null)
            {
                if (dataGridViewPackages.Columns[name] is DataGridViewColumn col)
                {
                    col.HeaderText = header;
                    col.Width = width;
                    if (!string.IsNullOrEmpty(format))
                        col.DefaultCellStyle.Format = format;
                }
            }

            void HideIfExists(string name)
            {
                if (dataGridViewPackages.Columns[name] != null)
                    dataGridViewPackages.Columns[name].Visible = false;
            }
        }

        private async void btnAddPackage_Click(object sender, EventArgs e)
        {
            try
            {
                // AddPackageForm (bez facade u konstruktoru)
                using (var addForm = new AddPackageForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK && addForm.Package != null)
                    {
                        // Persist kroz facade (ovde, nakon OK)
                        await Task.Run(() => _facade.AddPackage(addForm.Package));

                        await ReloadFromDbAsync();

                        _notificationService.SendNotification(
                            NotificationType.PackageAdded,
                            $"Novi paket {addForm.Package.Naziv} je dodat u bazu.",
                            addForm.Package);

                        UpdateStatusMessage($"Paket {addForm.Package.Naziv} je uspešno dodat.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju paketa: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditPackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is not Package selected)
            {
                MessageBox.Show("Molimo vas da odaberete paket za izmenu.",
                    "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Prosledi postojeći paket u formu (forma menja polja tek na Save)
                using (var editForm = new AddPackageForm(selected))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        // Persist kroz facade (ovde, nakon OK)
                        await Task.Run(() => _facade.UpdatePackage(selected));

                        await ReloadFromDbAsync();

                        _notificationService.SendNotification(
                            NotificationType.PackageUpdated,
                            $"Paket {selected.Naziv} je ažuriran u bazi.",
                            selected);

                        UpdateStatusMessage($"Paket {selected.Naziv} je uspešno ažuriran.");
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
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is not Package selected)
            {
                MessageBox.Show("Molimo vas da odaberete paket za brisanje.",
                    "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete paket {selected.Naziv}?\n\nPaket će biti deaktiviran, ne obrisan potpuno.",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                await Task.Run(() => _facade.DeletePackage(selected.Id));

                _packages.Remove(selected);
                RefreshPackageList();

                _notificationService.SendNotification(
                    NotificationType.PackageDeleted,
                    $"Paket {selected.Naziv} je deaktiviran.",
                    selected);

                UpdateStatusMessage($"Paket {selected.Naziv} je uspešno deaktiviran.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri deaktiviranju paketa: {ex.Message}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async void cmbPackageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async void chkPopularDestinations_CheckedChanged(object sender, EventArgs e)
        {
            await ApplyFiltersAsync();
        }

        private async Task ApplyFiltersAsync()
        {
            try
            {
                IEnumerable<Package> filtered = _packages;

                // Tip paketa
                var selTypeObj = cmbPackageType.SelectedItem;
                if (selTypeObj != null && !string.Equals(selTypeObj.ToString(), "Svi tipovi", StringComparison.OrdinalIgnoreCase))
                {
                    var selectedType = selTypeObj.ToString() ?? string.Empty;
                    filtered = filtered.Where(p => string.Equals(p.VrstaPaketa, selectedType, StringComparison.OrdinalIgnoreCase));
                }

                // Popularne destinacije
                if (chkPopularDestinations.Checked)
                {
                    if (_allDestinations.Count == 0)
                    {
                        _allDestinations = await Task.Run(() =>
                            (_facade.GetAllDestinations() ?? Enumerable.Empty<Destination>()).ToList());
                    }

                    var popularNames = _allDestinations
                        .Where(d => d.Popularna)
                        .Select(d => d.Naziv)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    filtered = filtered.Where(p => popularNames.Contains(p.Destinacija));
                }

                // Pretraga
                var term = (txtSearch.Text ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(term))
                {
                    if (term.Length >= 2)
                    {
                        var serverFilteredIds = await Task.Run(() =>
                            (_facade.GetAllPackages(term) ?? Enumerable.Empty<Package>())
                            .Select(x => x.Id)
                            .ToHashSet());

                        filtered = serverFilteredIds.Count > 0
                            ? filtered.Where(p => serverFilteredIds.Contains(p.Id))
                            : LocalFilter(filtered, term);
                    }
                    else
                    {
                        filtered = LocalFilter(filtered, term);
                    }
                }

                var resultList = filtered.ToList();
                dataGridViewPackages.DataSource = resultList;

                var parts = new List<string>();
                if (selTypeObj != null && !string.Equals(selTypeObj.ToString(), "Svi tipovi", StringComparison.OrdinalIgnoreCase))
                    parts.Add($"tip: {selTypeObj}");
                if (chkPopularDestinations.Checked)
                    parts.Add("popularne destinacije");
                if (!string.IsNullOrWhiteSpace(term))
                    parts.Add($"pretraga: '{term}'");

                UpdateStatusMessage(parts.Any()
                    ? $"Prikazano {resultList.Count} paketa ({string.Join(", ", parts)})"
                    : $"Prikazano {resultList.Count} paketa");

                static IEnumerable<Package> LocalFilter(IEnumerable<Package> seq, string t)
                {
                    return seq.Where(p =>
                        (p.Naziv ?? "").Contains(t, StringComparison.OrdinalIgnoreCase) ||
                        (p.Destinacija ?? "").Contains(t, StringComparison.OrdinalIgnoreCase) ||
                        (p.VrstaPaketa ?? "").Contains(t, StringComparison.OrdinalIgnoreCase));
                }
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
                    // po potrebi automatski refresh
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"PackageForm: {message}");
        }

        private async void btnViewDestinations_Click(object sender, EventArgs e)
        {
            try
            {
                // Pretpostavka: imaš verziju DestinationsViewForm koja prima facade
                using (var destinationsForm = new DestinationsViewForm(_facade))
                {
                    destinationsForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri prikazivanju destinacija: {ex.Message}\n\nDetalji: {ex.StackTrace}",
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ReloadFromDbAsync()
        {
            var fresh = await Task.Run(() => (_facade.GetAllPackages() ?? Enumerable.Empty<Package>()).ToList());
            _packages = fresh;
            RefreshPackageList();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
