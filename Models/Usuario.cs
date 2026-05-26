using System.ComponentModel.DataAnnotations;

namespace TUcasita_Backend.Models
{
    public class Usuario
    {
        [Key] public int Id_Usuario { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password_Hash { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public DateTime Fecha_Registro { get; set; } = DateTime.UtcNow;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = [];
        public ICollection<Propiedad> Propiedades { get; set; } = [];
        public ICollection<Reserva> Reservas { get; set; } = [];
    }
}