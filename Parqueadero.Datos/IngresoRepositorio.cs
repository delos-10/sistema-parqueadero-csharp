using Microsoft.EntityFrameworkCore;
using Parqueadero.Modelos;

namespace Parqueadero.Datos
{
    public class IngresoRepositorio : IRepositorio<Ingreso>
    {
        public List<Ingreso> ObtenerTodos()
        {
            using var context = new ParqueaderoContext();
            return context.Ingresos
                .Include(i => i.Vehiculo)
                .AsNoTracking()
                .OrderByDescending(i => i.FechaEntrada)
                .ToList();
        }

        public Ingreso? ObtenerPorId(int id)
        {
            using var context = new ParqueaderoContext();
            return context.Ingresos
                .Include(i => i.Vehiculo)
                .AsNoTracking()
                .FirstOrDefault(i => i.Id == id);
        }

        public List<Ingreso> ObtenerActivos()
        {
            using var context = new ParqueaderoContext();
            return context.Ingresos
                .Include(i => i.Vehiculo)
                .AsNoTracking()
                .Where(i => i.FechaSalida == null)
                .OrderByDescending(i => i.FechaEntrada)
                .ToList();
        }

        public bool TieneIngresoActivo(int vehiculoId)
        {
            using var context = new ParqueaderoContext();
            return context.Ingresos.Any(i => i.VehiculoId == vehiculoId && i.FechaSalida == null);
        }

        public void Agregar(Ingreso entidad)
        {
            using var context = new ParqueaderoContext();
            entidad.Vehiculo = null;
            context.Ingresos.Add(entidad);
            context.SaveChanges();
        }

        public void Actualizar(Ingreso entidad)
        {
            using var context = new ParqueaderoContext();
            var existente = context.Ingresos.FirstOrDefault(i => i.Id == entidad.Id);
            if (existente is null)
                throw new InvalidOperationException("No se encontró el registro de ingreso.");

            existente.FechaEntrada = entidad.FechaEntrada;
            existente.FechaSalida = entidad.FechaSalida;
            existente.TarifaHora = entidad.TarifaHora;
            existente.VehiculoId = entidad.VehiculoId;
            context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var context = new ParqueaderoContext();
            var existente = context.Ingresos.FirstOrDefault(i => i.Id == id);
            if (existente is null)
                throw new InvalidOperationException("No se encontró el ingreso que intenta eliminar.");

            context.Ingresos.Remove(existente);
            context.SaveChanges();
        }
    }
}
