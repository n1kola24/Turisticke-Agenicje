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

    /// <summary>
    /// Konkretni Builder za Aranžman za More
    /// </summary>
    public class SeaPackageBuilder : PackageBuilder
    {
        private AranzmanZaMore SeaPackage => (AranzmanZaMore)_package;

        protected override Package CreatePackage()
        {
            return new AranzmanZaMore();
        }

        /// <summary>
        /// Postavlja vrstu smeštaja za morski paket
        /// </summary>
        public SeaPackageBuilder SetAccommodation(string vrstaSmestaja)
        {
            SeaPackage.VrstaSmestaja = vrstaSmestaja;
            return this;
        }

        /// <summary>
        /// Postavlja broj zvezdica hotela
        /// </summary>
        public SeaPackageBuilder SetStars(int zvezdice)
        {
            SeaPackage.ZvezdiceHotela = zvezdice;
            return this;
        }

        /// <summary>
        /// Postavlja usluge obroka
        /// </summary>
        public SeaPackageBuilder SetMeals(bool dorucak = false, bool rucak = false, bool vecera = false)
        {
            SeaPackage.UkljucenDorucak = dorucak;
            SeaPackage.UkljucenRucak = rucak;
            SeaPackage.UkljucenVecera = vecera;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();
            return base.Build();
        }
    }

    /// <summary>
    /// Konkretni Builder za Aranžman za Planine
    /// </summary>
    public class MountainPackageBuilder : PackageBuilder
    {
        private AranzmanZaPlanine MountainPackage => (AranzmanZaPlanine)_package;

        protected override Package CreatePackage()
        {
            return new AranzmanZaPlanine();
        }

        /// <summary>
        /// Postavlja vrstu smeštaja za planinski paket
        /// </summary>
        public MountainPackageBuilder SetAccommodation(string vrstaSmestaja)
        {
            MountainPackage.VrstaSmestaja = vrstaSmestaja;
            return this;
        }

        /// <summary>
        /// Postavlja dodatne aktivnosti
        /// </summary>
        public MountainPackageBuilder SetActivities(string dodatneAktivnosti)
        {
            MountainPackage.DodatneAktivnosti = dodatneAktivnosti;
            return this;
        }

        /// <summary>
        /// Postavlja usluge vodiča
        /// </summary>
        public MountainPackageBuilder SetGuideServices(bool vodicUsluge = true)
        {
            MountainPackage.VodicUsluge = vodicUsluge;
            return this;
        }

        /// <summary>
        /// Postavlja skijašku opremu
        /// </summary>
        public MountainPackageBuilder SetSkiEquipment(bool skijaskaOprema = false)
        {
            MountainPackage.SkijaskaOprema = skijaskaOprema;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();
            return base.Build();
        }
    }

    /// <summary>
    /// Konkretni Builder za Ekskurziju
    /// </summary>
    public class ExcursionPackageBuilder : PackageBuilder
    {
        private Ekskurzija ExcursionPackage => (Ekskurzija)_package;

        protected override Package CreatePackage()
        {
            return new Ekskurzija();
        }

        /// <summary>
        /// Postavlja vodiča za ekskurziju
        /// </summary>
        public ExcursionPackageBuilder SetGuide(string vodic)
        {
            ExcursionPackage.Vodic = vodic;
            return this;
        }

        /// <summary>
        /// Postavlja trajanje ekskurzije u satima
        /// </summary>
        public ExcursionPackageBuilder SetDurationHours(int trajanje)
        {
            ExcursionPackage.Trajanje = trajanje;
            return this;
        }

        /// <summary>
        /// Postavlja mesta za obilazak
        /// </summary>
        public ExcursionPackageBuilder SetSightseeing(string obilasciMesta)
        {
            ExcursionPackage.ObilasciMesta = obilasciMesta;
            return this;
        }

        /// <summary>
        /// Postavlja da li su uključene ulaznice
        /// </summary>
        public ExcursionPackageBuilder SetTicketsIncluded(bool ukljucenUlaznice = true)
        {
            ExcursionPackage.UkljucenUlaznice = ukljucenUlaznice;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();

            // Dodatna validacija za ekskurziju
            if (string.IsNullOrWhiteSpace(ExcursionPackage.Vodic))
                throw new InvalidOperationException("Vodič je obavezan za ekskurziju.");

            return base.Build();
        }
    }

    /// <summary>
    /// Konkretni Builder za Krstarenje
    /// </summary>
    public class CruisePackageBuilder : PackageBuilder
    {
        private Krstarenje CruisePackage => (Krstarenje)_package;

        protected override Package CreatePackage()
        {
            return new Krstarenje();
        }

        /// <summary>
        /// Postavlja brod za krstarenje
        /// </summary>
        public CruisePackageBuilder SetShip(string brod)
        {
            CruisePackage.Brod = brod;
            return this;
        }

        /// <summary>
        /// Postavlja rutu krstarenja
        /// </summary>
        public CruisePackageBuilder SetRoute(string ruta)
        {
            CruisePackage.Ruta = ruta;
            return this;
        }

        /// <summary>
        /// Postavlja datum polaska
        /// </summary>
        public CruisePackageBuilder SetDepartureDate(DateTime datumPolaska)
        {
            CruisePackage.DatumPolaska = datumPolaska;
            return this;
        }

        /// <summary>
        /// Postavlja tip kabine
        /// </summary>
        public CruisePackageBuilder SetCabinType(string tipKabine)
        {
            CruisePackage.TipKabine = tipKabine;
            return this;
        }

        /// <summary>
        /// Postavlja all-inclusive opciju
        /// </summary>
        public CruisePackageBuilder SetAllInclusive(bool allInclusive = false)
        {
            CruisePackage.AllInclusive = allInclusive;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();

            // Dodatna validacija za krstarenje
            if (string.IsNullOrWhiteSpace(CruisePackage.Brod))
                throw new InvalidOperationException("Brod je obavezan za krstarenje.");

            if (string.IsNullOrWhiteSpace(CruisePackage.Ruta))
                throw new InvalidOperationException("Ruta je obavezna za krstarenje.");

            if (CruisePackage.DatumPolaska <= DateTime.Now)
                throw new InvalidOperationException("Datum polaska mora biti u budućnosti.");

            return base.Build();
        }
    }
}
