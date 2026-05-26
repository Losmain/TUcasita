using System.ComponentModel.DataAnnotations;

namespace TUcasita_Backend.Models
{
    public class Propiedad
    {
        [Key] public int Id_Propiedad { get; set; }
        public int Id_Propietario { get; set; }
        public int Id_Ciudad { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public decimal Precio_Mensual { get; set; }
        public int Capacidad_Huespedes { get; set; }

        public Usuario Propietario { get; set; } = null!;
        public Ciudad Ciudad { get; set; } = null!;
        public ICollection<Foto> Fotos { get; set; } = [];
        public ICollection<Reserva> Reservas { get; set; } = [];
        public ICollection<PropiedadComodidad> PropiedadComodidades { get; set; } = [];
    }
}