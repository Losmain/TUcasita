using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TUcasita_Backend.Data;
using TUcasita_Backend.Models;

namespace TUcasita_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UsuarioDto dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "El email ya está registrado" });

            var user = new Usuario
            {
                Email = dto.Email,
                Password_Hash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Telefono = dto.Telefono,
                Fecha_Registro = DateTime.UtcNow
            };

            _context.Usuarios.Add(user);
            await _context.SaveChangesAsync();

            _context.UsuarioRoles.Add(new UsuarioRol
            {
                Id_Usuario = user.Id_Usuario,
                Id_Rol = 3
            });
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario registrado correctamente" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsuarioDto dto)
        {
            var user = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password_Hash))
                return Unauthorized(new { message = "Credenciales inválidas" });

            var roles = user.UsuarioRoles.Select(ur => ur.Rol.Nombre_Rol).ToList();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id_Usuario.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
            };

            foreach (var rol in roles)
                claims.Add(new Claim(ClaimTypes.Role, rol));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .FirstOrDefaultAsync(u => u.Id_Usuario == userId);

            if (user == null)
                return NotFound(new { message = "Usuario no encontrado" });

            return Ok(new
            {
                user.Id_Usuario,
                user.Email,
                user.Nombre,
                user.Apellido,
                user.Telefono,
                user.Fecha_Registro,
                Roles = user.UsuarioRoles.Select(ur => ur.Rol.Nombre_Rol).ToList()
            });
        }

        [HttpPost("activar-anfitrion")]
        [Authorize]
        public async Task<IActionResult> ActivarAnfitrion()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var yaEsAnfitrion = await _context.UsuarioRoles
                .AnyAsync(ur => ur.Id_Usuario == userId && ur.Id_Rol == 2);

            if (yaEsAnfitrion)
                return BadRequest(new { message = "Ya sos anfitrión" });

            _context.UsuarioRoles.Add(new UsuarioRol
            {
                Id_Usuario = userId,
                Id_Rol = 2
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "Rol de anfitrión activado correctamente" });
        }
    }
}