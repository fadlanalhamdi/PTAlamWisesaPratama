using companyprofile.Data;
using companyprofile.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace companyprofile.Controllers
{
    public class ArmadaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ArmadaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string status)
        {
            var armadas = _context.Armadas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                armadas = armadas.Where(a =>
                    a.NomorPolisi.Contains(searchString) ||
                    a.JenisKendaraan.Contains(searchString) ||
                    a.NamaDriver.Contains(searchString) ||
                    a.LokasiTerakhir.Contains(searchString)
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                armadas = armadas.Where(a => a.StatusArmada == status);
            }

            ViewBag.SearchString = searchString;
            ViewBag.Status = status;

            return View(await armadas.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Armada armada)
        {
            if (ModelState.IsValid)
            {
                _context.Add(armada);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(armada);
        }

        public async Task<IActionResult> Details(int id)
        {
            var armada = await _context.Armadas.FirstOrDefaultAsync(a => a.Id == id);
            if (armada == null) return NotFound();
            return View(armada);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var armada = await _context.Armadas.FindAsync(id);
            if (armada == null) return NotFound();
            return View(armada);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Armada armada)
        {
            if (id != armada.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(armada);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(armada);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var armada = await _context.Armadas.FindAsync(id);
            if (armada == null) return NotFound();
            return View(armada);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var armada = await _context.Armadas.FindAsync(id);
            if (armada != null)
            {
                _context.Armadas.Remove(armada);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
