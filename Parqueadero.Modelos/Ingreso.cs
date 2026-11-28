using System.ComponentModel.DataAnnotations.Schema;

namespace Parqueadero.Modelos
{
    public class Ingreso
    {
        private DateTime _fechaEntrada;
        private DateTime? _fechaSalida;
        private int _tarifaHora;
        private int _vehiculoId;

        public int Id { get; set; }

        public DateTime FechaEntrada
        {
            get => _fechaEntrada;
            set
            {
                if (value == default)
                    throw new ArgumentException("La fecha de entrada no es válida.");

                _fechaEntrada = value;
            }
        }

        public DateTime? FechaSalida
        {
            get => _fechaSalida;
            set
            {
                if (value.HasValue && _fechaEntrada != default && value.Value < _fechaEntrada)
                    throw new ArgumentException("La fecha de salida no puede ser anterior a la fecha de entrada.");

                _fechaSalida = value;
            }
        }

        public int TarifaHora
        {
            get => _tarifaHora;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("La tarifa por hora debe ser un valor mayor que cero.");

                _tarifaHora = value;
            }
        }

        public int VehiculoId
        {
            get => _vehiculoId;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Debe seleccionar un vehículo válido.");

                _vehiculoId = value;
            }
        }

        // Propiedad de navegación hacia Vehiculo
        public Vehiculo? Vehiculo { get; set; }

        [NotMapped]
        public bool EstaActivo => !FechaSalida.HasValue;

        [NotMapped]
        public int HorasCobradas
        {
            get
            {
                if (!FechaSalida.HasValue)
                    return 0;

                double horas = (FechaSalida.Value - FechaEntrada).TotalHours;
                return Math.Max(1, (int)Math.Ceiling(horas));
            }
        }

        [NotMapped]
        public int TotalPagar => EstaActivo ? 0 : HorasCobradas * TarifaHora;

        [NotMapped]
        public string PlacaVehiculo => Vehiculo?.Placa ?? $"ID #{VehiculoId}";

        [NotMapped]
        public string TipoVehiculo => Vehiculo?.Tipo ?? "N/A";

        [NotMapped]
        public string PropietarioVehiculo => Vehiculo?.Propietario ?? "N/A";

        [NotMapped]
        public string Estado => EstaActivo ? "En parqueadero" : "Finalizado";

        public Ingreso()
        {
        }

        public Ingreso(int vehiculoId, int tarifaHora, DateTime fechaEntrada)
        {
            VehiculoId = vehiculoId;
            TarifaHora = tarifaHora;
            FechaEntrada = fechaEntrada;
        }
    }
}
