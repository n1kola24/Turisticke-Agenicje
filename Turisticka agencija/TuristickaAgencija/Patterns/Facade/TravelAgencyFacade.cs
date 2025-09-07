using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Facade
{
    public class TravelAgencyFacade : ITravelAgencyFacade
    {
        private readonly ClientRepository _clients;
        private readonly DestinationRepository _destinations;
        private readonly PackageRepository _packages;
        private readonly ReservationRepository _reservations;

        // 1) Overload koji prima konekciju – koristi se iz Program.cs
        public TravelAgencyFacade(IDatabaseConnection dbConnection)
        {
            if (dbConnection == null) throw new ArgumentNullException(nameof(dbConnection));

            _clients = new ClientRepository(dbConnection);
            _destinations = new DestinationRepository(dbConnection);
            _packages = new PackageRepository(dbConnection);
            _reservations = new ReservationRepository(dbConnection);
        }

        // 2) Postojeći ctor sa repozitorijumima i dalje podržan (npr. za testove/DI)
        public TravelAgencyFacade(
            ClientRepository clients,
            DestinationRepository destinations,
            PackageRepository packages,
            ReservationRepository reservations)
        {
            _clients = clients ?? throw new ArgumentNullException(nameof(clients));
            _destinations = destinations ?? throw new ArgumentNullException(nameof(destinations));
            _packages = packages ?? throw new ArgumentNullException(nameof(packages));
            _reservations = reservations ?? throw new ArgumentNullException(nameof(reservations));
        }

        // ---------- Clients ----------
        public Task<Client?> GetClientByIdAsync(int id) => _clients.GetByIdAsync(id);
        public Task<IEnumerable<Client>> GetAllClientsAsync() => _clients.GetAllAsync();
        public Task<IEnumerable<Client>> SearchClientsAsync(string term) => _clients.SearchAsync(term);

        public async Task<Client> AddClientAsync(Client client)
        {
            if (!string.IsNullOrWhiteSpace(client.BrojPasosa))
            {
                var dupl = await PassportExistsAsync(client.BrojPasosa, null);
                if (dupl) throw new InvalidOperationException("Broj pasoša već postoji u sistemu.");
            }
            return await _clients.AddAsync(client);
        }

        public async Task<Client> UpdateClientAsync(Client client)
        {
            if (!string.IsNullOrWhiteSpace(client.BrojPasosa))
            {
                var dupl = await PassportExistsAsync(client.BrojPasosa, client.Id);
                if (dupl) throw new InvalidOperationException("Broj pasoša već postoji u sistemu.");
            }
            return await _clients.UpdateAsync(client);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            try
            {
                // Prvo proveri da li klijent ima rezervacije
                var reservations = await _reservations.GetByClientIdAsync(id);
                var activeReservations = reservations.Where(r => r.Status != "Otkazana" && r.Status != "Završena").ToList();
                
                if (activeReservations.Any())
                {
                    // Klijent ima aktivne rezervacije - ne može biti obrisan
                    throw new InvalidOperationException(
                        $"Klijent ne može biti obrisan jer ima {activeReservations.Count} aktivnih rezervacija. " +
                        "Prvo otkažite ili izbrisite rezervacije.");
                }
                
                // Može se obrisati - prvo obriši sve rezervacije (ako ih ima)
                var allReservations = reservations.ToList();
                foreach (var reservation in allReservations)
                {
                    await _reservations.DeleteAsync(reservation.Id);
                }
                
                // Zatim obriši klijenta
                return await _clients.DeleteAsync(id);
            }
            catch (InvalidOperationException)
            {
                // Re-throw business logic exceptions
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting client {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> PassportExistsAsync(string passportNumber, int? excludeClientId = null)
        {
            if (string.IsNullOrWhiteSpace(passportNumber)) return false;

            // Normalizuj: trim + case-insensitive
            var target = passportNumber.Trim();

            // Umesto problematičnog expression-predikata u repo sloju, radimo in-memory:
            var all = await _clients.GetAllAsync();

            var dupl = all.Any(c =>
                !string.IsNullOrWhiteSpace(c.BrojPasosa) &&
                string.Equals(c.BrojPasosa.Trim(), target, StringComparison.OrdinalIgnoreCase) &&
                (!excludeClientId.HasValue || c.Id != excludeClientId.Value));

            return dupl;
        }

        // ---------- Destinations ----------
        public Task<Destination?> GetDestinationByIdAsync(int id) => _destinations.GetByIdAsync(id);
        public Task<IEnumerable<Destination>> GetAllDestinationsAsync() => _destinations.GetAllAsync();
        public Task<IEnumerable<Destination>> SearchDestinationsAsync(string query) => _destinations.SearchAsync(query);
        public Task<Destination> AddDestinationAsync(Destination d) => _destinations.AddAsync(d);
        public Task<Destination> UpdateDestinationAsync(Destination d) => _destinations.UpdateAsync(d);
        public Task<bool> DeleteDestinationAsync(int id) => _destinations.DeleteAsync(id);

        // ---------- Packages ----------
        public Task<Package?> GetPackageByIdAsync(int id) => _packages.GetByIdAsync(id);
        public Task<IEnumerable<Package>> GetAllPackagesAsync() => _packages.GetAllAsync();
        public Task<IEnumerable<Package>> SearchPackagesAsync(string term) => _packages.SearchAsync(term);
        public Task<IEnumerable<Package>> GetPackagesByTypeAsync(string vrstaPaketa) => _packages.GetByTypeAsync(vrstaPaketa);

        public async Task<IEnumerable<Package>> GetPackagesByDestinationAsync(string destinationName)
        {
            if (string.IsNullOrWhiteSpace(destinationName)) return Enumerable.Empty<Package>();
            var svi = await _packages.FindAsync(p =>
                p.Aktivan &&
                string.Equals(p.Destinacija, destinationName, StringComparison.OrdinalIgnoreCase));
            return svi.OrderBy(p => p.Naziv).ToList();
        }

        public async Task<List<string>> GetPackageNamesByDestinationAsync(string destinationName)
        {
            if (string.IsNullOrWhiteSpace(destinationName)) return new List<string>();
            var svi = await GetPackagesByDestinationAsync(destinationName);
            return svi.Where(p => !string.IsNullOrWhiteSpace(p.Naziv))
                      .OrderBy(p => p.Naziv)
                      .Select(p => p.Naziv!)
                      .ToList();
        }

        public Task<Package> AddPackageAsync(Package p)
        {
            p.Aktivan = true;
            return _packages.AddAsync(p);
        }
        public Task<Package> UpdatePackageAsync(Package p) => _packages.UpdateAsync(p);
        public Task<bool> DeletePackageAsync(int id) => _packages.DeleteAsync(id); // soft (Aktivan=0)

        // ---------- Reservations ----------
        public Task<Reservation?> GetReservationByIdAsync(int id) => _reservations.GetByIdAsync(id);
        public Task<IEnumerable<Reservation>> GetAllReservationsAsync() => _reservations.GetAllAsync();
        public Task<IEnumerable<Reservation>> SearchReservationsAsync(string term) => _reservations.SearchAsync(term);
        public Task<IEnumerable<Reservation>> GetReservationsByClientIdAsync(int clientId) => _reservations.GetByClientIdAsync(clientId);
        public Task<IEnumerable<Reservation>> GetReservationsByPackageIdAsync(int packageId) => _reservations.GetByPackageIdAsync(packageId);
        public Task<IEnumerable<Reservation>> GetReservationsByStatusAsync(string status) => _reservations.GetByStatusAsync(status);
        public Task<Reservation> AddReservationAsync(Reservation r) => _reservations.AddAsync(r);
        public Task<Reservation> UpdateReservationAsync(Reservation r) => _reservations.UpdateAsync(r);
        public Task<bool> DeleteReservationAsync(int id) => _reservations.DeleteAsync(id);
        public Task<bool> CancelReservationAsync(int reservationId) => _reservations.CancelReservationAsync(reservationId);
    }
}
