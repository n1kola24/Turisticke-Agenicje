using System.ComponentModel.DataAnnotations;
using TuristickaAgencija.Models;

namespace TuristickaAgencija.Packages
{
    /// <summary>
    /// Aranžman za planine - sadrži destinaciju, tip prevoza, vrstu smeštaja, dodatne aktivnosti
    /// </summary>
    public class AranzmanZaPlanine : Package
    {
        [Required]
        [StringLength(50)]
        public string VrstaSmestaja { get; set; } = string.Empty;

        [StringLength(200)]
        public string DodatneAktivnosti { get; set; } = string.Empty;

        public AranzmanZaPlanine()
        {
            VrstaPaketa = "Planine";
        }
    }
}
