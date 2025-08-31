using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns.Memento.PackageMemento
{
    /// <summary>
    /// Bazna apstraktna klasa za sve Package memento objekte
    /// </summary>
    public abstract class PackageMemento : IMemento<Package>
    {
        public int Id { get; }
        public string Naziv { get; }
        public decimal Cena { get; }
        public string VrstaPaketa { get; }
        public string Opis { get; }
        public string Destinacija { get; }
        public string TipPrevoza { get; }
        public int BrojDana { get; }
        public DateTime DatumKreiranja { get; }
        public bool Aktivan { get; }

        protected PackageMemento(int id, string naziv, decimal cena, string vrstaPaketa, string opis, 
            string destinacija, string tipPrevoza, int brojDana, DateTime datumKreiranja, bool aktivan)
        {
            Id = id;
            Naziv = naziv;
            Cena = cena;
            VrstaPaketa = vrstaPaketa;
            Opis = opis;
            Destinacija = destinacija;
            TipPrevoza = tipPrevoza;
            BrojDana = brojDana;
            DatumKreiranja = datumKreiranja;
            Aktivan = aktivan;
        }

        /// <summary>
        /// Apstraktna metoda za vraćanje Package objekta sa sačuvanim stanjem
        /// </summary>
        /// <returns>Package objekat sa vraćenim stanjem</returns>
        public abstract Package GetState();
    }
}
