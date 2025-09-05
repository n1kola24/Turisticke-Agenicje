using System;
using System.Collections.Generic;
using System.Linq;
using TuristickaAgencija.DataAccess;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Facade
{
    /// <summary>
    /// Implementacija aplikacionog Facade sloja iznad repozitorijuma (svi ID-jevi su int).
    /// </summary>
    public class TravelAgencyFacade : ITravelAgencyFacade
    {
        private readonly DestinationRepository _destRepo;
        private readonly PackageRepository     _packRepo;
        private readonly ClientRepository      _clientRepo;
        private readonly ReservationRepository _resRepo;

        public TravelAgencyFacade(
            DestinationRepository destinationRepository,
            PackageRepository     packageRepository,
            ClientRepository      clientRepository,
            ReservationRepository reservationRepository)
        {
            _destRepo   = destinationRepository  ?? throw new ArgumentNullException(nameof(destinationRepository));
            _packRepo   = packageRepository      ?? throw new ArgumentNullException(nameof(packageRepository));
            _clientRepo = clientRepository       ?? throw new ArgumentNullException(nameof(clientRepository));
            _resRepo    = reservationRepository  ?? throw new ArgumentNullException(nameof(reservationRepository));
        }

        // ====================== DESTINATIONS ======================

        public IEnumerable<Destination> GetAllDestinations(string? search = null)
        {
            if (string.IsNullOrWhiteSpace(search))
                return _destRepo.GetAllAsync().GetAwaiter().GetResult();

            // Pokušaj server-side pretrage, fallback lokalno
            try
            {
                return _destRepo.SearchAsync(search!).GetAwaiter().GetResult();
            }
            catch
            {
                var all = _destRepo.GetAllAsync().GetAwaiter().GetResult();
                return all.Where(d =>
                    (d.Naziv  ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (d.Zemlja ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (d.Region ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase));
            }
        }

        public Destination? GetDestinationById(int id)
            => _destRepo.GetByIdAsync(id).GetAwaiter().GetResult();

        public Destination AddDestination(Destination d)
            => _destRepo.AddAsync(d).GetAwaiter().GetResult();

        public void UpdateDestination(Destination d)
            => _destRepo.UpdateAsync(d).GetAwaiter().GetResult();

        public void DeleteDestination(int id)
            => _destRepo.DeleteAsync(id).GetAwaiter().GetResult();

        public IEnumerable<string> GetAllDestinationNames()
            => _destRepo.GetAllAsync().GetAwaiter().GetResult().Select(d => d.Naziv ?? string.Empty);

        public bool DestinationExistsByName(string name)
        {
            var all = _destRepo.GetAllAsync().GetAwaiter().GetResult();
            return all.Any(d => string.Equals(d.Naziv, name, StringComparison.OrdinalIgnoreCase));
        }

        public int CountDestinations()
            => _destRepo.CountAsync().GetAwaiter().GetResult();

        // ====================== PACKAGES ======================

        public IEnumerable<Package> GetAllPackages(string? searchOrDestination = null)
        {
            if (string.IsNullOrWhiteSpace(searchOrDestination))
                return _packRepo.GetAllAsync().GetAwaiter().GetResult();

            try
            {
                return _packRepo.SearchAsync(searchOrDestination!).GetAwaiter().GetResult();
            }
            catch
            {
                var all = _packRepo.GetAllAsync().GetAwaiter().GetResult();
                var term = searchOrDestination!;
                return all.Where(p =>
                    (p.Naziv        ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (p.VrstaPaketa  ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (p.Destinacija  ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (p.TipPrevoza   ?? "").Contains(term, StringComparison.OrdinalIgnoreCase));
            }
        }

        public IEnumerable<Package> GetPackagesByDestinationId(int destinationId)
        {
            var dest = _destRepo.GetByIdAsync(destinationId).GetAwaiter().GetResult();
            if (dest == null) return Enumerable.Empty<Package>();

            var all = _packRepo.GetAllAsync().GetAwaiter().GetResult();
            return all.Where(p => string.Equals(p.Destinacija, dest.Naziv, StringComparison.OrdinalIgnoreCase));
        }

        public Package? GetPackageById(int id)
            => _packRepo.GetByIdAsync(id).GetAwaiter().GetResult();

        public Package AddPackage(Package p)
            => _packRepo.AddAsync(p).GetAwaiter().GetResult();

        public void UpdatePackage(Package p)
            => _packRepo.UpdateAsync(p).GetAwaiter().GetResult();

        public void DeletePackage(int id)
            => _packRepo.DeleteAsync(id).GetAwaiter().GetResult();

        public bool PackageExists(string naziv, string destinacija, int? ignoreId = null)
        {
            var all = _packRepo.GetAllAsync().GetAwaiter().GetResult();
            return all.Any(p =>
                (!ignoreId.HasValue || p.Id != ignoreId.Value) &&
                string.Equals(p.Naziv, naziv, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Destinacija, destinacija, StringComparison.OrdinalIgnoreCase));
        }

        public int CountPackages()
            => _packRepo.CountAsync().GetAwaiter().GetResult();

        // ====================== CLIENTS ======================

        public IEnumerable<Client> GetAllClients(string? search = null)
        {
            if (string.IsNullOrWhiteSpace(search))
                return _clientRepo.GetAllAsync().GetAwaiter().GetResult();

            try
            {
                return _clientRepo.SearchAsync(search!).GetAwaiter().GetResult();
            }
            catch
            {
                var all = _clientRepo.GetAllAsync().GetAwaiter().GetResult();
                return all.Where(c =>
                    (c.Ime         ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (c.Prezime     ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (c.Email       ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (c.BrojPasosa  ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase));
            }
        }

        public IEnumerable<Client> SearchClients(string term)
            => GetAllClients(term);

        public Client? GetClientById(int id)
            => _clientRepo.GetByIdAsync(id).GetAwaiter().GetResult();

        public Client AddClient(Client c)
        {
            if (!IsPassportUnique(c.BrojPasosa, null))
                throw new InvalidOperationException("Broj pasoša već postoji u sistemu.");

            return _clientRepo.AddAsync(c).GetAwaiter().GetResult();
        }

        public void UpdateClient(Client c)
        {
            if (!IsPassportUnique(c.BrojPasosa, c.Id))
                throw new InvalidOperationException("Broj pasoša već postoji u sistemu.");

            _clientRepo.UpdateAsync(c).GetAwaiter().GetResult();
        }

        public void DeleteClient(int id)
            => _clientRepo.DeleteAsync(id).GetAwaiter().GetResult();

        public bool IsPassportUnique(string brojPasosa, int? ignoreClientId = null)
        {
            var all = _clientRepo.GetAllAsync().GetAwaiter().GetResult();
            return !all.Any(c =>
                (!string.IsNullOrWhiteSpace(brojPasosa)) &&
                string.Equals(c.BrojPasosa, brojPasosa, StringComparison.OrdinalIgnoreCase) &&
                (!ignoreClientId.HasValue || c.Id != ignoreClientId.Value));
        }

        public int CountClients()
            => _clientRepo.CountAsync().GetAwaiter().GetResult();

        // ====================== RESERVATIONS ======================

        public IEnumerable<Reservation> GetAllReservations(string? search = null)
        {
            if (string.IsNullOrWhiteSpace(search))
                return _resRepo.GetAllAsync().GetAwaiter().GetResult();

            try
            {
                return _resRepo.SearchAsync(search!).GetAwaiter().GetResult();
            }
            catch
            {
                var all = _resRepo.GetAllAsync().GetAwaiter().GetResult();
                return all.Where(r =>
                    (r.ClientName         ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (r.PackageName        ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (r.PackageDestination ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase) ||
                    (r.Status             ?? "").Contains(search!, StringComparison.OrdinalIgnoreCase));
            }
        }

        public Reservation? GetReservationById(int id)
            => _resRepo.GetByIdAsync(id).GetAwaiter().GetResult();

        public Reservation AddReservation(Reservation r)
            => _resRepo.AddAsync(r).GetAwaiter().GetResult();

        public void UpdateReservation(Reservation r)
            => _resRepo.UpdateAsync(r).GetAwaiter().GetResult();

        public void DeleteReservation(int id)
            => _resRepo.DeleteAsync(id).GetAwaiter().GetResult();

        public int CountReservations()
            => _resRepo.CountAsync().GetAwaiter().GetResult();
    }
}
