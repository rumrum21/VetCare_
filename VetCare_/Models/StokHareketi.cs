
using System;
using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class StokHareketi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlaç seçimi zorunludur.")]
        public int IlacId { get; set; }

        public Ilac? Ilac { get; set; }

        [Required(ErrorMessage = "Hareket türü seçilmelidir.")]
        public string HareketTuru { get; set; } = string.Empty;

        [Required(ErrorMessage = "Miktar zorunludur.")]
        [Range(1, 100000, ErrorMessage = "Miktar en az 1 olmalıdır.")]
        public int Miktar { get; set; }

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Tarih { get; set; } = DateTime.Today;

        public string? Aciklama { get; set; }
    }
}
