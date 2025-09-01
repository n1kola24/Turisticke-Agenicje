using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
    public class ExcursionPackageBuilder : PackageBuilder
    {
        private Ekskurzija ExcursionPackage => (Ekskurzija)_package;

        protected override Package CreatePackage()
        {
            return new Ekskurzija();
        }

        public ExcursionPackageBuilder SetGuide(string vodic)
        {
            ExcursionPackage.Vodic = vodic;
            return this;
        }

        public ExcursionPackageBuilder SetDurationDays(int trajanje)
        {
            ExcursionPackage.Trajanje = trajanje;
            return this;
        }

        public override Package Build()
        {
            ValidatePackage();

            if (string.IsNullOrWhiteSpace(ExcursionPackage.Vodic))
                throw new InvalidOperationException("Vodič je obavezan za ekskurziju.");

            return base.Build();
        }
    }
}
