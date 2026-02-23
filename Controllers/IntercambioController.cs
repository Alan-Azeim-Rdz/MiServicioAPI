using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiServicioAPI.Data;

namespace MiServicioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IntercambioController : ControllerBase
    {
        private readonly AppDbContext _contexto;

        public IntercambioController(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        // GET: api/intercambio (Extrae datos de la BD)
        [HttpGet]
        public async Task<IActionResult> ObtenerDatos()
        {
            var registros = await _contexto.Registros.ToListAsync();
            return Ok(registros);
        }

        // POST: api/intercambio (Guarda datos en la BD)
        [HttpPost]
        public async Task<IActionResult> RecibirDatos([FromBody] DatosEntrada datos)
        {
            if (string.IsNullOrEmpty(datos.Nombre))
                return BadRequest("El nombre es obligatorio.");

            var nuevoRegistro = new Registro { Nombre = datos.Nombre };
            
            _contexto.Registros.Add(nuevoRegistro);
            await _contexto.SaveChangesAsync(); // Guarda físicamente en SQL Server

            return Ok(new { Estado = "Éxito", Mensaje = "Guardado en BD", Registro = nuevoRegistro });
        }
    }

    public class DatosEntrada
    {
        public string? Nombre { get; set; }
    }
}