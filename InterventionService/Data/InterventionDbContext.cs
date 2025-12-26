using InterventionService.Models;
using Microsoft.EntityFrameworkCore;

namespace InterventionService.Data
{
    public class InterventionDbContext : DbContext
    {
        public InterventionDbContext(DbContextOptions<InterventionDbContext> options)
            : base(options) { }

        public DbSet<Intervention> Interventions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Intervention>(entity =>
            {
                entity.Property(e => e.PrixPieces)
                      .HasPrecision(18, 2);

                entity.Property(e => e.MainOeuvre)
                      .HasPrecision(18, 2);

                entity.Property(e => e.MontantFacture)
                      .HasPrecision(18, 2);
            });
        }
    }
}
