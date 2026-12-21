
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;
using QRCoder;
using Microsoft.AspNetCore.Authorization;
namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Personel")]
    public class PetsController : Controller
    {
        private readonly VetCareDbContext _context;

        public PetsController(VetCareDbContext context)
        {
            _context = context;
        }

        // Hayvanları listeleme
        public async Task<IActionResult> Index()
        {
            var pets = await _context.Pets
                .Include(x => x.Owner)
                .ToListAsync();

            return View(pets);
        }

        // Yeni hayvan ekleme sayfası
        public async Task<IActionResult> Create()
        {
            await LoadOwners();
            return View();
        }

        // Yeni hayvanı kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet)
        {
            if (ModelState.IsValid)
            {
                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            await LoadOwners();
            return View(pet);
        }

        // Düzenleme sayfası
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null)
                return NotFound();

            await LoadOwners();
            return View(pet);
        }

        // Düzenlenen hayvanı kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pet updatedPet)
        {
            if (id != updatedPet.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var pet = await _context.Pets.FindAsync(id);

                if (pet == null)
                    return NotFound();

                pet.Name = updatedPet.Name;
                pet.Species = updatedPet.Species;
                pet.Breed = updatedPet.Breed;
                pet.Gender = updatedPet.Gender;
                pet.BirthDate = updatedPet.BirthDate;
                pet.MikrocipNo = updatedPet.MikrocipNo;
                pet.Kilo = updatedPet.Kilo;
                pet.Alerji = updatedPet.Alerji;
                pet.KronikHastalik = updatedPet.KronikHastalik;
                pet.OwnerId = updatedPet.OwnerId;

                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            await LoadOwners();
            return View(updatedPet);
        }

        // Hayvan detay sayfası
        public async Task<IActionResult> Details(int id)
        {
            var pet = await _context.Pets
                .Include(x => x.Owner)
                .Include(x => x.Muayeneler)
                .Include(x => x.Asilar)
                .Include(x => x.KiloKayitlari)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pet == null)
                return NotFound();

            return View("Details", pet);
        }

        // Hayvan silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null)
                return NotFound();

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Hayvan sahiplerini seçim listesine aktarma
        private async Task LoadOwners()
        {
            ViewBag.Owners = await _context.Owners.ToListAsync();
        }

        // QR kod görselini oluşturma

        public async Task<IActionResult> QrCode(int id)
        {
            var pet = await _context.Pets.FirstOrDefaultAsync(x => x.Id == id);

            if (pet == null)
                return NotFound();

            if (pet.SaglikKarnesiToken == null)
            {
                pet.SaglikKarnesiToken = Guid.NewGuid();
                await _context.SaveChangesAsync();
            }

            string url = $"http://10.36.80.193:5018/Pets/SaglikKarnesi?token={pet.SaglikKarnesiToken}";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);

            var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrBytes = qrCode.GetGraphic(20);

            return File(qrBytes, "image/png");
        }


        // QR kod okutulduğunda açılacak sağlık karnesi
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SaglikKarnesi(Guid token)
        {
            var pet = await _context.Pets
                .Include(x => x.Muayeneler)
                .Include(x => x.Asilar)
                .Include(x => x.KiloKayitlari)
                .FirstOrDefaultAsync(x => x.SaglikKarnesiToken == token);

            if (pet == null)
                return NotFound();

            return View("HealthCard", pet);
        }
        //detay karne hayvan sahibi
        public async Task<IActionResult> Karne(int id)
        {
            var pet = await _context.Pets.FindAsync(id);

            if (pet == null)
                return NotFound();

            if (pet.SaglikKarnesiToken == null)
            {
                pet.SaglikKarnesiToken = Guid.NewGuid();
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(
                nameof(SaglikKarnesi),
                new { token = pet.SaglikKarnesiToken }
            );
        }

    }
}
