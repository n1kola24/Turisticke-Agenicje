using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TuristickaAgencija.Models;
using TuristickaAgencija.Patterns.Facade;

namespace TuristickaAgencija.Forms
{
    /// <summary>
    /// Form za prikaz i upravljanje destinacijama (preko ITravelAgencyFacade)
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
            LoadDestinationsAsync();
        }

        private void InitializeForm()
        {
            this.Text = "Pregled destinacija";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private async void LoadDestinationsAsync()
        {
            try
            {
                var list = await Task.Run(() =>
                    (_facade.GetAllDestinations() ?? Enumerable.Empty<Destination>()).ToList()
                );

                _destinations = list;
                RefreshDestinationList();

                UpdateStatusMessage($"Učitano je {_destinations.Count} destinacija iz baze podataka.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri učitavanju destinacija: {ex.Message}",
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
                dataGridViewDestinations.Columns[nameof(Destination.Id)].HeaderText = "ID";
                dataGridViewDestinations.Columns[nameof(Destination.Naziv)].HeaderText = "Naziv";
                dataGridViewDestinations.Columns[nameof(Destination.Zemlja)].HeaderText = "Zemlja";
                dataGridViewDestinations.Columns[nameof(Destination.Region)].HeaderText = "Region";
                dataGridViewDestinations.Columns[nameof(Destination.Opis)].HeaderText = "Opis";
                dataGridViewDestinations.Columns[nameof(Destination.Popularna)].HeaderText = "Popularna";

                dataGridViewDestinations.Columns[nameof(Destination.Id)].Width = 50;
                dataGridViewDestinations.Columns[nameof(Destination.Naziv)].Width = 150;
                dataGridViewDestinations.Columns[nameof(Destination.Zemlja)].Width = 120;
                dataGridViewDestinations.Columns[nameof(Destination.Region)].Width = 120;
                dataGridViewDestinations.Columns[nameof(Destination.Opis)].Width = 200;
                dataGridViewDestinations.Columns[nameof(Destination.Popularna)].Width = 80;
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
                        // AddDestinationForm već zove _facade.AddDestination; samo osveži listu
                        await ReloadFromDbAsync();
                        UpdateStatusMessage($"Destinacija je uspešno dodata.");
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
                    // Napravi kopiju da ne menjaš bindovani objekat dok dijalog ne potvrdi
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
                            // AddDestinationForm je već uradio _facade.UpdateDestination(copy)
                            await ReloadFromDbAsync();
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
                        await Task.Run(() => _facade.DeleteDestination(selected.Id));

                        _destinations.Remove(selected);
                        RefreshDestinationList();

                        UpdateStatusMessage($"Destinacija {selected.Naziv} je uspešno obrisana.");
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
                    // Server-side filter kroz facade (ako implementacija vraća filtrirano)
                    var results = await Task.Run(() =>
                        (_facade.GetAllDestinations(searchText) ?? Enumerable.Empty<Destination>()).ToList()
                    );

                    dataGridViewDestinations.DataSource = results;
                    UpdateStatusMessage($"Pronađeno {results.Count} destinacija za '{searchText}'.");
                }
                else
                {
                    // Lokalni filter
                    var filtered = _destinations.Where(d =>
                        (d.Naziv ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (d.Zemlja ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                        (d.Region ?? "").Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    ).ToList();

                    dataGridViewDestinations.DataSource = filtered;
                }
            }
            catch (Exception)
            {
                RefreshDestinationList();
            }
        }

        private async Task ReloadFromDbAsync()
        {
            var fresh = await Task.Run(() =>
                (_facade.GetAllDestinations() ?? Enumerable.Empty<Destination>()).ToList()
            );

            _destinations = fresh;
            RefreshDestinationList();
        }

        private void UpdateStatusMessage(string message)
        {
            Console.WriteLine($"DestinationsViewForm: {message}");
            // ovde može status bar ako ga imaš
        }
    }
}
