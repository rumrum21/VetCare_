using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class MuayenelerController : Controller
    {
        private readonly VetCareDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MuayenelerController(VetCareDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var muayeneler = await _context.Muayeneler
                .Include(m => m.Pet)
                .ThenInclude(p => p!.Owner)
                .OrderByDescending(m => m.MuayeneTarihi)
                .ThenByDescending(m => m.MuayeneSaati)
                .ToListAsync();

            await LoadVeterinerler();
            return View(muayeneler);
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Muayene muayene)
        {
            await RandevuKontrol(muayene);

            if (ModelState.IsValid)
            {
                _context.Muayeneler.Add(muayene);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadLists();
            return View(muayene);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var muayene = await _context.Muayeneler.FindAsync(id);

            if (muayene == null)
                return NotFound();

            await LoadLists();
            return View(muayene);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Muayene muayene)
        {
            if (id != muayene.Id)
                return NotFound();

            await RandevuKontrol(muayene);

            if (ModelState.IsValid)
            {
                var mevcut = await _context.Muayeneler.FindAsync(id);

                if (mevcut == null)
                    return NotFound();

                mevcut.PetId = muayene.PetId;
                mevcut.VeterinerId = muayene.VeterinerId;
                mevcut.MuayeneTarihi = muayene.MuayeneTarihi;
                mevcut.MuayeneSaati = muayene.MuayeneSaati;
                mevcut.YapilanIslem = muayene.YapilanIslem;
                mevcut.Durum = muayene.Durum;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadLists();
            return View(muayene);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var muayene = await _context.Muayeneler.FindAsync(id);

            if (muayene != null)
            {
                _context.Muayeneler.Remove(muayene);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Aynı veterinere çakışan randevu verilmesini engeller
        private async Task RandevuKontrol(Muayene muayene)
        {
            if (muayene.Durum == RandevuDurumu.Iptal)
                return;

            if (string.IsNullOrEmpty(muayene.VeterinerId))
            {
                if (muayene.Durum == RandevuDurumu.Bekliyor)
                    ModelState.AddModelError("VeterinerId", "Veteriner seçimi zorunludur.");
                return;
            }

            var gununRandevulari = await _context.Muayeneler
                .AsNoTracking()
                .Where(x => x.Id != muayene.Id &&
                            x.VeterinerId == muayene.VeterinerId &&
                            x.MuayeneTarihi == muayene.MuayeneTarihi &&
                            x.Durum != RandevuDurumu.Iptal)
                .ToListAsync();

            bool cakisiyor = gununRandevulari.Any(x =>
                Math.Abs((x.MuayeneSaati - muayene.MuayeneSaati).TotalMinutes) < 30);

            if (cakisiyor)
                ModelState.AddModelError("", "Bu veterinerin seçilen saatte başka bir randevusu var.");
        }

        private async Task LoadVeterinerler()
        {
            ViewBag.Veterinerler = await _userManager.GetUsersInRoleAsync("Veteriner");
        }

        private async Task LoadLists()
        {
            ViewBag.Pets = await _context.Pets.Include(p => p.Owner).ToListAsync();
            await LoadVeterinerler();
        }
    }
}