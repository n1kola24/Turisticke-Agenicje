using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
    public class SeaPackageBuilder : PackageBuilder
    {
        private AranzmanZaMore SeaPackage => (AranzmanZaMore)_package;

        protected override Package CreatePackage()
        {
            return new AranzmanZaMore();
        }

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
