using Parqueadero.Datos;

namespace Parqueadero.Escritorio
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                ParqueaderoContext.InicializarBaseDeDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo inicializar la base de datos SQLite:\n{ex.Message}",
                    "Error de inicio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormPrincipal());
        }
    }
}
