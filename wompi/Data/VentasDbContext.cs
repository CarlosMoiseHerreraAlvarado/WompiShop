using System;
using System.Data.Entity;
using wompi.Models;

namespace wompi.Data
{
    public class VentasDbContext : DbContext
    {
        // Constructor que pasa el nombre de la cadena de conexión del Web.config
        public VentasDbContext() : base("name=SupabaseConnection")
        {
            // Deshabilitar la inicialización y migriaciones autom�ticas de base de datos
            // dado que el esquema ya esta� gestaionado externamente en Supabase (PostgreSQL)
            Database.SetInitializer<VentasDbContext>(null);
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<VentaDetalle> VentaDetalles { get; set; }
        public DbSet<DatosFiscal> DatosFiscales { get; set; }
        public DbSet<FacturaElectronica> FacturasElectronicas { get; set; }
        public DbSet<AuditoriaAcceso> LogsAuditoria { get; set; }
        public DbSet<Campania> Campanias { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configuriar el esquema por defecto si fuera necesario
            modelBuilder.HasDefaultSchema("public");

            // Configuriar llaves compuestas o relaciones Fluent API adicionales si fuera necesario
            
            // Relación 1:N entre Venta y DatosFiscal (Mapeado como colección para soportar PK/FK separados)
            modelBuilder.Entity<DatosFiscal>()
                .HasRequired(df => df.Venta)
                .WithMany(v => v.DatosFiscales)
                .HasForeignKey(df => df.VentaId);

            // Relación 1:N entre Venta y FacturaElectronica
            modelBuilder.Entity<FacturaElectronica>()
                .HasRequired(fe => fe.Venta)
                .WithMany(v => v.FacturasElectronicas)
                .HasForeignKey(fe => fe.VentaId);

            base.OnModelCreating(modelBuilder);
        }
    }
}



