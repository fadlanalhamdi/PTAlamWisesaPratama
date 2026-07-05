using System.ComponentModel.DataAnnotations;

namespace PTAWP_Web.Models
{
    public class Pengiriman
    {
        public int Id { get; set; }

        [Required]
        public int ArmadaId { get; set; }

        public Armada? Armada { get; set; }

        [Required]
        public string Tujuan { get; set; }

        public string StatusPengiriman { get; set; }

        public DateTime TanggalPengiriman { get; set; } = DateTime.Now;

    }
}
