using Parqueadero.Datos;

namespace Parqueadero.Servicios
{
    public class VehiculoEnParqueaderoReporte
    {
        public int IngresoId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Propietario { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; }
        public int TarifaHora { get; set; }
        public string TiempoActual { get; set; } = string.Empty;
    }

    public class ResumenRecaudoPorTipoReporte
    {
        public string TipoVehiculo { get; set; } = string.Empty;
        public int CantidadIngresosFinalizados { get; set; }
        public int TotalHorasCobradas { get; set; }
        public int TotalRecaudado { get; set; }
    }

    public class ResumenGeneralReporte
    {
        public int VehiculosEnParqueadero { get; set; }
        public int IngresosFinalizados { get; set; }
        public int TotalRecaudado { get; set; }
    }

    public class ReporteServicio
    {
        private readonly IngresoRepositorio _ingresoRepositorio = new();

        // Reporte LINQ 1: Vehículos actualmente en el parqueadero (ingresos activos sin fecha de salida)
        public List<VehiculoEnParqueaderoReporte> ObtenerVehiculosEnParqueadero()
        {
            var ahora = DateTime.Now;
            var ingresos = _ingresoRepositorio.ObtenerTodos();

            return ingresos
                .Where(i => i.FechaSalida == null)
                .OrderByDescending(i => i.FechaEntrada)
                .Select(i =>
                {
                    var transcurrido = ahora > i.FechaEntrada ? ahora - i.FechaEntrada : TimeSpan.Zero;
                    string tiempoTexto = $"{(int)transcurrido.TotalHours} h {transcurrido.Minutes} min";

                    return new VehiculoEnParqueaderoReporte
                    {
                        IngresoId = i.Id,
                        Placa = i.PlacaVehiculo,
                        Tipo = i.TipoVehiculo,
                        Propietario = i.PropietarioVehiculo,
                        FechaEntrada = i.FechaEntrada,
                        TarifaHora = i.TarifaHora,
                        TiempoActual = tiempoTexto
                    };
                })
                .ToList();
        }

        // Reporte LINQ 2: Resumen de recaudo agrupado por tipo de vehículo (Carro / Moto)
        public List<ResumenRecaudoPorTipoReporte> ObtenerResumenRecaudoPorTipo()
        {
            var ingresos = _ingresoRepositorio.ObtenerTodos();

            return ingresos
                .Where(i => i.FechaSalida != null)
                .GroupBy(i => i.TipoVehiculo)
                .Select(grupo => new ResumenRecaudoPorTipoReporte
                {
                    TipoVehiculo = grupo.Key,
                    CantidadIngresosFinalizados = grupo.Count(),
                    TotalHorasCobradas = grupo.Sum(i => i.HorasCobradas),
                    TotalRecaudado = grupo.Sum(i => i.TotalPagar)
                })
                .OrderByDescending(r => r.TotalRecaudado)
                .ToList();
        }

        // Indicadores generales calculados con LINQ
        public ResumenGeneralReporte ObtenerResumenGeneral()
        {
            var ingresos = _ingresoRepositorio.ObtenerTodos();

            return new ResumenGeneralReporte
            {
                VehiculosEnParqueadero = ingresos.Count(i => i.FechaSalida == null),
                IngresosFinalizados = ingresos.Count(i => i.FechaSalida != null),
                TotalRecaudado = ingresos.Where(i => i.FechaSalida != null).Sum(i => i.TotalPagar)
            };
        }
    }
}
