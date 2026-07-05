using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using companyprofile.Data;
using companyprofile.Models;

namespace companyprofile.Controllers
{
    public class TrackingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrackingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ArmadaId = new SelectList(_context.Armadas, "Id", "NomorPolisi");

            var data = await _context.TrackingArmadas
                .Include(t => t.Armada)
                .OrderByDescending(t => t.WaktuUpdate)
                .ToListAsync();

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrackingArmada tracking)
        {
            if (ModelState.IsValid)
            {
                tracking.WaktuUpdate = DateTime.Now;
                _context.TrackingArmadas.Add(tracking);

                var armada = await _context.Armadas.FindAsync(tracking.ArmadaId);
                if (armada != null)
                {
                    armada.LokasiTerakhir = tracking.Lokasi;
                    armada.StatusArmada = "Aktif";
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
