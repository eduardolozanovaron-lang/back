using Microsoft.EntityFrameworkCore;
using TestADRES.Domain.Entities;

namespace TestADRES.Infrastructure.Persistence
{
    public class TestDbContext : DbContext
    {
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options) { }

        public DbSet<Usuario> Users { get; set; }
        public DbSet<Suplidor> Suppliers { get; set; }
        public DbSet<Requiremento> Requirements { get; set; }
        public DbSet<RequirementEstado> RequirementStatuses { get; set; }
        public DbSet<RequirementoHistorico> HistoricalRequirements { get; set; }
        public DbSet<UnidadNegocio> BusinessUnits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Requiremento>()
                .HasOne(r => r.Supplier)
                .WithMany(s => s.Requirements)
                .HasForeignKey(r => r.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Requiremento>()
                .HasOne(r => r.RequirementStatus)
                .WithMany(rs => rs.Requirements)
                .HasForeignKey(r => r.RequirementStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Requiremento>()
                .HasOne(r => r.User)
                .WithMany(u => u.Requirements)
                .HasForeignKey(r => r.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
