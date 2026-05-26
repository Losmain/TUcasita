using System.ComponentModel.DataAnnotations;

namespace TUcasita_Backend.Models
{
    public class Rol
    {
        [Key] public int Id_Rol { get; set; }
        public string Nombre_Rol { get; set; } = string.Empty;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = [];
    }
}