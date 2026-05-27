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
    public class PropiedadesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PropiedadesController(AppDbContext context)
        {
            _context = context;
        }

        // ── Listar todas ───────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var propiedades = await _context.Propiedades
                .Include(p => p.Ciudad).ThenInclude(c => c.Pais)
                .Include(p => p.Propietario)
                .Include(p => p.Fotos)
                .Include(p => p.PropiedadComodidades).ThenInclude(pc => pc.Comodidad)
                .Select(p => new
                {
                    p.Id_Propiedad,
                    p.Titulo,
                    p.Descripcion,
                    p.Direccion,
                    p.Precio_Mensual,
                    p.Capacidad_Huespedes,
                    Ciudad = p.Ciudad.Nombre_Ciudad,
                    Pais = p.Ciudad.Pais.Nombre_Pais,
                    Propietario = p.Propietario.Nombre + " " + p.Propietario.Apellido,
                    Fotos = p.Fotos.Select(f => new { f.Url_Imagen, f.Es_Portada }),
                    Comodidades = p.PropiedadComodidades.Select(pc => pc.Comodidad.Nombre_Comodidad)
                })
                .ToListAsync();

            return Ok(propiedades);
        }

        // ── Ver una ────────────────────────────────────────────────────────
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var propiedad = await _context.Propiedades
                .Include(p => p.Ciudad).ThenInclude(c => c.Pais)
                .Include(p => p.Propietario)
                .Include(p => p.Fotos)
                .Include(p => p.PropiedadComodidades).ThenInclude(pc => pc.Comodidad)
                .FirstOrDefaultAsync(p => p.Id_Propiedad == id);

            if (propiedad == null)
                return NotFound(new { message = "Propiedad no encontrada" });

            return Ok(new
            {
                propiedad.Id_Propiedad,
                propiedad.Titulo,
                propiedad.Descripcion,
                propiedad.Direccion,
                propiedad.Precio_Mensual,
                propiedad.Capacidad_Huespedes,
                Ciudad = propiedad.Ciudad.Nombre_Ciudad,
                Pais = propiedad.Ciudad.Pais.Nombre_Pais,
                Propietario = new
                {
                    propiedad.Propietario.Nombre,
                    propiedad.Propietario.Apellido,
                    propiedad.Propietario.Telefono
                },
                Fotos = propiedad.Fotos.Select(f => new { f.Url_Imagen, f.Es_Portada }),
                Comodidades = propiedad.PropiedadComodidades
                    .Select(pc => pc.Comodidad.Nombre_Comodidad)
            });
        }

        // ── Crear (solo anfitrion) ─────────────────────────────────────────
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] PropiedadDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var esAnfitrion = await _context.UsuarioRoles
                .AnyAsync(ur => ur.Id_Usuario == userId && ur.Id_Rol == 2);

            if (!esAnfitrion)
                return Forbid();

            var propiedad = new Propiedad
            {
                Id_Propietario = userId,
                Id_Ciudad = dto.Id_Ciudad,
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Direccion = dto.Direccion,
                Precio_Mensual = dto.Precio_Mensual,
                Capacidad_Huespedes = dto.Capacidad_Huespedes
            };

            _context.Propiedades.Add(propiedad);
            await _context.SaveChangesAsync();

            // Agregar comodidades
            if (dto.Comodidades != null && dto.Comodidades.Any())
            {
                foreach (var idComodidad in dto.Comodidades)
                {
                    _context.PropiedadComodidades.Add(new PropiedadComodidad
                    {
                        Id_Propiedad = propiedad.Id_Propiedad,
                        Id_Comodidad = idComodidad
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Ok(new { message = "Propiedad creada correctamente", propiedad.Id_Propiedad });
        }

        // ── Editar (solo el dueño) ─────────────────────────────────────────
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] PropiedadDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var propiedad = await _context.Propiedades
                .Include(p => p.PropiedadComodidades)
                .FirstOrDefaultAsync(p => p.Id_Propiedad == id);

            if (propiedad == null)
                return NotFound(new { message = "Propiedad no encontrada" });

            if (propiedad.Id_Propietario != userId)
                return Forbid();

            propiedad.Id_Ciudad = dto.Id_Ciudad;
            propiedad.Titulo = dto.Titulo;
            propiedad.Descripcion = dto.Descripcion;
            propiedad.Direccion = dto.Direccion;
            propiedad.Precio_Mensual = dto.Precio_Mensual;
            propiedad.Capacidad_Huespedes = dto.Capacidad_Huespedes;

            // Actualizar comodidades
            _context.PropiedadComodidades.RemoveRange(propiedad.PropiedadComodidades);

            if (dto.Comodidades != null && dto.Comodidades.Any())
            {
                foreach (var idComodidad in dto.Comodidades)
                {
                    _context.PropiedadComodidades.Add(new PropiedadComodidad
                    {
                        Id_Propiedad = propiedad.Id_Propiedad,
                        Id_Comodidad = idComodidad
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Propiedad actualizada correctamente" });
        }

        // ── Eliminar (solo el dueño) ───────────────────────────────────────
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(p => p.Id_Propiedad == id);

            if (propiedad == null)
                return NotFound(new { message = "Propiedad no encontrada" });

            if (propiedad.Id_Propietario != userId)
                return Forbid();

            _context.Propiedades.Remove(propiedad);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Propiedad eliminada correctamente" });
        }
    }
}