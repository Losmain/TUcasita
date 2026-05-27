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
    public class ReservasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservasController(AppDbContext context)
        {
            _context = context;
        }

        // ── Crear reserva (huesped) ────────────────────────────────────────
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] ReservaDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(p => p.Id_Propiedad == dto.Id_Propiedad);

            if (propiedad == null)
                return NotFound(new { message = "Propiedad no encontrada" });

            if (propiedad.Id_Propietario == userId)
                return BadRequest(new { message = "No podés reservar tu propia propiedad" });

            if (dto.Fecha_Checkin >= dto.Fecha_Checkout)
                return BadRequest(new { message = "La fecha de checkout debe ser mayor al checkin" });

            if (dto.Fecha_Checkin < DateOnly.FromDateTime(DateTime.UtcNow))
                return BadRequest(new { message = "La fecha de checkin no puede ser en el pasado" });

            var reservaExistente = await _context.Reservas
                .AnyAsync(r =>
                    r.Id_Propiedad == dto.Id_Propiedad &&
                    r.Id_Estado != 3 &&
                    r.Fecha_Checkin < dto.Fecha_Checkout &&
                    r.Fecha_Checkout > dto.Fecha_Checkin);

            if (reservaExistente)
                return BadRequest(new { message = "La propiedad no está disponible en esas fechas" });

            var dias = dto.Fecha_Checkout.DayNumber - dto.Fecha_Checkin.DayNumber;
            var precioPorDia = propiedad.Precio_Mensual / 30;
            var precioTotal = Math.Round(precioPorDia * dias, 2);

            var reserva = new Reserva
            {
                Id_Propiedad = dto.Id_Propiedad,
                Id_Huesped = userId,
                Id_Estado = 1,
                Fecha_Checkin = dto.Fecha_Checkin,
                Fecha_Checkout = dto.Fecha_Checkout,
                Precio_Total = precioTotal,
                Fecha_Creacion = DateTime.UtcNow
            };

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reserva creada correctamente",
                reserva.Id_Reserva,
                reserva.Fecha_Checkin,
                reserva.Fecha_Checkout,
                Dias = dias,
                PrecioPorDia = Math.Round(precioPorDia, 2),
                reserva.Precio_Total,
                Estado = "Pendiente"
            });
        }

        // ── Mis reservas (huesped) ─────────────────────────────────────────
        [HttpGet("mis-reservas")]
        [Authorize]
        public async Task<IActionResult> MisReservas()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reservas = await _context.Reservas
                .Include(r => r.Propiedad).ThenInclude(p => p.Ciudad)
                .Include(r => r.Estado)
                .Include(r => r.Resenha)
                .Where(r => r.Id_Huesped == userId)
                .OrderByDescending(r => r.Fecha_Creacion)
                .Select(r => new
                {
                    r.Id_Reserva,
                    Propiedad = r.Propiedad.Titulo,
                    Ciudad = r.Propiedad.Ciudad.Nombre_Ciudad,
                    r.Fecha_Checkin,
                    r.Fecha_Checkout,
                    Dias = r.Fecha_Checkout.DayNumber - r.Fecha_Checkin.DayNumber,
                    r.Precio_Total,
                    Estado = r.Estado.Nombre_Estado,
                    TieneResenha = r.Resenha != null
                })
                .ToListAsync();

            return Ok(reservas);
        }

        // ── Reservas de mis propiedades (anfitrion) ────────────────────────
        [HttpGet("mis-propiedades")]
        [Authorize]
        public async Task<IActionResult> ReservasMisPropiedades()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var esAnfitrion = await _context.UsuarioRoles
                .AnyAsync(ur => ur.Id_Usuario == userId && ur.Id_Rol == 2);

            if (!esAnfitrion)
                return Forbid();

            var reservas = await _context.Reservas
                .Include(r => r.Propiedad)
                .Include(r => r.Huesped)
                .Include(r => r.Estado)
                .Where(r => r.Propiedad.Id_Propietario == userId)
                .OrderByDescending(r => r.Fecha_Creacion)
                .Select(r => new
                {
                    r.Id_Reserva,
                    Propiedad = r.Propiedad.Titulo,
                    Huesped = r.Huesped.Nombre + " " + r.Huesped.Apellido,
                    HuespedTelefono = r.Huesped.Telefono,
                    r.Fecha_Checkin,
                    r.Fecha_Checkout,
                    Dias = r.Fecha_Checkout.DayNumber - r.Fecha_Checkin.DayNumber,
                    r.Precio_Total,
                    Estado = r.Estado.Nombre_Estado
                })
                .ToListAsync();

            return Ok(reservas);
        }

        // ── Cambiar estado (anfitrion) ─────────────────────────────────────
        [HttpPut("{id}/estado")]
        [Authorize]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reserva = await _context.Reservas
                .Include(r => r.Propiedad)
                .FirstOrDefaultAsync(r => r.Id_Reserva == id);

            if (reserva == null)
                return NotFound(new { message = "Reserva no encontrada" });

            if (reserva.Propiedad.Id_Propietario != userId)
                return Forbid();

            // 1=Pendiente, 2=Confirmada, 3=Cancelada, 4=Completada
            var transicionesValidas = new Dictionary<int, List<int>>
            {
                { 1, new List<int> { 2, 3 } },
                { 2, new List<int> { 3, 4 } },
                { 3, new List<int>() },
                { 4, new List<int>() }
            };

            if (!transicionesValidas[reserva.Id_Estado].Contains(dto.Id_Estado))
                return BadRequest(new { message = "Transición de estado no válida" });

            reserva.Id_Estado = dto.Id_Estado;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Estado actualizado correctamente" });
        }

        // ── Cancelar reserva (huesped) ─────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Cancelar(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.Id_Reserva == id);

            if (reserva == null)
                return NotFound(new { message = "Reserva no encontrada" });

            if (reserva.Id_Huesped != userId)
                return Forbid();

            if (reserva.Id_Estado == 4)
                return BadRequest(new { message = "No podés cancelar una reserva completada" });

            if (reserva.Id_Estado == 3)
                return BadRequest(new { message = "La reserva ya está cancelada" });

            reserva.Id_Estado = 3;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Reserva cancelada correctamente" });
        }
    }
}