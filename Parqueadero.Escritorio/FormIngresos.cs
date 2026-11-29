using Parqueadero.Modelos;
using Parqueadero.Servicios;

namespace Parqueadero.Escritorio
{
    public partial class FormIngresos : Form
    {
        private readonly VehiculoServicio _vehiculoServicio = new();
        private readonly IngresoServicio _ingresoServicio = new();

        public FormIngresos()
        {
            InitializeComponent();
            Load += (_, _) =>
            {
                CargarVehiculosCombo();
                CargarIngresos();
            };
        }

        private void CargarVehiculosCombo()
        {
            try
            {
                var vehiculos = _vehiculoServicio.ObtenerTodos();

                cmbVehiculo.DataSource = null;
                cmbVehiculo.DisplayMember = "DescripcionCombo";
                cmbVehiculo.ValueMember = "Id";
                cmbVehiculo.DataSource = vehiculos;

                bool hayVehiculos = vehiculos.Count > 0;
                btnRegistrarEntrada.Enabled = hayVehiculos;

                if (hayVehiculos && cmbVehiculo.SelectedItem is Vehiculo seleccionado)
                {
                    txtTarifaHora.Text = _ingresoServicio.ObtenerTarifaSugerida(seleccionado.Tipo).ToString();
                }
                else
                {
                    txtTarifaHora.Text = IngresoServicio.TarifaCarroPorDefecto.ToString();
                    lblAvisoVehiculos.Text = "No hay vehículos registrados. Registra primero un vehículo en 'Gestión de Vehículos'.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar los vehículos:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarIngresos()
        {
            try
            {
                var lista = chkSoloActivos.Checked
                    ? _ingresoServicio.ObtenerActivos()
                    : _ingresoServicio.ObtenerTodos();

                dgvIngresos.DataSource = null;
                dgvIngresos.DataSource = lista.Select(i => new
                {
                    i.Id,
                    Placa = i.PlacaVehiculo,
                    Tipo = i.TipoVehiculo,
                    Propietario = i.PropietarioVehiculo,
                    Entrada = i.FechaEntrada.ToString("dd/MM/yyyy HH:mm"),
                    Salida = i.FechaSalida.HasValue ? i.FechaSalida.Value.ToString("dd/MM/yyyy HH:mm") : "Activo",
                    TarifaHora = i.TarifaHora,
                    Estado = i.Estado,
                    TotalPagar = i.TotalPagar
                }).ToList();

                if (dgvIngresos.Columns["Id"] is DataGridViewColumn colId)
                    colId.FillWeight = 30;

                if (dgvIngresos.Columns["TarifaHora"] is DataGridViewColumn colTarifa)
                {
                    colTarifa.HeaderText = "Tarifa/Hora";
                    colTarifa.DefaultCellStyle.Format = "C0";
                }

                if (dgvIngresos.Columns["TotalPagar"] is DataGridViewColumn colTotal)
                {
                    colTotal.HeaderText = "Total a pagar";
                    colTotal.DefaultCellStyle.Format = "C0";
                }

                int activos = _ingresoServicio.ObtenerActivos().Count;
                lblResumen.Text = $"Mostrando {lista.Count} registros · Vehículos actualmente dentro: {activos}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar los ingresos:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidarEntrada(out int vehiculoId, out int tarifaHora)
        {
            errorProvider.Clear();
            vehiculoId = 0;
            tarifaHora = 0;
            bool esValido = true;

            if (cmbVehiculo.SelectedValue is int id && id > 0)
            {
                vehiculoId = id;
            }
            else
            {
                errorProvider.SetError(cmbVehiculo, "Debe seleccionar un vehículo registrado.");
                esValido = false;
            }

            if (!int.TryParse(txtTarifaHora.Text.Trim(), out int tarifa) || tarifa <= 0)
            {
                errorProvider.SetError(txtTarifaHora, "Ingrese una tarifa numérica entera mayor que 0.");
                esValido = false;
            }
            else
            {
                tarifaHora = tarifa;
            }

            return esValido;
        }

        private int? ObtenerIngresoIdSeleccionado()
        {
            if (dgvIngresos.CurrentRow is null)
                return null;

            if (dgvIngresos.CurrentRow.Cells["Id"].Value is int id)
                return id;

            return null;
        }

        private void cmbVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVehiculo.SelectedItem is Vehiculo vehiculo)
            {
                txtTarifaHora.Text = _ingresoServicio.ObtenerTarifaSugerida(vehiculo.Tipo).ToString();
                lblAvisoVehiculos.Text = $"Vehículo seleccionado: {vehiculo.Placa} ({vehiculo.Tipo})";
            }
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            if (!ValidarEntrada(out int vehiculoId, out int tarifaHora))
                return;

            try
            {
                var ingreso = _ingresoServicio.RegistrarEntrada(vehiculoId, tarifaHora);

                MessageBox.Show(
                    $"Entrada registrada correctamente.\n\n" +
                    $"Placa: {ingreso.PlacaVehiculo}\n" +
                    $"Hora de entrada: {ingreso.FechaEntrada:dd/MM/yyyy HH:mm:ss}\n" +
                    $"Tarifa por hora: ${ingreso.TarifaHora:N0}",
                    "Entrada registrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarIngresos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la entrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            int? ingresoId = ObtenerIngresoIdSeleccionado();
            if (!ingresoId.HasValue)
            {
                MessageBox.Show(
                    "Seleccione en la tabla un ingreso activo para marcar la salida.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                var resultado = _ingresoServicio.RegistrarSalida(ingresoId.Value);

                lblUltimoPago.Text = $"Último cobro: {resultado.Placa} · {resultado.HorasCobradas} h · Total: ${resultado.TotalPagar:N0}";

                MessageBox.Show(
                    $"Salida registrada y liquidada.\n\n" +
                    $"Vehículo: {resultado.Placa} ({resultado.Tipo})\n" +
                    $"Propietario: {resultado.Propietario}\n" +
                    $"Entrada: {resultado.FechaEntrada:dd/MM/yyyy HH:mm}\n" +
                    $"Salida: {resultado.FechaSalida:dd/MM/yyyy HH:mm}\n" +
                    $"Tarifa/Hora: ${resultado.TarifaHora:N0}\n" +
                    $"Horas cobradas: {resultado.HorasCobradas}\n" +
                    $"TOTAL A PAGAR: ${resultado.TotalPagar:N0}",
                    "Liquidación de parqueadero",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarIngresos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar la salida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int? ingresoId = ObtenerIngresoIdSeleccionado();
            if (!ingresoId.HasValue)
            {
                MessageBox.Show(
                    "Seleccione un registro en la tabla para eliminarlo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Deseas eliminar el registro de ingreso #{ingresoId.Value}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                _ingresoServicio.Eliminar(ingresoId.Value);
                CargarIngresos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void chkSoloActivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarIngresos();
        }
    }
}
