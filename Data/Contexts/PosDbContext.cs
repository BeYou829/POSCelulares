using Microsoft.EntityFrameworkCore;
using POSCelulares.Entities;
using POSCelulares.Entities.Common;

namespace POSCelulares.Data.Contexts
{
    public class PosDbContext(DbContextOptions<PosDbContext> options)
        : DbContext(options)
    {
        //Entidades
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>()
                .HasMany(c => c.Productos)
                .WithOne(p => p.Categoria)
                .HasForeignKey(p => p.CategoriaId);

            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18,2);

            modelBuilder.Entity<DetalleVenta>()
                .Property(p => p.PrecioUnitario)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(p => p.Total)
                .HasPrecision(18, 2);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseAuditable).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property<bool>("IsActive")
                        .HasDefaultValue(true);
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
