using TuristickaAgencija.Models;
using System;

namespace TuristickaAgencija.Patterns
{
    public class PackageDirector
    {
        public Package CreateBasicPackage(PackageBuilder builder, string naziv, decimal cena, 
            string destinacija, string tipPrevoza, int brojDana, string opis = "")
        {
            return builder
                .Reset()
                .SetName(naziv)
                .SetPrice(cena)
                .SetDestination(destinacija)
                .SetTransport(tipPrevoza)
                .SetDuration(brojDana)
                .SetDescription(opis)
                .SetActive(true)
                .Build();
        }

        public Package CreateSeaPackage(string naziv, decimal cena, string destinacija, string tipPrevoza, int brojDana, string vrstaSmestaja, string opis = "")
        {
            var builder = new SeaPackageBuilder();
            builder.Reset()
                .SetName(naziv)
                .SetPrice(cena)
                .SetDestination(destinacija)
                .SetTransport(tipPrevoza)
                .SetDuration(brojDana)
                .SetDescription(opis)
                .SetActive(true);
            
            builder.SetAccommodation(vrstaSmestaja);
            
            return builder.Build();
        }

        /// <summary>
        /// Kreira kompletan aranžman za planine
        /// </summary>
        public Package CreateMountainPackage(string naziv, decimal cena, string destinacija, 
            string tipPrevoza, int brojDana, string vrstaSmestaja, string dodatneAktivnosti, string opis = "")
        {
            var builder = new MountainPackageBuilder();
            builder.Reset()
                .SetName(naziv)
                .SetPrice(cena)
                .SetDestination(destinacija)
                .SetTransport(tipPrevoza)
                .SetDuration(brojDana)
                .SetDescription(opis)
                .SetActive(true);
            
            builder.SetAccommodation(vrstaSmestaja);
            builder.SetActivities(dodatneAktivnosti);
            
            return builder.Build();
        }

        /// <summary>
        /// Kreira kompletnu ekskurziju
        /// </summary>
        public Package CreateExcursionPackage(string naziv, decimal cena, string destinacija, 
            string tipPrevoza, int brojDana, string vodic, string opis = "")
        {
            var builder = new ExcursionPackageBuilder();
            builder.Reset()
                .SetName(naziv)
                .SetPrice(cena)
                .SetDestination(destinacija)
                .SetTransport(tipPrevoza)
                .SetDuration(brojDana)
                .SetDescription(opis)
                .SetActive(true);
            
            builder.SetGuide(vodic);
            builder.SetDurationDays(brojDana); // Sinhronizuje sa osnovnim brojem dana
            
            return builder.Build();
        }

        /// <summary>
        /// Kreira kompletno krstarenje
        /// </summary>
        public Package CreateCruisePackage(string naziv, decimal cena, string destinacija, 
            string tipPrevoza, int brojDana, string brod, string ruta, DateTime datumPolaska, 
            string tipKabine, string opis = "")
        {
            var builder = new CruisePackageBuilder();
            builder.Reset()
                .SetName(naziv)
                .SetPrice(cena)
                .SetDestination(destinacija)
                .SetTransport(tipPrevoza)
                .SetDuration(brojDana)
                .SetDescription(opis)
                .SetActive(true);
            
            builder.SetShip(brod);
            builder.SetRoute(ruta);
            builder.SetDepartureDate(datumPolaska);
            builder.SetCabinType(tipKabine);
            
            return builder.Build();
        }

        /// <summary>
        /// Kreira standardni paket na osnovu tipa
        /// </summary>
        public Package CreateStandardPackage(string tipPaketa, string naziv, decimal cena, 
            string destinacija, string tipPrevoza, int brojDana, string opis = "")
        {
            return tipPaketa.ToLower() switch
            {
                "more" => CreateSeaPackage(naziv, cena, destinacija, tipPrevoza, brojDana, "Hotel", opis),
                "planine" => CreateMountainPackage(naziv, cena, destinacija, tipPrevoza, brojDana, "Hotel", "Šetnja prirodom", opis),
                "ekskurzija" => CreateExcursionPackage(naziv, cena, destinacija, tipPrevoza, brojDana, "Lokalni vodič", opis),
                "krstarenje" => CreateCruisePackage(naziv, cena, destinacija, tipPrevoza, brojDana, "Turistički brod", 
                    "Standardna ruta", DateTime.Now.AddDays(30), "Standardna kabina", opis),
                _ => throw new ArgumentException($"Nepoznat tip paketa: {tipPaketa}")
            };
        }
    }
}
