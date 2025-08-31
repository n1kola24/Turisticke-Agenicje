using System;
using System.ComponentModel.DataAnnotations;

namespace TuristickaAgencija.Models
{
    /// <summary>
    /// Bazna klasa za turistički paket
    /// </summary>
    public abstract class Package
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cena mora biti pozitivna")]
        public decimal Cena { get; set; }

        [Required]
        [StringLength(50)]
        public string VrstaPaketa { get; set; } = string.Empty;

        [StringLength(500)]
        public string Opis { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destinacija { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TipPrevoza { get; set; } = string.Empty;

        [Range(1, 365)]
        public int BrojDana { get; set; }

        public DateTime DatumKreiranja { get; set; } = DateTime.Now;

        public bool Aktivan { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Reservation> Rezervacije { get; set; } = new List<Reservation>();

        public override string ToString()
        {
            return $"{Naziv} - {VrstaPaketa} ({Cena:C})";
        }
    }
}

// Re-export package klasa za kompatibilnost
namespace TuristickaAgencija.Models
{
    // Package klase su sada u TuristickaAgencija.Packages namespace-u
    // Ovaj fajl zadržava only baznu Package klasu
}