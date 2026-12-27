
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using VetCare.Data;
using VetCare.Models;
using VetCare.ViewModels;

namespace VetCare.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly VetCareDbContext _context;

        public HomeController(VetCareDbContext context)
        {
            _context = context;
        }

        // Kullanıcının rolüne göre doğru anasayfayı aç
        public IActionResult Index()
        {
            if (User.IsInRole("Admin"))
                return View(GetDashboardModel());

            if (User.IsInRole("Veteriner"))
                return RedirectToAction(nameof(Veteriner));

            if (User.IsInRole("HayvanSahibi"))
                return RedirectToAction(nameof(HayvanSahibi));

            return Forbid();
        }

        // Admin ve veteriner dashboard verileri
        private DashboardViewModel GetDashboardModel()
        {
            var model = new DashboardViewModel();

            model.ToplamHayvanSahibi = _context.Owners.Count();
            model.ToplamHayvan = _context.Pets.Count();

            model.BugunkuMuayeneSayisi = _context.Muayeneler
                .Count(x => x.MuayeneTarihi.Date == DateTime.Today);

            model.YaklasanAsilar = _context.Asilar
                .Include(x => x.Pet)
                .Where(x => x.SonrakiAsiTarihi.HasValue &&
                            x.SonrakiAsiTarihi.Value >= DateTime.Today)
                .OrderBy(x => x.SonrakiAsiTarihi)
                .Take(5)
                .ToList();

            model.YaklasanAsiSayisi = model.YaklasanAsilar.Count;

            model.SonMuayeneler = _context.Muayeneler
                .Include(x => x.Pet)
                .ThenInclude(x => x!.Owner)
                .Where(x => x.Durum == RandevuDurumu.Tamamlandi)
                .OrderByDescending(x => x.MuayeneTarihi)
                .ThenByDescending(x => x.MuayeneSaati)
                .Take(5)
                .ToList();

            model.KritikStoktakiIlaclar = _context.Ilaclar
                .Where(x => x.StokMiktari <= x.KritikStokSeviyesi)
                .ToList();

            return model;
        }

        // Veteriner anasayfası
        [Authorize(Roles = "Admin,Veteriner")]
        public IActionResult Veteriner()
        {
            var model = GetDashboardModel();
            return View(model);
        }

        // Hayvan sahibi anasayfası
        [Authorize(Roles = "HayvanSahibi")]
        public IActionResult HayvanSahibi()
        {
            var userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Forbid();

            var hayvanlar = _context.Pets
                .Include(x => x.Owner)
               .Include(x => x.Muayeneler.Where(m => m.Durum == RandevuDurumu.Tamamlandi))
                .Include(x => x.Asilar)
                .Include(x => x.KiloKayitlari)
                .Where(x => x.Owner != null &&
                            x.Owner.IdentityUserId == userId)
                .OrderBy(x => x.Name)
                .ToList();

            return View(hayvanlar);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
