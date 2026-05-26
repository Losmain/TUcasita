using System.ComponentModel.DataAnnotations;

namespace TUcasita_Backend.Models
{
    public class Foto
    {
        [Key] public int Id_Foto { get; set; }
        public int Id_Propiedad { get; set; }
        public string Url_Imagen { get; set; } = string.Empty;
        public bool Es_Portada { get; set; } = false;

        public Propiedad Propiedad { get; set; } = null!;
    }
}