using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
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

        public override Package Build()
        {
            ValidatePackage();
            return base.Build();
        }
    }
}
