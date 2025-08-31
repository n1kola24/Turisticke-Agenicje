using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns.Memento.PackageMemento
{
    /// <summary>
    /// Memento klasa za Ekskurziju
    /// </summary>
    public class ExcursionPackageMemento : PackageMemento
    {
        public string Vodic { get; }
        public int Trajanje { get; }

        public ExcursionPackageMemento(int id, string naziv, decimal cena, string vrstaPaketa, string opis,
            string destinacija, string tipPrevoza, int brojDana, DateTime datumKreiranja, bool aktivan,
            string vodic, int trajanje)
            : base(id, naziv, cena, vrstaPaketa, opis, destinacija, tipPrevoza, brojDana, datumKreiranja, aktivan)
        {
            Vodic = vodic;
            Trajanje = trajanje;
        }

        public override Package GetState()
        {
            return GetStateExcursionPackage();
        }

        public Ekskurzija GetStateExcursionPackage()
        {
            return new Ekskurzija
            {
                Id = Id,
                Naziv = Naziv,
                Cena = Cena,
                VrstaPaketa = VrstaPaketa,
                Opis = Opis,
                Destinacija = Destinacija,
                TipPrevoza = TipPrevoza,
                BrojDana = BrojDana,
                DatumKreiranja = DatumKreiranja,
                Aktivan = Aktivan,
                Vodic = Vodic,
                Trajanje = Trajanje
            };
        }
    }
}
