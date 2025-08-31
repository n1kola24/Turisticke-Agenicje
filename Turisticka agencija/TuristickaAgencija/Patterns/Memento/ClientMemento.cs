using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Memento
{
    /// <summary>
    /// Memento klasa za Client objekat
    /// </summary>
    public class ClientMemento : IMemento<Client>
    {
        public int Id { get; }
        public string Ime { get; }
        public string Prezime { get; }
        public string BrojPasosa { get; }
        public DateTime DatumRodjenja { get; }
        public string Email { get; }
        public string BrojTelefona { get; }

        public ClientMemento(int id, string ime, string prezime, string brojPasosa, 
            DateTime datumRodjenja, string email, string brojTelefona)
        {
            Id = id;
            Ime = ime;
            Prezime = prezime;
            BrojPasosa = brojPasosa;
            DatumRodjenja = datumRodjenja;
            Email = email;
            BrojTelefona = brojTelefona;
        }

        public Client GetState()
        {
            return new Client
            {
                Id = Id,
                Ime = Ime,
                Prezime = Prezime,
                BrojPasosa = BrojPasosa,
                DatumRodjenja = DatumRodjenja,
                Email = Email,
                BrojTelefona = BrojTelefona
            };
        }
    }
}
