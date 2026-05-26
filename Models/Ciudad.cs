using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace TUcasita_Backend.Models
{
    public class Ciudad
    {
        [Key]
        public int Id_Ciudad { get; set; }
        public int Id_Pais { get; set; }
        public string Nombre_Ciudad { get; set; } = string.Empty;

        public Pais Pais { get; set; } = null!;
        public ICollection<Propiedad> Propiedades { get; set; } = [];
    }
}