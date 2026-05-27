namespace TUcasita_Backend.Models
{
    public class FotoDto
    {
        public int Id_Propiedad { get; set; }
        public string Url_Imagen { get; set; } = string.Empty;
        public bool Es_Portada { get; set; } = false;
    }
}