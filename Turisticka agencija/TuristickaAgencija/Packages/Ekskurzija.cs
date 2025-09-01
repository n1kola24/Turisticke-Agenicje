using System.ComponentModel.DataAnnotations;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Packages
{
    public class Ekskurzija : Package
    {
        [Required]
        [StringLength(100)]
        public string Vodic { get; set; } = string.Empty;

        [Range(1, 30)]
        public int Trajanje { get; set; } // u danima

        public Ekskurzija()
        {
            VrstaPaketa = "Ekskurzija";
        }
    }
}
