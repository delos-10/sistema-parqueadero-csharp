using Microsoft.EntityFrameworkCore;
// PASO 2 (Juan): Descomenta la siguiente línea cuando Sebastián suba Vehiculo.cs e Ingreso.cs
// using Parqueadero.Modelos;

namespace Parqueadero.Datos
{
    public class ParqueaderoContext : DbContext
    {
        public static string RutaBaseDatos =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "parqueadero.db");

        public ParqueaderoContext()
        {
        }

        public ParqueaderoContext(DbContextOptions<ParqueaderoContext> options)
            : base(options)
        {
        }

        /* =====================================================================
         * PASO 2 (Juan): Descomenta estos DbSet cuando Sebastián suba
         * Vehiculo.cs e Ingreso.cs en Parqueadero.Modelos
         * =====================================================================
        public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
        public DbSet<Ingreso> Ingresos => Set<Ingreso>();
         * ===================================================================== */

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={RutaBaseDatos}");
            }
        }

        /* =====================================================================
         * PASO 2 (Juan): Descomenta OnModelCreating cuando Sebastián suba
         * los modelos para activar la relación 1:N (Vehiculo -> Ingreso)
         * =====================================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehiculo>(entity =>
            {
                entity.HasKey(v => v.Id);
                entity.Property(v => v.Placa).IsRequired().HasMaxLength(15);
                entity.HasIndex(v => v.Placa).IsUnique();
                entity.Property(v => v.Tipo).IsRequired().HasMaxLength(20);
                entity.Property(v => v.Propietario).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Ingreso>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.FechaEntrada).IsRequired();
                entity.Property(i => i.FechaSalida).IsRequired(false);
                entity.Property(i => i.TarifaHora).IsRequired();

                entity.HasOne(i => i.Vehiculo)
                      .WithMany(v => v.Ingresos)
                      .HasForeignKey(i => i.VehiculoId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
         * ===================================================================== */

        public static void InicializarBaseDeDatos()
        {
            using var context = new ParqueaderoContext();
            context.Database.EnsureCreated();
        }
    }
}
