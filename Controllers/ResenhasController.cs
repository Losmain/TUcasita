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
    public class ResenhasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResenhasController(AppDbContext context)
        {
            _context = context;
        }

        // ── Crear reseña (huesped, solo si la reserva está completada) ─────
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ResenhaDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reserva = await _context.Reservas
                .Include(r => r.Resenha)
                .FirstOrDefaultAsync(r => r.Id_Reserva == dto.Id_Reserva);

            if (reserva == null)
                return NotFound(new { message = "Reserva no encontrada" });

            if (reserva.Id_Huesped != userId)
                return Forbid();

            if (reserva.Id_Estado != 4)
                return BadRequest(new { message = "Solo podés reseñar reservas completadas" });

            if (reserva.Resenha != null)
                return BadRequest(new { message = "Esta reserva ya tiene una reseña" });

            if (dto.Calificacion < 1 || dto.Calificacion > 5)
                return BadRequest(new { message = "La calificación debe ser entre 1 y 5" });

            var resenha = new Resenha
            {
                Id_Reserva = dto.Id_Reserva,
                Calificacion = dto.Calificacion,
                Comentario = dto.Comentario,
                Fecha_Publicacion = DateTime.UtcNow
            };

            _context.Resenhas.Add(resenha);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Reseña publicada correctamente" });
        }

        // ── Ver reseñas de una propiedad ───────────────────────────────────
        [HttpGet("propiedad/{id}")]
        public async Task<IActionResult> GetByPropiedad(int id)
        {
            var resenhas = await _context.Resenhas
                .Include(r => r.Reserva).ThenInclude(r => r.Huesped)
                .Include(r => r.Reserva).ThenInclude(r => r.Propiedad)
                .Where(r => r.Reserva.Id_Propiedad == id)
                .OrderByDescending(r => r.Fecha_Publicacion)
                .Select(r => new
                {
                    r.Id_Resenha,
                    Huesped = r.Reserva.Huesped.Nombre + " " + r.Reserva.Huesped.Apellido,
                    r.Calificacion,
                    r.Comentario,
                    r.Fecha_Publicacion,
                    Estadia = new
                    {
                        r.Reserva.Fecha_Checkin,
                        r.Reserva.Fecha_Checkout
                    }
                })
                .ToListAsync();

            var promedio = resenhas.Any()
                ? Math.Round(resenhas.Average(r => r.Calificacion), 1)
                : 0;

            return Ok(new
            {
                Total = resenhas.Count,
                Promedio = promedio,
                Resenhas = resenhas
            });
        }
    }
}