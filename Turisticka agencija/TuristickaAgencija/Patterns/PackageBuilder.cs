using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns
{
    /// <summary>
    /// Builder Pattern - Apstraktni builder za turistićke pakete
    /// Omogućava postepeno kreiranje različitih tipova paketa kroz chain-ovanje metoda
    /// </summary>
    public abstract class PackageBuilder
    {
        protected Package _package = null!;

        public PackageBuilder()
        {
            Reset();
        }

        /// <summary>
        /// Resetuje builder i kreira novi paket
        /// </summary>
        public virtual void Reset()
        {
            _package = CreatePackage();
        }

        /// <summary>
        /// Kreiranje specifićnog tipa paketa - implementira konkretni builder
        /// </summary>
        protected abstract Package CreatePackage();

        /// <summary>
        /// Postavlja naziv paketa
        /// </summary>
        public virtual PackageBuilder SetName(string naziv)
        {
            _package.Naziv = naziv;
            return this;
        }

        /// <summary>
        /// Postavlja cenu paketa
        /// </summary>
        public virtual PackageBuilder SetPrice(decimal cena)
        {
            _package.Cena = cena;
            return this;
        }

        /// <summary>
        /// Postavlja destinaciju paketa
        /// </summary>
        public virtual PackageBuilder SetDestination(string destinacija)
        {
            _package.Destinacija = destinacija;
            return this;
        }

        /// <summary>
        /// Postavlja tip prevoza
        /// </summary>
        public virtual PackageBuilder SetTransport(string tipPrevoza)
        {
            _package.TipPrevoza = tipPrevoza;
            return this;
        }

        /// <summary>
        /// Postavlja broj dana
        /// </summary>
        public virtual PackageBuilder SetDuration(int brojDana)
        {
            _package.BrojDana = brojDana;
            return this;
        }

        /// <summary>
        /// Postavlja opis paketa
        /// </summary>
        public virtual PackageBuilder SetDescription(string opis)
        {
            _package.Opis = opis;
            return this;
        }

        /// <summary>
        /// Postavlja da li je paket aktivan
        /// </summary>
        public virtual PackageBuilder SetActive(bool aktivan = true)
        {
            _package.Aktivan = aktivan;
            return this;
        }

        /// <summary>
        /// Postavlja ID paketa (za izmenu postojećeg paketa)
        /// </summary>
        public virtual PackageBuilder SetId(int id)
        {
            _package.Id = id;
            return this;
        }

        /// <summary>
        /// Finalizuje kreiranje paketa i vraća gotov objekat
        /// </summary>
        public virtual Package Build()
        {
            var result = _package;
            Reset(); // Resetuj builder za sledeće korišćenje
            return result;
        }

        /// <summary>
        /// Validira da li su sva potrebna polja postavljena
        /// </summary>
        protected virtual bool ValidatePackage()
        {
            if (string.IsNullOrWhiteSpace(_package.Naziv))
                throw new InvalidOperationException("Naziv paketa je obavezan.");

            if (_package.Cena <= 0)
                throw new InvalidOperationException("Cena paketa mora biti pozitivna.");

            if (string.IsNullOrWhiteSpace(_package.Destinacija))
                throw new InvalidOperationException("Destinacija je obavezna.");

            if (_package.BrojDana <= 0)
                throw new InvalidOperationException("Broj dana mora biti pozitivan.");

            return true;
        }
    }
}