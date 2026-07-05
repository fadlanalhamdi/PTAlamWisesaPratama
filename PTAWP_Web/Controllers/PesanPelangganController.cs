using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTAWP_Web.Data;

namespace PTAWP_Web.Controllers
{
    public class PesanPelangganController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PesanPelangganController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.PesanPelanggans
                .OrderByDescending(p => p.TanggalKirim)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var pesan = await _context.PesanPelanggans.FindAsync(id);
            if (pesan == null) return NotFound();

            pesan.Status = "Sudah Dibaca";
            await _context.SaveChangesAsync();

            return View(pesan);
        }
    }
}
