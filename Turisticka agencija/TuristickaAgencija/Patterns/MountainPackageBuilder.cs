using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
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

        public override Package Build()
        {
            ValidatePackage();
            return base.Build();
        }
    }
}
