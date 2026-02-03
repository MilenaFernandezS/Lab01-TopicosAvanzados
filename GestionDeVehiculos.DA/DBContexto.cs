using GestionDeVehículos.Model;
using Microsoft.EntityFrameworkCore;

namespace GestionDeVehiculos.DA;

public class DBContexto: DbContext
{
    public DBContexto(DbContextOptions<DBContexto> options) : base(options)
    {
    }

    public DbSet<Vehiculo> vehiculos { get; set; }




}

