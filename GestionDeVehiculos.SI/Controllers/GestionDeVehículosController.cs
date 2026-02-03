using GestionDeVehiculos.BL;
using GestionDeVehículos.Model;
using Microsoft.AspNetCore.Mvc;

namespace GestionDeVehículos.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GestionDeVehículosController : ControllerBase
    {
        private readonly IAdministradorDeVehiculos _admin;

        public GestionDeVehículosController(IAdministradorDeVehiculos admin)
        {
            _admin = admin;
        }


        [HttpPost("AgregarVehiculo")]
        public async Task<ActionResult> CrearVehiculo(Vehiculo vehiculo)
        {
            await _admin.AgregarVehiculoAsync(vehiculo);
            return Ok();
        }
        [HttpGet("ObtenerLista")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> ObtengaLaLista()
        {
            var lista = await _admin.ObtenerVehiculosAsync();
            return Ok(lista);
        }
        [HttpPut("ActualizazVehiculo")]
        public async Task<IActionResult> EditeElVehiculo([FromBody] Vehiculo vehiculo)
        {
            await _admin.ActualizarVehiculoAsync(vehiculo);
            return Ok();
        }
        [HttpDelete("EliminarVehiculo")]
        public async Task<IActionResult> Elimine(int id)
        {
            await _admin.EliminarVehiculoAsync(id);
            return Ok();
        }

    }

}