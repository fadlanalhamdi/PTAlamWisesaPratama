using companyprofile.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace companyprofile.Controllers
{
    public class PesanPelangganController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PesanPelangganController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string status)
        {
            var pesan = _context.PesanPelanggans.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                pesan = pesan.Where(p =>
                    p.Nama.Contains(searchString) ||
                    p.Email.Contains(searchString) ||
                    p.Pesan.Contains(searchString)
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                pesan = pesan.Where(p => p.Status == status);
            }

            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.BelumDibaca = await _context.PesanPelanggans.CountAsync(p => p.Status == "Belum Dibaca");

            return View(await pesan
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