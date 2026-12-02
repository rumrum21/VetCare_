
using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class Ilac
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlaç adı zorunludur.")]
        [StringLength(100)]
        public string IlacAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlaç türü zorunludur.")]
        public string IlacTuru { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        [Required]
        public int StokMiktari { get; set; }

        public int KritikStokSeviyesi { get; set; }

        public DateTime? SonKullanmaTarihi { get; set; }

        public decimal BirimFiyat { get; set; }
    }
}
