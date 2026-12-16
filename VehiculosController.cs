using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParqueVehicularAcevedoBryan.Data;
using ParqueVehicularAcevedoBryan.Models;

namespace ParqueVehicularAcevedoBryan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VehiculosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> GetVehiculos()
        {
            var lista = await _context.Vehiculos.ToListAsync();
            foreach (var v in lista)
            {
                v.num_motor = v.num_motor.Trim();
                v.Num_chasis = v.Num_chasis.Trim();
            }
            return Ok(lista);
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> BuscarVehiculos([FromQuery] string? criterio, [FromQuery] string? valor)
        {
            var query = _context.Vehiculos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(valor))
            {
                string texto = valor.Trim().ToLower();

                switch (criterio?.ToLower())
                {
                    case "marca":
                        query = query.Where(v => v.marca.ToLower().Contains(texto));
                        break;
                    case "modelo":
                        query = query.Where(v => v.modelo.ToLower().Contains(texto));
                        break;
                    case "year":
                        if (int.TryParse(texto, out int anio))
                            query = query.Where(v => v.year == anio);
                        else
                            return Ok(new List<Vehiculo>());
                        break;
                    case "num_motor":
                        query = query.Where(v => v.num_motor.ToLower().Contains(texto));
                        break;
                    case "num_chasis":
                        query = query.Where(v => v.Num_chasis.ToLower().Contains(texto));
                        break;
                    default:
                        query = query.Where(v =>
                            v.marca.ToLower().Contains(texto) ||
                            v.modelo.ToLower().Contains(texto) ||
                            v.year.ToString().Contains(texto) ||
                            v.num_motor.ToLower().Contains(texto) ||
                            v.Num_chasis.ToLower().Contains(texto));
                        break;
                }
            }

            var resultados = await query.ToListAsync();
            foreach (var v in resultados)
            {
                v.num_motor = v.num_motor.Trim();
                v.Num_chasis = v.Num_chasis.Trim();
            }
            return Ok(resultados);
        }

        [HttpPost]
        public async Task<ActionResult<Vehiculo>> PostVehiculo([FromBody] Vehiculo vehiculo)
        {
            vehiculo.idVehiculo = 0;
            vehiculo.marca = vehiculo.marca.Trim();
            vehiculo.modelo = vehiculo.modelo.Trim();
            vehiculo.num_motor = vehiculo.num_motor.Trim();
            vehiculo.Num_chasis = vehiculo.Num_chasis.Trim();

            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();

            return Ok(vehiculo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutVehiculo(int id, [FromBody] Vehiculo vehiculo)
        {
            var existente = await _context.Vehiculos.FindAsync(id);
            if (existente == null)
                return NotFound("Vehículo no encontrado.");

            existente.marca = vehiculo.marca.Trim();
            existente.modelo = vehiculo.modelo.Trim();
            existente.year = vehiculo.year;
            existente.num_motor = vehiculo.num_motor.Trim();
            existente.Num_chasis = vehiculo.Num_chasis.Trim();

            await _context.SaveChangesAsync();
            return Ok(existente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehiculo(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
                return NotFound("Vehículo no encontrado.");

            _context.Vehiculos.Remove(vehiculo);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Vehículo eliminado correctamente" });
        }
    }
}