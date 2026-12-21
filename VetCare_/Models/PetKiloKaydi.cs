
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCare.Models
{
    public class PetKiloKaydi
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        public Pet? Pet { get; set; }

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Kilo { get; set; }

        [Required]
        public DateTime Tarih { get; set; } = DateTime.Today;

        public string? Aciklama { get; set; }
    }
}
