using Parqueadero.Datos;
using Parqueadero.Modelos;

namespace Parqueadero.Servicios
{
    public class VehiculoServicio
    {
        private readonly VehiculoRepositorio _repositorio = new();

        public List<Vehiculo> ObtenerTodos() => _repositorio.ObtenerTodos();

        public List<Vehiculo> Buscar(string criterio) => _repositorio.Buscar(criterio);

        public Vehiculo? ObtenerPorId(int id) => _repositorio.ObtenerPorId(id);

        public Vehiculo Registrar(string placa, string tipo, string propietario)
        {
            var vehiculo = new Vehiculo(placa, tipo, propietario);

            var duplicado = _repositorio.ObtenerPorPlaca(vehiculo.Placa);
            if (duplicado is not null)
                throw new InvalidOperationException($"Ya existe un vehículo registrado con la placa {vehiculo.Placa}.");

            _repositorio.Agregar(vehiculo);
            return vehiculo;
        }

        public void Actualizar(int id, string placa, string tipo, string propietario)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del vehículo no es válido.");

            var vehiculo = new Vehiculo(placa, tipo, propietario)
            {
                Id = id
            };

            var duplicado = _repositorio.ObtenerPorPlaca(vehiculo.Placa);
            if (duplicado is not null && duplicado.Id != id)
                throw new InvalidOperationException($"Ya existe otro vehículo registrado con la placa {vehiculo.Placa}.");

            _repositorio.Actualizar(vehiculo);
        }

        public void Eliminar(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador del vehículo no es válido.");

            if (_repositorio.TieneIngresos(id))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar este vehículo porque tiene ingresos registrados en el historial.");
            }

            _repositorio.Eliminar(id);
        }
    }
}
