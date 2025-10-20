using Microsoft.EntityFrameworkCore;
using API_CONEXION_PAYPAD.Models;

namespace API_CONEXION_PAYPAD.Data
{
    public class PAYPADContext : DbContext
    {
        public PAYPADContext(DbContextOptions<PAYPADContext> options) : base(options)
        {
        }

        public DbSet<PAYPADGroup> Grupos { get; set; }
        public DbSet<PAYPADConnection> Conexiones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PAYPADGroup>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreGrupo).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
            
            modelBuilder.Entity<PAYPADConnection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreMaquina).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TeamViewerId).HasMaxLength(50);
                entity.Property(e => e.TeamViewerPassword).HasMaxLength(50);
                entity.Property(e => e.AnyDeskId).HasMaxLength(50);
                entity.Property(e => e.AnyDeskPassword).HasMaxLength(50);
                entity.Property(e => e.RustDeskId).HasMaxLength(50);
                entity.Property(e => e.RustDeskPassword).HasMaxLength(50);
                entity.Property(e => e.IP).HasMaxLength(20);
                entity.Property(e => e.ClaveEscritorioRemoto).HasMaxLength(100);
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                entity.HasOne(d => d.Grupo)
                    .WithMany(p => p.Conexiones)
                    .HasForeignKey(d => d.GrupoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}