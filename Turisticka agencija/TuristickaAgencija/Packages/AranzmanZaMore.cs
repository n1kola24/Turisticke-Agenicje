using System.ComponentModel.DataAnnotations;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Packages
{
    /// <summary>
    /// Aranžman za more - sadrži destinaciju, tip prevoza, vrstu smeštaja
    /// </summary>
    public class AranzmanZaMore : Package
    {
        [Required]
        [StringLength(50)]
        public string VrstaSmestaja { get; set; } = string.Empty;

        public AranzmanZaMore()
        {
            VrstaPaketa = "More";
        }
    }
}
