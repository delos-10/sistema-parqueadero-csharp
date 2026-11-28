using Microsoft.EntityFrameworkCore;
using Parqueadero.Modelos;

namespace Parqueadero.Datos
{
    public class VehiculoRepositorio : IRepositorio<Vehiculo>
    {
        public List<Vehiculo> ObtenerTodos()
        {
            using var context = new ParqueaderoContext();
            return context.Vehiculos
                .AsNoTracking()
                .OrderBy(v => v.Placa)
                .ToList();
        }

        public Vehiculo? ObtenerPorId(int id)
        {
            using var context = new ParqueaderoContext();
            return context.Vehiculos
                .AsNoTracking()
                .FirstOrDefault(v => v.Id == id);
        }

        public Vehiculo? ObtenerPorPlaca(string placa)
        {
            string placaNormalizada = placa.Trim().ToUpperInvariant();
            using var context = new ParqueaderoContext();
            return context.Vehiculos
                .AsNoTracking()
                .FirstOrDefault(v => v.Placa == placaNormalizada);
        }

        public List<Vehiculo> Buscar(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
                return ObtenerTodos();

            string filtro = criterio.Trim();
            using var context = new ParqueaderoContext();
            return context.Vehiculos
                .AsNoTracking()
                .ToList()
                .Where(v =>
                    v.Placa.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    v.Tipo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    v.Propietario.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .OrderBy(v => v.Placa)
                .ToList();
        }

        public bool TieneIngresos(int vehiculoId)
        {
            using var context = new ParqueaderoContext();
            return context.Ingresos.Any(i => i.VehiculoId == vehiculoId);
        }

        public void Agregar(Vehiculo entidad)
        {
            using var context = new ParqueaderoContext();
            context.Vehiculos.Add(entidad);
            context.SaveChanges();
        }

        public void Actualizar(Vehiculo entidad)
        {
            using var context = new ParqueaderoContext();
            var existente = context.Vehiculos.FirstOrDefault(v => v.Id == entidad.Id);
            if (existente is null)
                throw new InvalidOperationException("No se encontró el vehículo que intenta modificar.");

            existente.Placa = entidad.Placa;
            existente.Tipo = entidad.Tipo;
            existente.Propietario = entidad.Propietario;
            context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var context = new ParqueaderoContext();
            var existente = context.Vehiculos.FirstOrDefault(v => v.Id == id);
            if (existente is null)
                throw new InvalidOperationException("No se encontró el vehículo que intenta eliminar.");

            context.Vehiculos.Remove(existente);
            context.SaveChanges();
        }
    }
}
