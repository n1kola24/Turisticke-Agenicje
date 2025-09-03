using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za upravljanje paketima
    /// </summary>
    public partial class PackageForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly PackageRepository _packageRepository;
        private List<Package> _packages;

        public PackageForm()
        {
            InitializeComponent();
            _notificationService = NotificationService.Instance;
            _notificationService.Attach(this);
            _packages = new List<Package>();
            
            // Initialize database connection and repository
            var config = ConfigurationManager.Instance;
            var dbConnection = DatabaseConnectionFactory.CreateConnection(config.ConnectionString);
            _packageRepository = new PackageRepository(dbConnection);
            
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
                // Load packages from database
                var packages = await _packageRepository.GetAllAsync();
                _packages = packages.ToList();

                RefreshPackageList();
                
                UpdateStatusMessage($"Učitano je {_packages.Count} paketa iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju paketa iz baze: {ex.Message}", 
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Fallback - prikaži praznu listu
                _packages = new List<Package>();
                RefreshPackageList();
            }
        }

        private void RefreshPackageList()
        {
            dataGridViewPackages.DataSource = null;
            dataGridViewPackages.DataSource = _packages;
            
            // Configure columns
            if (dataGridViewPackages.Columns.Count > 0)
            {
                dataGridViewPackages.Columns["Id"].HeaderText = "ID";
                dataGridViewPackages.Columns["Naziv"].HeaderText = "Naziv";
                dataGridViewPackages.Columns["VrstaPaketa"].HeaderText = "Tip";
                dataGridViewPackages.Columns["Destinacija"].HeaderText = "Destinacija";
                dataGridViewPackages.Columns["Cena"].HeaderText = "Cena (RSD)";
                dataGridViewPackages.Columns["BrojDana"].HeaderText = "Dani";
                dataGridViewPackages.Columns["TipPrevoza"].HeaderText = "Prevoz";
                
                // Format cena column
                if (dataGridViewPackages.Columns["Cena"] is DataGridViewColumn cenaColumn)
                {
                    cenaColumn.DefaultCellStyle.Format = "N2";
                }
                
                // Hide complex columns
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
                using (var addForm = new AddPackageForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var newPackage = addForm.Package;
                        if (newPackage != null)
                        {
                            // Save to database
                            var savedPackage = await _packageRepository.AddAsync(newPackage);
                            _packages.Add(savedPackage);
                            RefreshPackageList();
                            
                            _notificationService.SendNotification(
                                NotificationType.PackageAdded, 
                                $"Novi paket {savedPackage.Naziv} je dodat u bazu.",
                                savedPackage);
                                
                            UpdateStatusMessage($"Paket {savedPackage.Naziv} je uspešno dodat.");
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
                    using (var editForm = new AddPackageForm(selectedPackage))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // Update in database
                            await _packageRepository.UpdateAsync(selectedPackage);
                            
                            // Refresh local list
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
                        // Soft delete from database
                        var success = await _packageRepository.DeleteAsync(selectedPackage.Id);
                        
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

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshPackageList();
            }
            else
            {
                try
                {
                    // Koristi database search ako je search text dovoljno dugačak
                    if (searchText.Length >= 2)
                    {
                        var searchResults = await _packageRepository.SearchAsync(searchText);
                        dataGridViewPackages.DataSource = searchResults.ToList();
                        UpdateStatusMessage($"Pronađeno {searchResults.Count()} paketa za pretragu '{searchText}'.");
                    }
                    else
                    {
                        // Za kratke search termine koristi lokalnu pretragu
                        var filteredPackages = _packages.Where(p =>
                            p.Naziv.ToLower().Contains(searchText.ToLower()) ||
                            p.Destinacija.ToLower().Contains(searchText.ToLower()) ||
                            p.VrstaPaketa.ToLower().Contains(searchText.ToLower())
                        ).ToList();

                        dataGridViewPackages.DataSource = filteredPackages;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during search: {ex.Message}");
                    // Fallback na lokalnu pretragu
                    RefreshPackageList();
                }
            }
        }

        private async void cmbPackageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPackageType.SelectedItem != null)
            {
                var selectedType = cmbPackageType.SelectedItem.ToString();
                
                if (selectedType == "Svi tipovi")
                {
                    RefreshPackageList();
                }
                else
                {
                    try
                    {
                        var filteredPackages = await _packageRepository.GetByTypeAsync(selectedType);
                        dataGridViewPackages.DataSource = filteredPackages.ToList();
                        UpdateStatusMessage($"Prikazano {filteredPackages.Count()} paketa tipa '{selectedType}'.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error filtering by type: {ex.Message}");
                        RefreshPackageList();
                    }
                }
            }
        }

        public void Update(Notification notification)
        {
            // Handle notifications from Observer pattern
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Notification>(Update), notification);
                return;
            }

            // Process notifications related to packages
            switch (notification.Type)
            {
                case NotificationType.PackageAdded:
                case NotificationType.PackageUpdated:
                case NotificationType.PackageDeleted:
                    // Refresh if needed
                    break;
            }
        }

        private void UpdateStatusMessage(string message)
        {
            // Pošalji poruku kroz notification sistem
            Console.WriteLine($"PackageForm: {message}");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
