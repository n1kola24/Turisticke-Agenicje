using System;
using TuristickaAgencija.Models;
using TuristickaAgencija.Packages;

namespace TuristickaAgencija.Patterns
{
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

        public override Package Build()
        {
            ValidatePackage();

            // Dodatna validacija za krstarenje
            if (string.IsNullOrWhiteSpace(CruisePackage.Brod))
                throw new InvalidOperationException("Brod je obavezan za krstarenje.");

            if (string.IsNullOrWhiteSpace(CruisePackage.Ruta))
                throw new InvalidOperationException("Ruta je obavezna za krstarenje.");

            if (string.IsNullOrWhiteSpace(CruisePackage.TipKabine))
                throw new InvalidOperationException("Tip kabine je obavezan za krstarenje.");

            return base.Build();
        }
    }
}
