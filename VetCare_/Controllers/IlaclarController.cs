
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;
using VetCare.Models;
using Microsoft.AspNetCore.Authorization;
namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class IlaclarController : Controller
    {
        private readonly VetCareDbContext _context;

        public IlaclarController(VetCareDbContext context)
        {
            _context = context;
        }

        // İlaçları listeleme
        public IActionResult Index()
        {
            List<Ilac> ilaclar = _context.Ilaclar.ToList();
            return View(ilaclar);
        }

        // Yeni ilaç ekleme sayfası
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Yeni ilacı kaydetme
        [HttpPost]
        public IActionResult Create(Ilac ilac)
        {
            if (ModelState.IsValid)
            {
                _context.Ilaclar.Add(ilac);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(ilac);
        }

        // İlaç düzenleme sayfası
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var ilac = _context.Ilaclar.Find(id);

            if (ilac == null)
                return NotFound();

            return View(ilac);
        }

        // Düzenlenen ilacı kaydetme
        [HttpPost]
        public IActionResult Edit(Ilac ilac)
        {
            if (ModelState.IsValid)
            {
                _context.Ilaclar.Update(ilac);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(ilac);
        }

        // İlaç silme
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var ilac = _context.Ilaclar.Find(id);

            if (ilac == null)
                return NotFound();

            _context.Ilaclar.Remove(ilac);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
