using System.Collections.Generic;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Facade
{
    /// <summary>
    /// Jedinstvena tačka pristupa domen operacijama za WinForms sloj.
    /// Sinhroni interfejs koji internu async logiku repo-a obavija u blocking pozive.
    /// </summary>
    public interface ITravelAgencyFacade
    {
        // -------- Destinations --------
        IEnumerable<Destination> GetAllDestinations(string? search = null);
        Destination? GetDestinationById(int id);
        Destination AddDestination(Destination d);
        void UpdateDestination(Destination d);
        void DeleteDestination(int id);
        IEnumerable<string> GetAllDestinationNames();
        bool DestinationExistsByName(string name);
        int CountDestinations();

        // -------- Packages --------
        IEnumerable<Package> GetAllPackages(string? searchOrDestination = null);
        IEnumerable<Package> GetPackagesByDestinationId(int destinationId);
        Package? GetPackageById(int id);
        Package AddPackage(Package p);
        void UpdatePackage(Package p);
        void DeletePackage(int id);
        bool PackageExists(string naziv, string destinacija, int? ignoreId = null);
        int CountPackages();

        // -------- Clients --------
        IEnumerable<Client> GetAllClients(string? search = null);
        IEnumerable<Client> SearchClients(string term);
        Client? GetClientById(int id);
        Client AddClient(Client c);
        void UpdateClient(Client c);
        void DeleteClient(int id);
        bool IsPassportUnique(string brojPasosa, int? ignoreClientId = null);
        int CountClients();

        // -------- Reservations --------
        IEnumerable<Reservation> GetAllReservations(string? search = null);
        Reservation? GetReservationById(int id);
        Reservation AddReservation(Reservation r);
        void UpdateReservation(Reservation r);
        void DeleteReservation(int id);
        int CountReservations();
    }
}
