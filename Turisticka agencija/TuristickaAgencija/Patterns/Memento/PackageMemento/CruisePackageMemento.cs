using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns.Memento.PackageMemento
{
    /// <summary>
    /// Memento klasa za Krstarenje
    /// </summary>
    public class CruisePackageMemento : PackageMemento
    {
        public string Brod { get; }
        public string Ruta { get; }
        public DateTime DatumPolaska { get; }
        public string TipKabine { get; }

        public CruisePackageMemento(int id, string naziv, decimal cena, string vrstaPaketa, string opis,
            string destinacija, string tipPrevoza, int brojDana, DateTime datumKreiranja, bool aktivan,
            string brod, string ruta, DateTime datumPolaska, string tipKabine)
            : base(id, naziv, cena, vrstaPaketa, opis, destinacija, tipPrevoza, brojDana, datumKreiranja, aktivan)
        {
            Brod = brod;
            Ruta = ruta;
            DatumPolaska = datumPolaska;
            TipKabine = tipKabine;
        }

        public override Package GetState()
        {
            return GetStateCruisePackage();
        }

        public Krstarenje GetStateCruisePackage()
        {
            return new Krstarenje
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
                Brod = Brod,
                Ruta = Ruta,
                DatumPolaska = DatumPolaska,
                TipKabine = TipKabine
            };
        }
    }
}
