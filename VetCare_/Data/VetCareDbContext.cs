
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetCare.Models;

namespace VetCare.Data
{
    public class VetCareDbContext : IdentityDbContext
    {
        public VetCareDbContext(DbContextOptions<VetCareDbContext> options)
            : base(options)
        {
        }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Muayene> Muayeneler { get; set; }
        public DbSet<Asi> Asilar { get; set; }
        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<StokHareketi> StokHareketleri { get; set; }
        public DbSet<PetKiloKaydi> PetKiloKayitlari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ilac>()
                .Property(x => x.BirimFiyat)
                .HasPrecision(18, 2);
        }
    }
}
