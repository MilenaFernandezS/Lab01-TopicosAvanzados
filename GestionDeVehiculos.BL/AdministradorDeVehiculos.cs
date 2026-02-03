using GestionDeVehículos.Model;

namespace GestionDeVehiculos.BL
{
    public class AdministradorDeVehiculos : IAdministradorDeVehiculos
    {
        private readonly IVehiculoRepository _vehiculoRepository;

        public AdministradorDeVehiculos(IVehiculoRepository vehiculoRepository)
        {
            _vehiculoRepository = vehiculoRepository;
        }

        public async Task AgregarVehiculoAsync(Vehiculo vehiculo)
        {
           
            await _vehiculoRepository.CrearAsync(vehiculo);
        }

        public async Task ActualizarVehiculoAsync(Vehiculo vehiculo)
        {
            var vehiculoExistente = await _vehiculoRepository.ObtenerPorIdAsync(vehiculo.Id);

            if (vehiculoExistente == null)
                throw new Exception("El vehículo no existe");

            vehiculoExistente.Marca = vehiculo.Marca;
            vehiculoExistente.Modelo = vehiculo.Modelo;
            vehiculoExistente.Año = vehiculo.Año;
            vehiculoExistente.DobleTraccion = vehiculo.DobleTraccion;

            await _vehiculoRepository.ActualizarAsync(vehiculoExistente);
        }


        public async Task EliminarVehiculoAsync(int id)
        {
            await _vehiculoRepository.EliminarAsync(id);
        }

        public async Task<Vehiculo?> ObtenerVehiculoAsync(int id)
        {
            return await _vehiculoRepository.ObtenerPorIdAsync(id);
        }

        public async Task<IEnumerable<Vehiculo>> ObtenerVehiculosAsync()
        {
            return await _vehiculoRepository.ObtenerTodosAsync();
        }
    }
}