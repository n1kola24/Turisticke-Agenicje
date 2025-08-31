using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns.Memento.PackageMemento
{
    /// <summary>
    /// Memento klasa za AranzmanZaMore
    /// </summary>
    public class SeaPackageMemento : PackageMemento
    {
        public string VrstaSmestaja { get; }

        public SeaPackageMemento(int id, string naziv, decimal cena, string vrstaPaketa, string opis,
            string destinacija, string tipPrevoza, int brojDana, DateTime datumKreiranja, bool aktivan,
            string vrstaSmestaja)
            : base(id, naziv, cena, vrstaPaketa, opis, destinacija, tipPrevoza, brojDana, datumKreiranja, aktivan)
        {
            VrstaSmestaja = vrstaSmestaja;
        }

        public override Package GetState()
        {
            return GetStateSeaPackage();
        }

        public AranzmanZaMore GetStateSeaPackage()
        {
            return new AranzmanZaMore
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
                VrstaSmestaja = VrstaSmestaja
            };
        }
    }
}
