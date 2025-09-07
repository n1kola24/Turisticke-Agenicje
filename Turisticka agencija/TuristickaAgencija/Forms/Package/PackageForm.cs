using System.Linq;
using System.Threading.Tasks;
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
                    cenaColumn.DefaultCellStyle.Format = "N2";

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

        private async void btnAddPackage_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddPackageForm(_facade))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // AddPackageForm je već snimio kroz _facade
                        LoadPackages();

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
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju paketa: {ex.Message}",
                                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditPackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is Package selectedPackage)
            {
                try
                {
                    using (var editForm = new AddPackageForm(_facade, selectedPackage))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // Edit forma je već pozvala Update preko _facade
                            LoadPackages();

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
            else
            {
                MessageBox.Show("Molimo vas da odaberete paket za izmenu.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDeletePackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is Package selectedPackage)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete paket {selectedPackage.Naziv}?\n\nPaket će biti deaktiviran, ne obrisan potpuno.",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var success = await _facade.DeletePackageAsync(selectedPackage.Id);

                        if (success)
                        {
                            _packages.Remove(selectedPackage);
                            RefreshPackageList();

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
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete paket za brisanje.",
                                "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e) => await ApplyFilters();
        private async void cmbPackageType_SelectedIndexChanged(object sender, EventArgs e) => await ApplyFilters();
        private async void chkPopularDestinations_CheckedChanged(object sender, EventArgs e) => await ApplyFilters();

        private async Task ApplyFilters()
        {
            try
            {
                var filtered = _packages.AsEnumerable();

                // Filter po tipu paketa
                if (cmbPackageType.SelectedItem != null &&
                    cmbPackageType.SelectedItem.ToString() != "Svi tipovi")
                {
                    var selectedType = cmbPackageType.SelectedItem!.ToString()!;
                    try
                    {
                        // Pokušaj iz baze (preko facade), pa preseci sa lokalnim setom
                        var typeFiltered = await _facade.GetPackagesByTypeAsync(selectedType);
                        var ids = typeFiltered.Select(p => p.Id).ToHashSet();
                        filtered = filtered.Where(p => ids.Contains(p.Id));
                    }
                    catch
                    {
                        // Fallback: lokalna filtracija
                        filtered = filtered.Where(p =>
                            string.Equals(p.VrstaPaketa, selectedType, StringComparison.OrdinalIgnoreCase));
                    }
                }

                // Filter po popularnim destinacijama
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
                        // Ako propadne, ne primenjuj ovaj filter
                    }
                }

                // Filter po pretrazi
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
                    // Po potrebi: LoadPackages();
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
                // Primeni trenutnu temu na novu formu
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
