using Microsoft.AspNetCore.Mvc;

namespace PTAWP_Web.Controllers // Sesuaikan dengan nama project Anda
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        // Fungsi untuk menampilkan halaman form login pertama kali
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        // Fungsi untuk memproses data ketika tombol "Masuk ke Sistem" ditekan
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Validasi awal untuk memastikan input tidak kosong (Skenario Alternatif)
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Username dan Password wajib diisi!";
                return View();
            }

            // AKSI SEMENTARA (Tanpa Database):
            // Kita buat dummy akun untuk uji coba fungsionalitas form login
            if (username == "admin" && password == "admin123")
            {
                // Skenario Normal: Jika cocok, dialihkan ke halaman utama Company Profile
                // (Nantinya jika DB sudah siap, ini akan dialihkan ke Dashboard Admin)
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Skenario Alternatif: Jika username atau password salah, tampilkan pesan error
                ViewBag.ErrorMessage = "Username atau password salah!";
                return View();
            }
        }
    }
}