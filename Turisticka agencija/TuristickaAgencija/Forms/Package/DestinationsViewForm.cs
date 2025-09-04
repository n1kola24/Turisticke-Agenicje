using TuristickaAgencija.Models;
using TuristickaAgencija.DataAccess;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za prikaz i upravljanje destinacijama
    /// </summary>
    public partial class DestinationsViewForm : Form
    {
        private readonly DestinationRepository _destinationRepository;
        private List<Destination> _destinations;

        public DestinationsViewForm(DestinationRepository destinationRepository)
        {
            _destinationRepository = destinationRepository ?? throw new ArgumentNullException(nameof(destinationRepository));
            _destinations = new List<Destination>();
            
            InitializeComponent();
            InitializeForm();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadDestinations();
        }

        private void InitializeForm()
        {
            this.Text = "Pregled destinacija";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            
            // Ne učitavaj destinacije odmah, nego kada se forma prikaže
        }

        private async void LoadDestinations()
        {
            try
            {
                var destinations = await _destinationRepository.GetAllAsync();
                _destinations = destinations.ToList();
                RefreshDestinationList();
                
                UpdateStatusMessage($"Učitano je {_destinations.Count} destinacija iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju destinacija iz baze: {ex.Message}", 
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                _destinations = new List<Destination>();
                RefreshDestinationList();
            }
        }

        private void RefreshDestinationList()
        {
            dataGridViewDestinations.DataSource = null;
            dataGridViewDestinations.DataSource = _destinations;
            
            // Configure columns
            if (dataGridViewDestinations.Columns.Count > 0)
            {
                dataGridViewDestinations.Columns["Id"].HeaderText = "ID";
                dataGridViewDestinations.Columns["Naziv"].HeaderText = "Naziv";
                dataGridViewDestinations.Columns["Zemlja"].HeaderText = "Zemlja";
                dataGridViewDestinations.Columns["Region"].HeaderText = "Region";
                dataGridViewDestinations.Columns["Opis"].HeaderText = "Opis";
                dataGridViewDestinations.Columns["Popularna"].HeaderText = "Popularna";
                
                // Adjust column widths
                dataGridViewDestinations.Columns["Id"].Width = 50;
                dataGridViewDestinations.Columns["Naziv"].Width = 150;
                dataGridViewDestinations.Columns["Zemlja"].Width = 120;
                dataGridViewDestinations.Columns["Region"].Width = 120;
                dataGridViewDestinations.Columns["Opis"].Width = 200;
                dataGridViewDestinations.Columns["Popularna"].Width = 80;
            }
        }

        private async void btnAddDestination_Click(object sender, EventArgs e)
        {
            try
            {
                using (var addForm = new AddDestinationForm())
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        var newDestination = addForm.Destination;
                        if (newDestination != null)
                        {
                            var savedDestination = await _destinationRepository.AddAsync(newDestination);
                            _destinations.Add(savedDestination);
                            RefreshDestinationList();
                            
                            UpdateStatusMessage($"Destinacija {savedDestination.Naziv} je uspešno dodana.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju destinacije: {ex.Message}", 
                              "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEditDestination_Click(object sender, EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is Destination selectedDestination)
            {
                try
                {
                    // Kreiraj kopiju destinacije za edit
                    var destinationCopy = new Destination
                    {
                        Id = selectedDestination.Id,
                        Naziv = selectedDestination.Naziv,
                        Zemlja = selectedDestination.Zemlja,
                        Region = selectedDestination.Region,
                        Opis = selectedDestination.Opis,
                        Popularna = selectedDestination.Popularna
                    };

                    using (var editForm = new AddDestinationForm(destinationCopy))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            await _destinationRepository.UpdateAsync(destinationCopy);
                            LoadDestinations(); // Refresh from database
                            
                            UpdateStatusMessage($"Destinacija {destinationCopy.Naziv} je uspešno ažurirana.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri ažuriranju destinacije: {ex.Message}", 
                                  "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete destinaciju za izmenu.", 
                              "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDeleteDestination_Click(object sender, EventArgs e)
        {
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is Destination selectedDestination)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete destinaciju {selectedDestination.Naziv}?",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var success = await _destinationRepository.DeleteAsync(selectedDestination.Id);
                        
                        if (success)
                        {
                            _destinations.Remove(selectedDestination);
                            RefreshDestinationList();
                            
                            UpdateStatusMessage($"Destinacija {selectedDestination.Naziv} je uspešno obrisana.");
                        }
                        else
                        {
                            MessageBox.Show("Destinacija nije mogla biti obrisana.", 
                                          "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri brisanju destinacije: {ex.Message}", 
                                      "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Molimo vas da odaberete destinaciju za brisanje.", 
                              "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var searchText = txtSearch.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                RefreshDestinationList();
            }
            else
            {
                try
                {
                    if (searchText.Length >= 2)
                    {
                        var searchResults = await _destinationRepository.SearchAsync(searchText);
                        dataGridViewDestinations.DataSource = searchResults.ToList();
                        UpdateStatusMessage($"Pronađeno {searchResults.Count()} destinacija za pretragu '{searchText}'.");
                    }
                    else
                    {
                        var filteredDestinations = _destinations.Where(d =>
                            d.Naziv.ToLower().Contains(searchText.ToLower()) ||
                            d.Zemlja.ToLower().Contains(searchText.ToLower()) ||
                            (d.Region?.ToLower().Contains(searchText.ToLower()) ?? false)
                        ).ToList();

                        dataGridViewDestinations.DataSource = filteredDestinations;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during search: {ex.Message}");
                    RefreshDestinationList();
                }
            }
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"DestinationsViewForm: {message}");
            // Can be extended to show status in status bar if needed
        }
    }
}
