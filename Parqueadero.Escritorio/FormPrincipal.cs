using Parqueadero.Datos;

namespace Parqueadero.Escritorio
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            lblEstadoBd.Text = $"Base de datos SQLite lista: {Path.GetFileName(ParqueaderoContext.RutaBaseDatos)}";
        }

        private void AbrirModulo(Form formulario)
        {
            try
            {
                using (formulario)
                {
                    formulario.StartPosition = FormStartPosition.CenterParent;
                    formulario.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al abrir el módulo:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            // Cuando Sebastián suba FormVehiculos.cs, borra el MessageBox y descomenta la siguiente línea:
            // AbrirModulo(new FormVehiculos());

            MessageBox.Show(
                "El módulo de Vehículos (FormVehiculos) se habilitará en cuanto Sebastián suba su formulario.",
                "Módulo pendiente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnIngresos_Click(object sender, EventArgs e)
        {
            // Cuando Kleider suba FormIngresos.cs, borra el MessageBox y descomenta la siguiente línea:
            // AbrirModulo(new FormIngresos());

            MessageBox.Show(
                "El módulo de Ingresos y Salidas (FormIngresos) se habilitará en cuanto Kleider suba su formulario.",
                "Módulo pendiente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            // Cuando Kleider suba FormReportes.cs, borra el MessageBox y descomenta la siguiente línea:
            // AbrirModulo(new FormReportes());

            MessageBox.Show(
                "El módulo de Reportes LINQ (FormReportes) se habilitará en cuanto Kleider suba su formulario.",
                "Módulo pendiente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
