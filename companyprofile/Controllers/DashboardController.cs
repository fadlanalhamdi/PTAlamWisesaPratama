using Microsoft.AspNetCore.Mvc;
using companyprofile.Data;

namespace companyprofile.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalArmada = _context.Armadas.Count();
            ViewBag.ArmadaAktif = _context.Armadas.Count(a => a.StatusArmada == "Aktif");
            ViewBag.TotalPengiriman = _context.Pengirimans.Count();
            ViewBag.PesanMasuk = _context.PesanPelanggans.Count();

            return View();
        }
    }
}
