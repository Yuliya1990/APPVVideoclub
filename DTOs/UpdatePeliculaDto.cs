using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.DTOs
{
    public class UpdatePeliculaDto
    {
        [Required]
        public string Nombre { get; set; }

        public string? Director { get; set; }

        [Required]
        public DateTime FechaEstreno { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "El precio de alquiler debe ser mayor o igual a 0")]
        public decimal PrecioAlquiler { get; set; }

        [Required]
        public int VideoclubId { get; set; }
    }
}
