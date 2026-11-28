using System.ComponentModel.DataAnnotations.Schema;

namespace Parqueadero.Modelos
{
    public class Vehiculo
    {
        private string _placa = string.Empty;
        private string _tipo = string.Empty;
        private string _propietario = string.Empty;

        public int Id { get; set; }

        public string Placa
        {
            get => _placa;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La placa es obligatoria.");

                string limpia = value.Trim().ToUpperInvariant();
                if (limpia.Length < 5 || limpia.Length > 10)
                    throw new ArgumentException("La placa debe tener entre 5 y 10 caracteres.");

                _placa = limpia;
            }
        }

        public string Tipo
        {
            get => _tipo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El tipo de vehículo es obligatorio.");

                string limpio = value.Trim();
                if (!limpio.Equals("Carro", StringComparison.OrdinalIgnoreCase) &&
                    !limpio.Equals("Moto", StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("El tipo de vehículo debe ser 'Carro' o 'Moto'.");
                }

                _tipo = limpio.Equals("Carro", StringComparison.OrdinalIgnoreCase) ? "Carro" : "Moto";
            }
        }

        public string Propietario
        {
            get => _propietario;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del propietario es obligatorio.");

                string limpio = value.Trim();
                if (limpio.Length < 3 || limpio.Length > 100)
                    throw new ArgumentException("El propietario debe tener entre 3 y 100 caracteres.");

                _propietario = limpio;
            }
        }

        // Relación 1:N -> Un vehículo puede tener muchos ingresos
        public ICollection<Ingreso> Ingresos { get; set; } = new List<Ingreso>();

        [NotMapped]
        public string DescripcionCombo => $"{Placa} - {Tipo} ({Propietario})";

        public Vehiculo()
        {
        }

        public Vehiculo(string placa, string tipo, string propietario)
        {
            Placa = placa;
            Tipo = tipo;
            Propietario = propietario;
        }

        public override string ToString() => DescripcionCombo;
    }
}
