using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using VetCare.Data;
using VetCare.Models;
using Microsoft.AspNetCore.Authorization;

namespace VetCare.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class AsilarController : Controller
    {
        private readonly VetCareDbContext _context;

        public AsilarController(VetCareDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var asilar = _context.Asilar
                .Include(x => x.Pet)
                .ToList();

            return View(asilar);
        }

        public IActionResult Create()
        {
            ViewBag.Pets = _context.Pets.ToList();

            return View();
        }
        [HttpPost]
        public IActionResult Create(Asi asi)
        {
            if (ModelState.IsValid)
            {
                _context.Asilar.Add(asi);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(asi);
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var asi = _context.Asilar.Find(id);

            if (asi == null)
            {
                return NotFound();
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(asi);
        }

        [HttpPost]
        public IActionResult Edit(Asi asi)
        {
            if (ModelState.IsValid)
            {
                _context.Asilar.Update(asi);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Pets = _context.Pets.ToList();

            return View(asi);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var asi = _context.Asilar.Find(id);

            if (asi == null)
            {
                return NotFound();
            }

            _context.Asilar.Remove(asi);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }




    }
}
