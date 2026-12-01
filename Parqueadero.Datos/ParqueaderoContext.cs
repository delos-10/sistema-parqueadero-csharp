using Microsoft.EntityFrameworkCore;
using Parqueadero.Modelos;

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

        public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
        public DbSet<Ingreso> Ingresos => Set<Ingreso>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={RutaBaseDatos}");
            }
        }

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

        public static void InicializarBaseDeDatos()
        {
            using var context = new ParqueaderoContext();
            context.Database.EnsureCreated();

            // Si existía un parqueadero.db vacío creado antes de activar los DbSet, lo recrea con las tablas
            try
            {
                _ = context.Vehiculos.Any();
                _ = context.Ingresos.Any();
            }
            catch
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }

            // Siembra automática de datos de ejemplo la primera vez que se abre la app
            if (!context.Vehiculos.Any())
            {
                var v1 = new Vehiculo { Placa = "CKM548", Tipo = "Carro", Propietario = "Juan De Los Rios" };
                var v2 = new Vehiculo { Placa = "DEM21K", Tipo = "Moto", Propietario = "Sofía Martínez" };
                var v3 = new Vehiculo { Placa = "JKL902", Tipo = "Carro", Propietario = "Carlos Pérez" };
                var v4 = new Vehiculo { Placa = "MNO45G", Tipo = "Moto", Propietario = "Laura Gómez" };

                context.Vehiculos.AddRange(v1, v2, v3, v4);
                context.SaveChanges();

                var ahora = DateTime.Now;
                context.Ingresos.AddRange(
                    new Ingreso(v1.Id, 4000, ahora.AddHours(-3)) { FechaSalida = ahora.AddHours(-1) },
                    new Ingreso(v2.Id, 2000, ahora.AddHours(-2)) { FechaSalida = ahora.AddMinutes(-30) },
                    new Ingreso(v3.Id, 4000, ahora.AddMinutes(-45)),
                    new Ingreso(v4.Id, 2000, ahora.AddMinutes(-20))
                );
                context.SaveChanges();
            }
        }
    }
}