using System;
using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public enum RandevuDurumu
    {
        Tamamlandi = 0,   
        Bekliyor = 1,
        Iptal = 2
    }

    public class Muayene
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan seçimi zorunludur.")]
        public int PetId { get; set; }

        public DateTime MuayeneTarihi { get; set; }

        public TimeSpan MuayeneSaati { get; set; }

        [Required(ErrorMessage = "Randevu nedeni / yapılan işlem zorunludur.")]
        [StringLength(500)]
        public string YapilanIslem { get; set; } = string.Empty;

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;
        public string? VeterinerId { get; set; }
        public Pet? Pet { get; set; }
    }
}