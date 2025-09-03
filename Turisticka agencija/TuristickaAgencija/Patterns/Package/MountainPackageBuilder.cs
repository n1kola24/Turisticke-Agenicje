using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
    public class MountainPackageBuilder : PackageBuilder
    {
        private AranzmanZaPlanine MountainPackage => (AranzmanZaPlanine)_package;

        protected override Package CreatePackage()
        {
            return new AranzmanZaPlanine();
        }

        public MountainPackageBuilder SetAccommodation(string vrstaSmestaja)
        {
            MountainPackage.VrstaSmestaja = vrstaSmestaja;
            return this;
        }

        public MountainPackageBuilder SetActivities(string dodatneAktivnosti)
        {
            MountainPackage.DodatneAktivnosti = dodatneAktivnosti;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();
            return base.Build();
        }
    }
}
