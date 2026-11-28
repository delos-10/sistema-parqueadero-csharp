namespace Parqueadero.Datos
{
    public interface IRepositorio<T> where T : class
    {
        List<T> ObtenerTodos();
        T? ObtenerPorId(int id);
        void Agregar(T entidad);
        void Actualizar(T entidad);
        void Eliminar(int id);
    }
}
