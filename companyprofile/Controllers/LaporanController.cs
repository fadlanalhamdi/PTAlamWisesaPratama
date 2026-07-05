using companyprofile.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace companyprofile.Controllers
{
    public class LaporanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LaporanController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? dari, DateTime? sampai, string searchString, string status)
        {
            var data = _context.Pengirimans
                .Include(p => p.Armada)
                .AsQueryable();

            if (dari.HasValue)
            {
                data = data.Where(p => p.TanggalPengiriman.Date >= dari.Value.Date);
            }

            if (sampai.HasValue)
            {
                data = data.Where(p => p.TanggalPengiriman.Date <= sampai.Value.Date);
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                data = data.Where(p =>
                    p.Tujuan.Contains(searchString) ||
                    p.Armada.NomorPolisi.Contains(searchString) ||
                    p.Armada.NamaDriver.Contains(searchString)
                );
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                data = data.Where(p => p.StatusPengiriman == status);
            }

            ViewBag.Dari = dari?.ToString("yyyy-MM-dd");
            ViewBag.Sampai = sampai?.ToString("yyyy-MM-dd");
            ViewBag.SearchString = searchString;
            ViewBag.Status = status;

            return View(await data
                .OrderByDescending(p => p.TanggalPengiriman)
                .ToListAsync());
        }
        public async Task<IActionResult> Print(DateTime? dari, DateTime? sampai)
        {
            var data = _context.Pengirimans
                .Include(p => p.Armada)
                .AsQueryable();

            if (dari.HasValue)
                data = data.Where(x => x.TanggalPengiriman.Date >= dari.Value.Date);

            if (sampai.HasValue)
                data = data.Where(x => x.TanggalPengiriman.Date <= sampai.Value.Date);

            ViewBag.TanggalCetak = DateTime.Now;

            return View(await data
                .OrderByDescending(x => x.TanggalPengiriman)
                .ToListAsync());
        }
    }
}