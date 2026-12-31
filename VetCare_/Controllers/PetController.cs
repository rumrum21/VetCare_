
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using VetCare.Data;
using VetCare.Models;
using QRCoder;
using System.Net;
using System.Net.Sockets;
namespace VetCare.Controllers
{
    [Authorize]
    public class PetsController : Controller
    {
        private readonly VetCareDbContext _context;
        private readonly IConfiguration _config;

        public PetsController(VetCareDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Hayvanları listeleme: Sadece Admin ve Veteriner
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Index()
        {
            var pets = await _context.Pets
                .Include(x => x.Owner)
                .ToListAsync();

            return View(pets);
        }

        // Yeni hayvan ekleme sayfası
        [Authorize(Roles = "Admin,Veteriner")]
        public async Task<IActionResult> Create()
        {
            await LoadOwners();
            return View();
        }

        // Yeni hayvanı kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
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
        [Authorize(Roles = "Admin,Veteriner")]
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
        [Authorize(Roles = "Admin,Veteriner")]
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
        [Authorize(Roles = "Admin,Veteriner,HayvanSahibi")]
        public async Task<IActionResult> Details(int id)
        {
            var pet = await _context.Pets
                .Include(x => x.Owner)
              .Include(x => x.Muayeneler.Where(m => m.Durum == RandevuDurumu.Tamamlandi))
                .Include(x => x.Asilar)
                .Include(x => x.KiloKayitlari)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pet == null)
                return NotFound();

            if (!CanAccessPet(pet))
                return Forbid();

            return View("Details", pet);
        }

        // Hayvan silme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Veteriner")]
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
        [Authorize(Roles = "Admin,Veteriner,HayvanSahibi")]
        public async Task<IActionResult> QrCode(int id)
        {
            var pet = await _context.Pets
                .Include(x => x.Owner)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pet == null)
                return NotFound();

            if (!CanAccessPet(pet))
                return Forbid();

            if (pet.SaglikKarnesiToken == null)
            {
                pet.SaglikKarnesiToken = Guid.NewGuid();
                await _context.SaveChangesAsync();
            }

            string? adres = _config["QrAdresi"];

            if (string.IsNullOrWhiteSpace(adres))
            {
                // Bilgisayarın o anki ağ IP'sini bulur (paket göndermez)
                using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.Connect("8.8.8.8", 65530);
                var ip = ((IPEndPoint)socket.LocalEndPoint!).Address;
                adres = $"http://{ip}:5018";
            }

            string url = $"{adres}/Pets/SaglikKarnesi?token={pet.SaglikKarnesiToken}";

            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(
                url,
                QRCodeGenerator.ECCLevel.Q
            );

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
                .Include(x => x.Muayeneler.Where(m => m.Durum == RandevuDurumu.Tamamlandi))
                .Include(x => x.Asilar)
                .Include(x => x.KiloKayitlari)
                .FirstOrDefaultAsync(x => x.SaglikKarnesiToken == token);

            if (pet == null)
                return NotFound();

            return View("HealthCard", pet);
        }

        // Hayvan sahibinin sağlık karnesine yönlendirilmesi
        [Authorize(Roles = "Admin,Veteriner,HayvanSahibi")]
        public async Task<IActionResult> Karne(int id)
        {
            var pet = await _context.Pets
                .Include(x => x.Owner)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (pet == null)
                return NotFound();

            if (!CanAccessPet(pet))
                return Forbid();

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

        // Hayvan sahibinin yalnızca kendi hayvanına erişmesini kontrol eder
        private bool CanAccessPet(Pet pet)
        {
            if (!User.IsInRole("HayvanSahibi"))
                return true;

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return !string.IsNullOrEmpty(userId)
                && pet.Owner != null
                && pet.Owner.IdentityUserId == userId;
        }
    }
}
