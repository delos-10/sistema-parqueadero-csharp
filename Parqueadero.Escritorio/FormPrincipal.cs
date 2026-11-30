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
            AbrirModulo(new FormVehiculos());
        }

        private void btnIngresos_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormIngresos());
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            AbrirModulo(new FormReportes());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
