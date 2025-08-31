using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Memento
{
    /// <summary>
    /// Memento klasa za Reservation objekat
    /// </summary>
    public class ReservationMemento : IMemento<Reservation>
    {
        public int Id { get; }
        public int ClientId { get; }
        public int PackageId { get; }
        public DateTime DatumRezervacije { get; }
        public DateTime DatumPutovanja { get; }
        public int BrojPutnika { get; }
        public decimal UkupnaCena { get; }
        public string Status { get; }
        public string Napomene { get; }

        public ReservationMemento(int id, int clientId, int packageId, DateTime datumRezervacije,
            DateTime datumPutovanja, int brojPutnika, decimal ukupnaCena, string status, string napomene)
        {
            Id = id;
            ClientId = clientId;
            PackageId = packageId;
            DatumRezervacije = datumRezervacije;
            DatumPutovanja = datumPutovanja;
            BrojPutnika = brojPutnika;
            UkupnaCena = ukupnaCena;
            Status = status;
            Napomene = napomene;
        }

        public Reservation GetState()
        {
            return new Reservation
            {
                Id = Id,
                ClientId = ClientId,
                PackageId = PackageId,
                DatumRezervacije = DatumRezervacije,
                DatumPutovanja = DatumPutovanja,
                BrojPutnika = BrojPutnika,
                UkupnaCena = UkupnaCena,
                Status = Status,
                Napomene = Napomene
            };
        }
    }
}
