using GestionDeVehiculos.BL;
using Microsoft.EntityFrameworkCore;
using GestionDeVehículos.Model;

namespace GestionDeVehiculos.DA
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly DBContexto _context;

        public VehiculoRepository(DBContexto context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(Vehiculo vehiculo)
        {
            _context.vehiculos.Update(vehiculo);
            await _context.SaveChangesAsync();
        }


        public async Task<Vehiculo> CrearAsync(Vehiculo vehiculo)
        {
            await _context.vehiculos.AddAsync(vehiculo);
            await _context.SaveChangesAsync();
            return vehiculo;
        }


        public async Task EliminarAsync(int id)
        {
            var vehiculo = await ObtenerPorIdAsync(id);
            if (vehiculo != null)
            {
                _context.vehiculos.Remove(vehiculo);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Vehiculo> ObtenerPorIdAsync(int id)
        {
            return await _context.vehiculos.FindAsync(id);
        }

        public async Task<IEnumerable<Vehiculo>> ObtenerTodosAsync()
        {
            return await _context.vehiculos.ToListAsync();
        }
    }
}