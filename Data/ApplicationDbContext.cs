using Microsoft.EntityFrameworkCore;
using ClienteApi.Models;

namespace ClienteApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                
                entity.HasIndex(e => e.CorreoElectronico)
                      .IsUnique()
                      .HasDatabaseName("IX_Cliente_CorreoElectronico");

                entity.Property(e => e.Nombre)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.CorreoElectronico)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(e => e.Telefono)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(e => e.FechaCreacion)
                      .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
