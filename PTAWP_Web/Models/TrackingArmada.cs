using System.ComponentModel.DataAnnotations;

namespace PTAWP_Web.Models
{
    public class TrackingArmada
    {
        public int Id { get; set; }

        [Required]
        public int ArmadaId { get; set; }

        public Armada? Armada { get; set; }

        [Required]
        public string Lokasi { get; set; }

        public string StatusPengiriman { get; set; }

        public DateTime WaktuUpdate { get; set; } = DateTime.Now;
    }
}
