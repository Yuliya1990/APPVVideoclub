using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.Models
{
    public class Socio
    {
        public int SocioId { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public int Edad { get; set; }

        public ICollection<Alquiler> Alquileres { get; set; }
    }
}
