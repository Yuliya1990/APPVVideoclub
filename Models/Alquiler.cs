using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.Models
{
    public class Alquiler
    {
        public int AlquilerId { get; set; }

        public int SocioId { get; set; }
        public Socio Socio { get; set; }

        [Required]
        public DateTime FechaRecogida { get; set; }

        [Required]
        public DateTime FechaDevolucion { get; set; }

        public decimal TotalPagar { get; set; }

        public ICollection<AlquilerPelicula> Peliculas { get; set; }
    }
}
