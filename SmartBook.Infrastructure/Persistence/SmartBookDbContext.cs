using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;
using SmartBook.Infrastructure.Security;
using SmartBook.Domain.Enums;

namespace SmartBook.Infrastructure.Persistence
{
    public class SmartBookDbContext : DbContext
    {
        public SmartBookDbContext(DbContextOptions<SmartBookDbContext> opts) : base(opts) { }


        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<Libro> Libros => Set<Libro>();
        public DbSet<Lote> Lotes => Set<Lote>();
        public DbSet<Ingreso> Ingresos => Set<Ingreso>();

        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<VentaItem> VentaItems => Set<VentaItem>();


        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.Entity<Cliente>().HasIndex(x => x.Identificacion).IsUnique();
            b.Entity<Cliente>().HasIndex(x => x.Email).IsUnique();
            b.Entity<Cliente>().HasIndex(x => x.Celular).IsUnique();


            b.Entity<Usuario>().HasIndex(x => x.Identificacion).IsUnique();
            b.Entity<Usuario>().HasIndex(x => x.Email).IsUnique();

            b.Entity<Usuario>()
                .Property(u => u.CreatedAt)
                .HasColumnType("datetime(6)");

            b.Entity<Usuario>()
                .Property(u => u.UpdatedAt)
                .HasColumnType("datetime(6)");

            b.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1,
                Identificacion = "999999999",
                Nombres = "Administrador CDI",
                Email = "admin@cecar.edu.co",
                PasswordHash = PasswordHasher.HashPassword("AdminCDI2024"),
                Rol = RolUsuario.Admin,
                Activo = true,
                CreatedAt = DateTime.UtcNow
            });


            b.Entity<Libro>()
                .HasIndex(x => new { x.Nombre, x.Nivel, x.Tipo, x.Edicion })
                .IsUnique();


            b.Entity<Lote>().HasIndex(x => x.Codigo).IsUnique();

            b.Entity<Lote>().Property(x => x.StockDisponible)
                .IsConcurrencyToken();


            b.Entity<Venta>()
    .HasMany(v => v.Items)
    .WithOne(i => i.Venta)
    .HasForeignKey(i => i.VentaId)
    .OnDelete(DeleteBehavior.Cascade);


           
        }


        
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is Usuario)
                .ToList();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Property("UpdatedAt").CurrentValue = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

    }
}
