using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TUcasita_Backend.Data;
using TUcasita_Backend.Models;

namespace TUcasita_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FotosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FotosController(AppDbContext context)
        {
            _context = context;
        }

        // ── Agregar foto a propiedad ───────────────────────────────────────
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add([FromBody] FotoDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(p => p.Id_Propiedad == dto.Id_Propiedad);

            if (propiedad == null)
                return NotFound(new { message = "Propiedad no encontrada" });

            if (propiedad.Id_Propietario != userId)
                return Forbid();

            // Si es portada, quitar portada anterior
            if (dto.Es_Portada)
            {
                var portadaActual = await _context.Fotos
                    .FirstOrDefaultAsync(f => f.Id_Propiedad == dto.Id_Propiedad && f.Es_Portada);

                if (portadaActual != null)
                    portadaActual.Es_Portada = false;
            }

            var foto = new Foto
            {
                Id_Propiedad = dto.Id_Propiedad,
                Url_Imagen = dto.Url_Imagen,
                Es_Portada = dto.Es_Portada
            };

            _context.Fotos.Add(foto);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Foto agregada correctamente", foto.Id_Foto });
        }

        // ── Eliminar foto ──────────────────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var foto = await _context.Fotos
                .Include(f => f.Propiedad)
                .FirstOrDefaultAsync(f => f.Id_Foto == id);

            if (foto == null)
                return NotFound(new { message = "Foto no encontrada" });

            if (foto.Propiedad.Id_Propietario != userId)
                return Forbid();

            _context.Fotos.Remove(foto);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Foto eliminada correctamente" });
        }
    }
}