using System;

namespace TuristickaAgencija.Patterns
{
    public static class PackageBuilderFactory
    {
        /// <param name="packageType">Tip paketa (More, Planine, Ekskurzija, Krstarenje)</param>
        /// <returns>Odgovarajući PackageBuilder</returns>
        public static PackageBuilder CreateBuilder(string packageType)
        {
            return packageType?.ToLower() switch
            {
                "more" => new SeaPackageBuilder(),
                "planine" => new MountainPackageBuilder(),
                "ekskurzija" => new ExcursionPackageBuilder(),
                "krstarenje" => new CruisePackageBuilder(),
                _ => throw new ArgumentException($"Nepoznat tip paketa: {packageType}. " +
                    "Podržani tipovi: More, Planine, Ekskurzija, Krstarenje")
            };
        }

        public static string[] GetAvailablePackageTypes()
        {
            return new[] { "More", "Planine", "Ekskurzija", "Krstarenje" };
        }

        public static bool IsValidPackageType(string packageType)
        {
            if (string.IsNullOrWhiteSpace(packageType))
                return false;

            var validTypes = GetAvailablePackageTypes();
            return Array.Exists(validTypes, type => 
                string.Equals(type, packageType, StringComparison.OrdinalIgnoreCase));
        }

        public static PackageBuilder CreateBuilderSafe(string packageType)
        {
            if (!IsValidPackageType(packageType))
            {
                throw new ArgumentException($"Nevaljan tip paketa: {packageType}. " +
                    $"Dostupni tipovi: {string.Join(", ", GetAvailablePackageTypes())}");
            }

            return CreateBuilder(packageType);
        }
    }
}
