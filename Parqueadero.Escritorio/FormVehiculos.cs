using Parqueadero.Modelos;
using Parqueadero.Servicios;

namespace Parqueadero.Escritorio
{
    public partial class FormVehiculos : Form
    {
        private readonly VehiculoServicio _vehiculoServicio = new();
        private int? _vehiculoSeleccionadoId;

        public FormVehiculos()
        {
            InitializeComponent();
            cmbTipo.SelectedIndex = 0;
            Load += (_, _) => CargarVehiculos();
        }

        private void CargarVehiculos(string filtro = "")
        {
            try
            {
                var lista = string.IsNullOrWhiteSpace(filtro)
                    ? _vehiculoServicio.ObtenerTodos()
                    : _vehiculoServicio.Buscar(filtro);

                dgvVehiculos.DataSource = null;
                dgvVehiculos.DataSource = lista.Select(v => new
                {
                    v.Id,
                    v.Placa,
                    v.Tipo,
                    v.Propietario
                }).ToList();

                if (dgvVehiculos.Columns["Id"] is DataGridViewColumn colId)
                {
                    colId.FillWeight = 30;
                }

                lblTotal.Text = $"Vehículos registrados: {lista.Count}";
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

        private bool ValidarFormulario()
        {
            errorProvider.Clear();
            bool esValido = true;

            string placa = txtPlaca.Text.Trim();
            if (string.IsNullOrWhiteSpace(placa))
            {
                errorProvider.SetError(txtPlaca, "Ingrese la placa del vehículo.");
                esValido = false;
            }
            else if (placa.Length < 5 || placa.Length > 10)
            {
                errorProvider.SetError(txtPlaca, "La placa debe tener entre 5 y 10 caracteres.");
                esValido = false;
            }

            if (cmbTipo.SelectedItem is null || string.IsNullOrWhiteSpace(cmbTipo.Text))
            {
                errorProvider.SetError(cmbTipo, "Seleccione el tipo de vehículo (Carro o Moto).");
                esValido = false;
            }

            string propietario = txtPropietario.Text.Trim();
            if (string.IsNullOrWhiteSpace(propietario))
            {
                errorProvider.SetError(txtPropietario, "Ingrese el nombre del propietario.");
                esValido = false;
            }
            else if (propietario.Length < 3)
            {
                errorProvider.SetError(txtPropietario, "El nombre debe tener al menos 3 caracteres.");
                esValido = false;
            }

            return esValido;
        }

        private void LimpiarFormulario()
        {
            _vehiculoSeleccionadoId = null;
            txtPlaca.Clear();
            cmbTipo.SelectedIndex = 0;
            txtPropietario.Clear();
            errorProvider.Clear();
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
            lblSeleccion.Text = "Modo: Nuevo registro";
            txtPlaca.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            try
            {
                _vehiculoServicio.Registrar(
                    txtPlaca.Text,
                    cmbTipo.Text,
                    txtPropietario.Text);

                MessageBox.Show(
                    "Vehículo registrado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarVehiculos(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo registrar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (!_vehiculoSeleccionadoId.HasValue)
            {
                MessageBox.Show(
                    "Seleccione primero un vehículo en la tabla para modificarlo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!ValidarFormulario())
                return;

            try
            {
                _vehiculoServicio.Actualizar(
                    _vehiculoSeleccionadoId.Value,
                    txtPlaca.Text,
                    cmbTipo.Text,
                    txtPropietario.Text);

                MessageBox.Show(
                    "Vehículo actualizado correctamente.",
                    "Actualización exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarVehiculos(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo actualizar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_vehiculoSeleccionadoId.HasValue)
            {
                MessageBox.Show(
                    "Seleccione primero un vehículo en la tabla para eliminarlo.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Seguro que deseas eliminar el vehículo con placa {txtPlaca.Text.Trim().ToUpperInvariant()}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            try
            {
                _vehiculoServicio.Eliminar(_vehiculoSeleccionadoId.Value);

                MessageBox.Show(
                    "Vehículo eliminado correctamente.",
                    "Eliminación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarVehiculos(txtBuscar.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "No se pudo eliminar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarVehiculos(txtBuscar.Text);
        }

        private void dgvVehiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvVehiculos.Rows.Count)
                return;

            try
            {
                var fila = dgvVehiculos.Rows[e.RowIndex];
                if (fila.Cells["Id"].Value is not int id)
                    return;

                _vehiculoSeleccionadoId = id;
                txtPlaca.Text = fila.Cells["Placa"].Value?.ToString() ?? string.Empty;
                cmbTipo.SelectedItem = fila.Cells["Tipo"].Value?.ToString() ?? "Carro";
                txtPropietario.Text = fila.Cells["Propietario"].Value?.ToString() ?? string.Empty;

                errorProvider.Clear();
                btnGuardar.Enabled = false;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                lblSeleccion.Text = $"Editando vehículo ID #{id}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo cargar el registro seleccionado:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
