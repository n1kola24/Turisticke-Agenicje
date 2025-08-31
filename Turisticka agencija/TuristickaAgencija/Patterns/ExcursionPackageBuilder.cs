using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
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
        /// Postavlja trajanje ekskurzije u danima
        /// </summary>
        public ExcursionPackageBuilder SetDurationDays(int trajanje)
        {
            ExcursionPackage.Trajanje = trajanje;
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
}
