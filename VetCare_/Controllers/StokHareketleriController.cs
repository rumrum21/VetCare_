
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;
using Microsoft.AspNetCore.Authorization;
namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class StokHareketleriController : Controller
    {
        private readonly VetCareDbContext _context;

        public StokHareketleriController(VetCareDbContext context)
        {
            _context = context;
        }

        // Stok hareketlerini listeleme
        public IActionResult Index()
        {
            var hareketler = _context.StokHareketleri
                .Include(x => x.Ilac)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(hareketler);
        }

        // Yeni hareket sayfası
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Ilaclar = _context.Ilaclar.ToList();
            return View();
        }

        // Stok hareketini kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StokHareketi hareket)
        {
            var ilac = _context.Ilaclar.Find(hareket.IlacId);

            if (ilac == null)
            {
                ModelState.AddModelError("IlacId", "Seçilen ilaç bulunamadı.");
            }
            else if (hareket.HareketTuru == "Çıkış" &&
                     ilac.StokMiktari < hareket.Miktar)
            {
                ModelState.AddModelError("Miktar",
                    "Stokta yeterli miktarda ilaç bulunmuyor.");
            }
            else if (hareket.HareketTuru != "Giriş" &&
                     hareket.HareketTuru != "Çıkış")
            {
                ModelState.AddModelError("HareketTuru",
                    "Geçerli bir hareket türü seçiniz.");
            }

            if (ModelState.IsValid)
            {
                if (hareket.HareketTuru == "Giriş")
                {
                    ilac!.StokMiktari += hareket.Miktar;
                }
                else
                {
                    ilac!.StokMiktari -= hareket.Miktar;
                }

                _context.StokHareketleri.Add(hareket);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Ilaclar = _context.Ilaclar.ToList();
            return View(hareket);
        }
    }
}
