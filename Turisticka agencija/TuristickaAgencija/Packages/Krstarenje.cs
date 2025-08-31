using System;
using System.ComponentModel.DataAnnotations;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Packages
{
    /// <summary>
    /// Krstarenje - sadrži brod, rutu, datum polaska, tip kabine
    /// </summary>
    public class Krstarenje : Package
    {
        [Required]
        [StringLength(100)]
        public string Brod { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Ruta { get; set; } = string.Empty;

        [Required]
        public DateTime DatumPolaska { get; set; }

        [Required]
        [StringLength(50)]
        public string TipKabine { get; set; } = string.Empty;

        public Krstarenje()
        {
            VrstaPaketa = "Krstarenje";
        }
    }
}
