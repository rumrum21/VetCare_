
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;
using Microsoft.AspNetCore.Authorization;
namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class PetKiloKayitlariController : Controller
    {
        private readonly VetCareDbContext _context;

        public PetKiloKayitlariController(VetCareDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(int petId, decimal kilo, DateTime tarih, string? aciklama)
        {
            var pet = await _context.Pets.FindAsync(petId);

            if (pet == null)
                return NotFound();

            if (kilo <= 0 || kilo > 999.99m)
            {
                TempData["Hata"] = "Geçerli bir kilo giriniz.";
                return RedirectToAction("Details", "Pets", new { id = petId });
            }

            var kayit = new PetKiloKaydi
            {
                PetId = petId,
                Kilo = kilo,
                Tarih = tarih,
                Aciklama = aciklama
            };

            _context.PetKiloKayitlari.Add(kayit);

            // Hayvanın güncel kilo güncelle.
            pet.Kilo = kilo;

            await _context.SaveChangesAsync();

            TempData["Basarili"] = "Kilo kaydı başarıyla eklendi.";

            return RedirectToAction("Details", "Pets", new { id = petId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var kayit = await _context.PetKiloKayitlari.FindAsync(id);

            if (kayit == null)
                return NotFound();

            int petId = kayit.PetId;

            _context.PetKiloKayitlari.Remove(kayit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Pets", new { id = petId });
        }
    }
}
