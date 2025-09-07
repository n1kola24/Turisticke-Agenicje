using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;
using TuristickaAgencija.Patterns.Memento.PackageMemento;

namespace TuristickaAgencija.Patterns.Memento
{
    public static class MementoFactory
    {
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

        public static ClientMemento CreateClientMemento(Client client)
        {
            return new ClientMemento(
                client.Id, client.Ime, client.Prezime, client.BrojPasosa,
                client.DatumRodjenja, client.Email, client.BrojTelefona);
        }

        public static ReservationMemento CreateReservationMemento(Reservation reservation)
        {
            return new ReservationMemento(
                reservation.Id, reservation.ClientId, reservation.PackageId,
                reservation.DatumRezervacije, reservation.DatumPutovanja, reservation.BrojPutnika,
                reservation.UkupnaCena, reservation.Status, reservation.Napomene);
        }
    }
}
