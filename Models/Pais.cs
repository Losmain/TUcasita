using System.ComponentModel.DataAnnotations;

namespace TUcasita_Backend.Models
{
    public class Pais
    {
        [Key] public int Id_Pais { get; set; }
        public string Nombre_Pais { get; set; } = string.Empty;

        public ICollection<Ciudad> Ciudades { get; set; } = [];
    }
}