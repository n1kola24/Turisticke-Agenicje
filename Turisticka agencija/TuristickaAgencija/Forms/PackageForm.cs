using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Patterns.Memento.PackageMemento;

namespace TuristickaAgencija.Forms
{
    public partial class PackageForm : Form, INotificationObserver<Notification>
    {
        private readonly NotificationService _notificationService;
        private readonly PackageRepository _packageRepository;
        private readonly PackageCommandManager _commandManager;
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
            _commandManager = new PackageCommandManager(); // Initialize the command manager

            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Upravljanje paketima";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterParent;

            UpdateUndoRedoButtons(); // Initialize button states
            LoadPackages();
        }

        private async void LoadPackages()
        {
            try
            {
                var packages = await _packageRepository.GetAllAsync();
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

        private async void btnAddPackage_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddPackageForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    var newPackage = addForm.Package;
                    if (newPackage != null)
                    {
                        try
                        {
                            var addCommand = new AddPackageCommand(_packageRepository, newPackage);
                            var success = await _commandManager.ExecuteCommandAsync(addCommand);

                            if (success)
                            {
                                _packages.Add(newPackage);
                                RefreshPackageList();
                                UpdateStatusMessage($"Paket {newPackage.Naziv} je uspešno dodat.");
                                UpdateUndoRedoButtons();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri dodavanju paketa: {ex.Message}",
                                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private async void btnEditPackage_Click(object sender, EventArgs e)
        {
            if (dataGridViewPackages.CurrentRow?.DataBoundItem is Package selectedPackage)
            {
                var originalPackage = new SeaPackageMemento(
                    id: selectedPackage.Id,
                    naziv: selectedPackage.Naziv,
                    cena: selectedPackage.Cena,
                    vrstaPaketa: selectedPackage.VrstaPaketa,
                    opis: selectedPackage.Opis,
                    destinacija: selectedPackage.Destinacija,
                    tipPrevoza: selectedPackage.TipPrevoza,
                    brojDana: selectedPackage.BrojDana,
                    datumKreiranja: selectedPackage.DatumKreiranja,
                    aktivan: selectedPackage.Aktivan,
                    vrstaSmestaja: "Hotel" // Example property for SeaPackageMemento
                ).GetState();

                using (var editForm = new AddPackageForm(selectedPackage))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        var updatedPackage = editForm.Package;
                        if (updatedPackage != null)
                        {
                            try
                            {
                                var editCommand = new UpdatePackageCommand(_packageRepository, originalPackage, updatedPackage);
                                var success = await _commandManager.ExecuteCommandAsync(editCommand);

                                if (success)
                                {
                                    LoadPackages();
                                    UpdateStatusMessage($"Paket {updatedPackage.Naziv} je uspešno ažuriran.");
                                    UpdateUndoRedoButtons();
                                }
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Greška pri ažuriranju paketa: {ex.Message}",
                                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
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
                    $"Da li ste sigurni da želite da obrišete paket {selectedPackage.Naziv}?",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var deleteCommand = new RemovePackageCommand(_packageRepository, selectedPackage);
                        var success = await _commandManager.ExecuteCommandAsync(deleteCommand);

                        if (success)
                        {
                            _packages.Remove(selectedPackage);
                            RefreshPackageList();
                            UpdateStatusMessage($"Paket {selectedPackage.Naziv} je uspešno obrisan.");
                            UpdateUndoRedoButtons();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri brisanju paketa: {ex.Message}",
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
            try
            {
                var success = await _commandManager.UndoAsync();
                if (success)
                {
                    LoadPackages();
                    UpdateStatusMessage("Poslednja akcija je poništena.");
                }
                else
                {
                    UpdateStatusMessage("Nema akcija za poništavanje.");
                }

                UpdateUndoRedoButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri poništavanju akcije: {ex.Message}",
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRedo_Click(object sender, EventArgs e)
        {
            try
            {
                var success = await _commandManager.RedoAsync();
                if (success)
                {
                    LoadPackages();
                    UpdateStatusMessage("Akcija je ponovljena.");
                }
                else
                {
                    UpdateStatusMessage("Nema akcija za ponavljanje.");
                }

                UpdateUndoRedoButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri ponavljanju akcije: {ex.Message}",
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    var searchResults = await _packageRepository.SearchAsync(searchText);
                    dataGridViewPackages.DataSource = searchResults.ToList();
                    UpdateStatusMessage($"Pronađeno {searchResults.Count()} paketa za pretragu '{searchText}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during search: {ex.Message}");
                    RefreshPackageList();
                }
            }
        }

        private async void cmbPackageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedType = cmbPackageType.SelectedItem.ToString();
            if (selectedType == "Svi tipovi")
            {
                RefreshPackageList();
            }
            else
            {
                var filteredPackages = await _packageRepository.GetByTypeAsync(selectedType);
                dataGridViewPackages.DataSource = filteredPackages.ToList();
                UpdateStatusMessage($"Prikazano {filteredPackages.Count()} paketa tipa '{selectedType}'.");}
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _notificationService.Detach(this);
            base.OnFormClosed(e);
        }
    }
}
