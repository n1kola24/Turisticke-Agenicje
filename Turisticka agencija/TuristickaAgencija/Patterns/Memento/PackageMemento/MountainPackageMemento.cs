using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns.Memento.PackageMemento
{
    /// <summary>
    /// Memento klasa za AranzmanZaPlanine
    /// </summary>
    public class MountainPackageMemento : PackageMemento
    {
        public string VrstaSmestaja { get; }
        public string DodatneAktivnosti { get; }

        public MountainPackageMemento(int id, string naziv, decimal cena, string vrstaPaketa, string opis,
            string destinacija, string tipPrevoza, int brojDana, DateTime datumKreiranja, bool aktivan,
            string vrstaSmestaja, string dodatneAktivnosti)
            : base(id, naziv, cena, vrstaPaketa, opis, destinacija, tipPrevoza, brojDana, datumKreiranja, aktivan)
        {
            VrstaSmestaja = vrstaSmestaja;
            DodatneAktivnosti = dodatneAktivnosti;
        }

        public override Package GetState()
        {
            return GetStateMountainPackage();
        }

        public AranzmanZaPlanine GetStateMountainPackage()
        {
            return new AranzmanZaPlanine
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
                VrstaSmestaja = VrstaSmestaja,
                DodatneAktivnosti = DodatneAktivnosti
            };
        }
    }
}
