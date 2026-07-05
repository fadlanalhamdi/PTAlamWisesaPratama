using System.ComponentModel.DataAnnotations;

namespace companyprofile.Models
{
    public class PesanPelanggan
    {
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Pesan { get; set; }

        public DateTime TanggalKirim { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Belum Dibaca";
    }
}
