using Microsoft.EntityFrameworkCore;
using companyprofile.Models;

namespace companyprofile.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Armada> Armadas { get; set; }
        public DbSet<TrackingArmada> TrackingArmadas { get; set; }
        public DbSet<Pengiriman> Pengirimans { get; set; }
        public DbSet<PesanPelanggan> PesanPelanggans { get; set; }
        public DbSet<Laporan> Laporans { get; set; }
    }
}
