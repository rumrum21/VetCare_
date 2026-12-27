
using System;
using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class Asi
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }
        public Pet? Pet { get; set; }

        [Required(ErrorMessage = "Aşı adı boş bırakılamaz.")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required]
        public DateTime AsiTarihi { get; set; }

        public DateTime? SonrakiAsiTarihi { get; set; }
        public DateTime? HatirlatilanTarih { get; set; }
        public string? Veteriner { get; set; }

        public string? Aciklama { get; set; }
    }
}
