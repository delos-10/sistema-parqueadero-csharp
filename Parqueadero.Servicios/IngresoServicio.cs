using Parqueadero.Datos;
using Parqueadero.Modelos;

namespace Parqueadero.Servicios
{
    public class ResultadoSalida
    {
        public int IngresoId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Propietario { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int TarifaHora { get; set; }
        public int HorasCobradas { get; set; }
        public int TotalPagar { get; set; }
    }

    public class IngresoServicio
    {
        public const int TarifaCarroPorDefecto = 4000;
        public const int TarifaMotoPorDefecto = 2000;

        private readonly IngresoRepositorio _ingresoRepositorio = new();
        private readonly VehiculoRepositorio _vehiculoRepositorio = new();

        public List<Ingreso> ObtenerTodos() => _ingresoRepositorio.ObtenerTodos();

        public List<Ingreso> ObtenerActivos() => _ingresoRepositorio.ObtenerActivos();

        public int ObtenerTarifaSugerida(string? tipoVehiculo)
        {
            if (string.Equals(tipoVehiculo, "Moto", StringComparison.OrdinalIgnoreCase))
                return TarifaMotoPorDefecto;

            return TarifaCarroPorDefecto;
        }

        public Ingreso RegistrarEntrada(int vehiculoId, int tarifaHora)
        {
            if (vehiculoId <= 0)
                throw new ArgumentException("Debe seleccionar un vehículo registrado.");

            var vehiculo = _vehiculoRepositorio.ObtenerPorId(vehiculoId);
            if (vehiculo is null)
                throw new InvalidOperationException("El vehículo seleccionado ya no existe en la base de datos.");

            if (_ingresoRepositorio.TieneIngresoActivo(vehiculoId))
                throw new InvalidOperationException($"El vehículo {vehiculo.Placa} ya se encuentra dentro del parqueadero.");

            if (tarifaHora <= 0)
                throw new ArgumentException("La tarifa por hora debe ser un número entero mayor que cero.");

            var ingreso = new Ingreso(vehiculoId, tarifaHora, DateTime.Now);
            _ingresoRepositorio.Agregar(ingreso);
            ingreso.Vehiculo = vehiculo;
            return ingreso;
        }

        public ResultadoSalida RegistrarSalida(int ingresoId)
        {
            if (ingresoId <= 0)
                throw new ArgumentException("Seleccione un ingreso válido.");

            var ingreso = _ingresoRepositorio.ObtenerPorId(ingresoId);
            if (ingreso is null)
                throw new InvalidOperationException("No se encontró el ingreso seleccionado.");

            if (!ingreso.EstaActivo)
                throw new InvalidOperationException("Este ingreso ya tiene una salida registrada.");

            DateTime fechaSalida = DateTime.Now;
            if (fechaSalida < ingreso.FechaEntrada)
                fechaSalida = ingreso.FechaEntrada;

            ingreso.FechaSalida = fechaSalida;
            _ingresoRepositorio.Actualizar(ingreso);

            int horas = CalcularHorasCobradas(ingreso.FechaEntrada, fechaSalida);
            int total = CalcularTotalPagar(ingreso.FechaEntrada, fechaSalida, ingreso.TarifaHora);

            return new ResultadoSalida
            {
                IngresoId = ingreso.Id,
                Placa = ingreso.PlacaVehiculo,
                Tipo = ingreso.TipoVehiculo,
                Propietario = ingreso.PropietarioVehiculo,
                FechaEntrada = ingreso.FechaEntrada,
                FechaSalida = fechaSalida,
                TarifaHora = ingreso.TarifaHora,
                HorasCobradas = horas,
                TotalPagar = total
            };
        }

        public void Eliminar(int ingresoId)
        {
            if (ingresoId <= 0)
                throw new ArgumentException("Seleccione un ingreso válido para eliminar.");

            _ingresoRepositorio.Eliminar(ingresoId);
        }

        public int CalcularHorasCobradas(DateTime fechaEntrada, DateTime fechaSalida)
        {
            if (fechaSalida < fechaEntrada)
                throw new ArgumentException("La fecha de salida no puede ser anterior a la entrada.");

            double horas = (fechaSalida - fechaEntrada).TotalHours;
            return Math.Max(1, (int)Math.Ceiling(horas));
        }

        public int CalcularTotalPagar(DateTime fechaEntrada, DateTime fechaSalida, int tarifaHora)
        {
            if (tarifaHora <= 0)
                throw new ArgumentException("La tarifa por hora debe ser mayor que cero.");

            return CalcularHorasCobradas(fechaEntrada, fechaSalida) * tarifaHora;
        }
    }
}
