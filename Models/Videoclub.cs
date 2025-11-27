using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.Models
{
    public class Videoclub
    {
        public int VideoclubId { get; set; }

        [Required]
        public string NombreGerente { get; set; }

        [Required]
        public string Ciudad { get; set; }

        [Required]
        public string Calle { get; set; }

        [Required, StringLength(5)]
        public string CodigoPostal { get; set; }

        public ICollection<Pelicula> Peliculas { get; set; }
    }
}

