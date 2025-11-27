using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.Models
{
    public class Pelicula
    {
        public int PeliculaId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Director { get; set; }

        [Required]
        public DateTime FechaEstreno { get; set; }

        [Required]
        public decimal PrecioAlquiler { get; set; }

        public int VideoclubId { get; set; }
        public Videoclub Videoclub { get; set; }
    }
}
