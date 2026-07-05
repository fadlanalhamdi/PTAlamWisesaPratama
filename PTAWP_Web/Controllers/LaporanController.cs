using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PTAWP_Web.Data;

namespace PTAWP_Web.Controllers
{
    public class LaporanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LaporanController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? dari, DateTime? sampai)
        {
            var data = _context.Pengirimans
                .Include(p => p.Armada)
                .AsQueryable();

            if (dari != null && sampai != null)
            {
                data = data.Where(p => p.TanggalPengiriman >= dari && p.TanggalPengiriman <= sampai);
            }

            return View(await data.ToListAsync());
        }
    }
}
