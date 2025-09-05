using System.Collections.Generic;
using System.Threading.Tasks;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Facade
{
    public interface ITravelAgencyFacade
    {
        // ---- Clients ----
        Task<Client?> GetClientByIdAsync(int id);
        Task<IEnumerable<Client>> GetAllClientsAsync();
        Task<IEnumerable<Client>> SearchClientsAsync(string term);
        Task<Client> AddClientAsync(Client client);
        Task<Client> UpdateClientAsync(Client client);
        Task<bool> DeleteClientAsync(int id);
        Task<bool> PassportExistsAsync(string passportNumber, int? excludeClientId = null);

        // ---- Destinations ----
        Task<Destination?> GetDestinationByIdAsync(int id);
        Task<IEnumerable<Destination>> GetAllDestinationsAsync();
        Task<IEnumerable<Destination>> SearchDestinationsAsync(string query);
        Task<Destination> AddDestinationAsync(Destination destination);
        Task<Destination> UpdateDestinationAsync(Destination destination);
        Task<bool> DeleteDestinationAsync(int id);

        // ---- Packages ----
        Task<Package?> GetPackageByIdAsync(int id);
        Task<IEnumerable<Package>> GetAllPackagesAsync();
        Task<IEnumerable<Package>> SearchPackagesAsync(string term);
        Task<IEnumerable<Package>> GetPackagesByTypeAsync(string vrstaPaketa);
        Task<IEnumerable<Package>> GetPackagesByDestinationAsync(string destinationName);
        Task<List<string>> GetPackageNamesByDestinationAsync(string destinationName);
        Task<Package> AddPackageAsync(Package package);
        Task<Package> UpdatePackageAsync(Package package);
        Task<bool> DeletePackageAsync(int id); // soft delete (Aktivan=1->0)

        // ---- Reservations ----
        Task<Reservation?> GetReservationByIdAsync(int id);
        Task<IEnumerable<Reservation>> GetAllReservationsAsync();
        Task<IEnumerable<Reservation>> SearchReservationsAsync(string term);
        Task<IEnumerable<Reservation>> GetReservationsByClientIdAsync(int clientId);
        Task<IEnumerable<Reservation>> GetReservationsByPackageIdAsync(int packageId);
        Task<IEnumerable<Reservation>> GetReservationsByStatusAsync(string status);
        Task<Reservation> AddReservationAsync(Reservation reservation);
        Task<Reservation> UpdateReservationAsync(Reservation reservation);
        Task<bool> DeleteReservationAsync(int id);
        Task<bool> CancelReservationAsync(int reservationId);
    }
}
