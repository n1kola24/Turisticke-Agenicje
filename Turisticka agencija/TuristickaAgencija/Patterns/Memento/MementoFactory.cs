using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;
using TuristickaAgencija.Patterns.Memento.PackageMemento;

namespace TuristickaAgencija.Patterns.Memento
{
    /// <summary>
    /// Factory klasa za kreiranje odgovarajućih memento objekata
    /// </summary>
    public static class MementoFactory
    {
        /// <summary>
        /// Kreira memento objekat za dati Package
        /// </summary>
        /// <param name="package">Package objekat</param>
        /// <returns>Odgovarajući memento objekat</returns>
        public static PackageMemento.PackageMemento CreatePackageMemento(Package package)
        {
            return package switch
            {
                AranzmanZaMore seaPackage => new SeaPackageMemento(
                    seaPackage.Id, seaPackage.Naziv, seaPackage.Cena, seaPackage.VrstaPaketa,
                    seaPackage.Opis, seaPackage.Destinacija, seaPackage.TipPrevoza,
                    seaPackage.BrojDana, seaPackage.DatumKreiranja, seaPackage.Aktivan,
                    seaPackage.VrstaSmestaja),

                AranzmanZaPlanine mountainPackage => new MountainPackageMemento(
                    mountainPackage.Id, mountainPackage.Naziv, mountainPackage.Cena, mountainPackage.VrstaPaketa,
                    mountainPackage.Opis, mountainPackage.Destinacija, mountainPackage.TipPrevoza,
                    mountainPackage.BrojDana, mountainPackage.DatumKreiranja, mountainPackage.Aktivan,
                    mountainPackage.VrstaSmestaja, mountainPackage.DodatneAktivnosti),

                Ekskurzija excursionPackage => new ExcursionPackageMemento(
                    excursionPackage.Id, excursionPackage.Naziv, excursionPackage.Cena, excursionPackage.VrstaPaketa,
                    excursionPackage.Opis, excursionPackage.Destinacija, excursionPackage.TipPrevoza,
                    excursionPackage.BrojDana, excursionPackage.DatumKreiranja, excursionPackage.Aktivan,
                    excursionPackage.Vodic, excursionPackage.Trajanje),

                Krstarenje cruisePackage => new CruisePackageMemento(
                    cruisePackage.Id, cruisePackage.Naziv, cruisePackage.Cena, cruisePackage.VrstaPaketa,
                    cruisePackage.Opis, cruisePackage.Destinacija, cruisePackage.TipPrevoza,
                    cruisePackage.BrojDana, cruisePackage.DatumKreiranja, cruisePackage.Aktivan,
                    cruisePackage.Brod, cruisePackage.Ruta, cruisePackage.DatumPolaska, cruisePackage.TipKabine),

                _ => throw new ArgumentException($"Nepoznat tip paketa: {package.GetType().Name}")
            };
        }

        /// <summary>
        /// Kreira memento objekat za dati Client
        /// </summary>
        /// <param name="client">Client objekat</param>
        /// <returns>ClientMemento objekat</returns>
        public static ClientMemento CreateClientMemento(Client client)
        {
            return new ClientMemento(
                client.Id, client.Ime, client.Prezime, client.BrojPasosa,
                client.DatumRodjenja, client.Email, client.BrojTelefona);
        }

        /// <summary>
        /// Kreira memento objekat za datu Reservation
        /// </summary>
        /// <param name="reservation">Reservation objekat</param>
        /// <returns>ReservationMemento objekat</returns>
        public static ReservationMemento CreateReservationMemento(Reservation reservation)
        {
            return new ReservationMemento(
                reservation.Id, reservation.ClientId, reservation.PackageId,
                reservation.DatumRezervacije, reservation.DatumPutovanja, reservation.BrojPutnika,
                reservation.UkupnaCena, reservation.Status, reservation.Napomene);
        }
    }
}
