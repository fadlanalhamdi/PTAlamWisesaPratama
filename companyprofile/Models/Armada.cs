using System.ComponentModel.DataAnnotations;

namespace companyprofile.Models
{
    public class Armada
    {
        public int Id { get; set; }

        [Required]
        public string NomorPolisi { get; set; }

        [Required]
        public string JenisKendaraan { get; set; }

        [Required]
        public string NamaDriver { get; set; }

        public string StatusArmada { get; set; }

        public string LokasiTerakhir { get; set; }

        public ICollection<TrackingArmada>? TrackingArmadas { get; set; }
        public ICollection<Pengiriman>? Pengirimans { get; set; }
    }
}
