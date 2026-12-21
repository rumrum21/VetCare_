
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using VetCare.Data;
using VetCare.Models;
using VetCare.ViewModels;
using Microsoft.AspNetCore.Authorization;
namespace VetCare.Controllers
{
    public class HomeController : Controller
    {
        private readonly VetCareDbContext _context;

        public HomeController(VetCareDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel();

            // Hayvan sahibi ve hayvan sayıları
            model.ToplamHayvanSahibi = _context.Owners.Count();
            model.ToplamHayvan = _context.Pets.Count();

            // Bugünkü muayene sayısı
            model.BugunkuMuayeneSayisi = _context.Muayeneler
                .Count(x => x.MuayeneTarihi.Date == DateTime.Today);

            // Yaklaşan aşılar
            model.YaklasanAsilar = _context.Asilar
                .Include(x => x.Pet)
                .Where(x => x.SonrakiAsiTarihi.HasValue &&
                            x.SonrakiAsiTarihi.Value >= DateTime.Today)
                .OrderBy(x => x.SonrakiAsiTarihi)
                .Take(5)
                .ToList();

            model.YaklasanAsiSayisi = model.YaklasanAsilar.Count;

            // Son muayeneler
            model.SonMuayeneler = _context.Muayeneler
                .Include(x => x.Pet)
                .ThenInclude(x => x!.Owner)
                .OrderByDescending(x => x.MuayeneTarihi)
                .ThenByDescending(x => x.MuayeneSaati)
                .Take(5)
                .ToList();

            // Kritik stoktaki ilaçlar
            model.KritikStoktakiIlaclar = _context.Ilaclar
                .Where(x => x.StokMiktari <= x.KritikStokSeviyesi)
                .ToList();

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
