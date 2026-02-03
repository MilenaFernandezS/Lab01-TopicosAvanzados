using GestionDeVehículos.Model;
namespace GestionDeVehiculos.BL
{
    public interface IVehiculoRepository
    {
     
            Task<Vehiculo> CrearAsync(Vehiculo vehiculo);
            Task<IEnumerable<Vehiculo>> ObtenerTodosAsync();
            Task<Vehiculo> ObtenerPorIdAsync(int id);
            Task ActualizarAsync(Vehiculo vehiculo);
            Task EliminarAsync(int id);
        
    }
}
