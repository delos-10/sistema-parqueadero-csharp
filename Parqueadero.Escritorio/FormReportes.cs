using Parqueadero.Servicios;

namespace Parqueadero.Escritorio
{
    public partial class FormReportes : Form
    {
        private readonly ReporteServicio _reporteServicio = new();

        public FormReportes()
        {
            InitializeComponent();
            Load += (_, _) => CargarReportes();
        }

        private void CargarReportes()
        {
            try
            {
                var resumen = _reporteServicio.ObtenerResumenGeneral();
                lblValorActivos.Text = resumen.VehiculosEnParqueadero.ToString();
                lblValorFinalizados.Text = resumen.IngresosFinalizados.ToString();
                lblValorRecaudo.Text = $"${resumen.TotalRecaudado:N0}";

                // Reporte LINQ 1: Vehículos actualmente en el parqueadero
                var activos = _reporteServicio.ObtenerVehiculosEnParqueadero();
                dgvActivos.DataSource = null;
                dgvActivos.DataSource = activos.Select(a => new
                {
                    ID = a.IngresoId,
                    a.Placa,
                    a.Tipo,
                    a.Propietario,
                    Entrada = a.FechaEntrada.ToString("dd/MM/yyyy HH:mm"),
                    TarifaHora = a.TarifaHora,
                    Tiempo = a.TiempoActual
                }).ToList();

                if (dgvActivos.Columns["ID"] is DataGridViewColumn colId)
                    colId.FillWeight = 30;

                if (dgvActivos.Columns["TarifaHora"] is DataGridViewColumn colTarifa)
                {
                    colTarifa.HeaderText = "Tarifa/Hora";
                    colTarifa.DefaultCellStyle.Format = "C0";
                }

                lblConteoActivos.Text = $"1. Vehículos en el parqueadero (LINQ Where/OrderBy) — Total activos: {activos.Count}";

                // Reporte LINQ 2: Resumen de recaudo agrupado por tipo de vehículo
                var recaudoPorTipo = _reporteServicio.ObtenerResumenRecaudoPorTipo();
                dgvRecaudoTipo.DataSource = null;
                dgvRecaudoTipo.DataSource = recaudoPorTipo.Select(r => new
                {
                    TipoVehiculo = r.TipoVehiculo,
                    Finalizados = r.CantidadIngresosFinalizados,
                    HorasCobradas = r.TotalHorasCobradas,
                    TotalRecaudado = r.TotalRecaudado
                }).ToList();

                if (dgvRecaudoTipo.Columns["TipoVehiculo"] is DataGridViewColumn colTipo)
                    colTipo.HeaderText = "Tipo de vehículo";

                if (dgvRecaudoTipo.Columns["Finalizados"] is DataGridViewColumn colFin)
                    colFin.HeaderText = "Ingresos finalizados";

                if (dgvRecaudoTipo.Columns["HorasCobradas"] is DataGridViewColumn colHoras)
                    colHoras.HeaderText = "Total horas";

                if (dgvRecaudoTipo.Columns["TotalRecaudado"] is DataGridViewColumn colRecaudo)
                {
                    colRecaudo.HeaderText = "Total recaudado";
                    colRecaudo.DefaultCellStyle.Format = "C0";
                }

                lblResumenRecaudo.Text = $"2. Resumen de recaudo por tipo de vehículo (LINQ GroupBy/Sum) — Total general: ${resumen.TotalRecaudado:N0}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al generar los reportes LINQ:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
