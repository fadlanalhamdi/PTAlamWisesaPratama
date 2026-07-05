using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTAWP_Web.Data;
using PTAWP_Web.Models;

namespace PTAWP_Web.Controllers
{
    public class ArmadaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ArmadaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Armadas.ToListAsync());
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
