using TuristickaAgencija.Models;

namespace TuristickaAgencija.Patterns
{
    public abstract class PackageBuilder
    {
        protected Package _package = null!;

        public PackageBuilder()
        {
            Reset();
        }

        public virtual PackageBuilder Reset()
        {
            _package = CreatePackage();
            return this;
        }

        protected abstract Package CreatePackage();

        public virtual PackageBuilder SetName(string naziv)
        {
            _package.Naziv = naziv;
            return this;
        }

        public virtual PackageBuilder SetPrice(decimal cena)
        {
            _package.Cena = cena;
            return this;
        }

        public virtual PackageBuilder SetDestination(string destinacija)
        {
            _package.Destinacija = destinacija;
            return this;
        }

        public virtual PackageBuilder SetTransport(string tipPrevoza)
        {
            _package.TipPrevoza = tipPrevoza;
            return this;
        }

        public virtual PackageBuilder SetDuration(int brojDana)
        {
            _package.BrojDana = brojDana;
            return this;
        }

        public virtual PackageBuilder SetDescription(string opis)
        {
            _package.Opis = opis;
            return this;
        }

        public virtual PackageBuilder SetActive(bool aktivan = true)
        {
            _package.Aktivan = aktivan;
            return this;
        }

        public virtual PackageBuilder SetId(int id)
        {
            _package.Id = id;
            return this;
        }

        public virtual Package Build()
        {
            var result = _package;
            
            return result;
        }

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