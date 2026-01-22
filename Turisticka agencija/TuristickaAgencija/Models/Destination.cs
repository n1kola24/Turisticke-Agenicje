using System;
using System.ComponentModel.DataAnnotations;

namespace TuristickaAgencija.Models
{
    /// <summary>
    /// Model klasa za destinacije
    /// </summary>
    public class Destination
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Zemlja { get; set; } = string.Empty;

        [StringLength(100)]
        public string Region { get; set; } = string.Empty;

        [StringLength(500)]
        public string Opis { get; set; } = string.Empty;

        public bool Popularna { get; set; } = false;

        public override string ToString()
        {
            return $"{Naziv}, {Zemlja}";
        }
    }
}
