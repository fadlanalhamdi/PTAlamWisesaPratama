using System.ComponentModel.DataAnnotations;

namespace PTAWP_Web.Models
{
    public class Laporan
    {
        public int Id { get; set; }

        [Required]
        public string JudulLaporan { get; set; }

        public string Keterangan { get; set; }

        public DateTime TanggalLaporan { get; set; } = DateTime.Now;
    }
}
