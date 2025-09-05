using System.Linq;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za prikaz i upravljanje destinacijama (preko Facade-a)
    /// </summary>
    public partial class DestinationsViewForm : Form
    {
        private readonly ITravelAgencyFacade _facade;
        private List<Destination> _destinations;

        public DestinationsViewForm(ITravelAgencyFacade facade)
        {
            _facade = facade ?? throw new ArgumentNullException(nameof(facade));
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
            // Učitavanje ide u OnShown
        }

        private async void LoadDestinations()
        {
            try
            {
                var destinations = await _facade.GetAllDestinationsAsync();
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

            if (dataGridViewDestinations.Columns.Count > 0)
            {
                dataGridViewDestinations.Columns["Id"].HeaderText = "ID";
                dataGridViewDestinations.Columns["Naziv"].HeaderText = "Naziv";
                dataGridViewDestinations.Columns["Zemlja"].HeaderText = "Zemlja";
                dataGridViewDestinations.Columns["Region"].HeaderText = "Region";
                dataGridViewDestinations.Columns["Opis"].HeaderText = "Opis";
                dataGridViewDestinations.Columns["Popularna"].HeaderText = "Popularna";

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
                using (var addForm = new AddDestinationForm(_facade))
                {
                    if (addForm.ShowDialog() == DialogResult.OK)
                    {
                        // Forma je već snimila kroz facade — samo osveži
                        LoadDestinations();

                        var saved = addForm.Destination;
                        if (saved != null)
                            UpdateStatusMessage($"Destinacija {saved.Naziv} je uspešno dodata.");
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
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is Destination selected)
            {
                try
                {
                    // Napravi kopiju za edit da ne menjaš binding pre snimanja
                    var copy = new Destination
                    {
                        Id = selected.Id,
                        Naziv = selected.Naziv,
                        Zemlja = selected.Zemlja,
                        Region = selected.Region,
                        Opis = selected.Opis,
                        Popularna = selected.Popularna
                    };

                    using (var editForm = new AddDestinationForm(_facade, copy))
                    {
                        if (editForm.ShowDialog() == DialogResult.OK)
                        {
                            // Edit forma je već pozvala Update preko facade-a
                            LoadDestinations();
                            UpdateStatusMessage($"Destinacija {copy.Naziv} je uspešno ažurirana.");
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
            if (dataGridViewDestinations.CurrentRow?.DataBoundItem is Destination selected)
            {
                var result = MessageBox.Show(
                    $"Da li ste sigurni da želite da obrišete destinaciju {selected.Naziv}?",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var success = await _facade.DeleteDestinationAsync(selected.Id);

                        if (success)
                        {
                            _destinations.Remove(selected);
                            RefreshDestinationList();
                            UpdateStatusMessage($"Destinacija {selected.Naziv} je uspešno obrisana.");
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
                return;
            }

            try
            {
                if (searchText.Length >= 2)
                {
                    var searchResults = await _facade.SearchDestinationsAsync(searchText);
                    dataGridViewDestinations.DataSource = searchResults.ToList();
                    UpdateStatusMessage($"Pronađeno {searchResults.Count()} destinacija za pretragu '{searchText}'.");
                }
                else
                {
                    var filtered = _destinations.Where(d =>
                        (d.Naziv ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (d.Zemlja ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        ((d.Region ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    ).ToList();

                    dataGridViewDestinations.DataSource = filtered;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during search: {ex.Message}");
                RefreshDestinationList();
            }
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"DestinationsViewForm: {message}");
        }
    }
}
