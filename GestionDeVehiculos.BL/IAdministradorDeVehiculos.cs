using GestionDeVehículos.Model;

namespace GestionDeVehiculos.BL
{
  public interface IAdministradorDeVehiculos
    {

          
            Task AgregarVehiculoAsync(Vehiculo vehiculo);

            Task<IEnumerable<Vehiculo>> ObtenerVehiculosAsync();
            Task<Vehiculo?> ObtenerVehiculoAsync(int id);
     
            Task ActualizarVehiculoAsync(Vehiculo vehiculo);

            Task EliminarVehiculoAsync(int id);
        



    }
}
