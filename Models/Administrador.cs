using System.ComponentModel.DataAnnotations;

namespace APPVVideoclub.Models
{
    public class Administrador
    {
        public int AdministradorId { get; set; }

        [Required]
        public string Nombre { get; set; }
    }
}
