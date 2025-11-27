namespace APPVVideoclub.Models
{
    public class AlquilerPelicula
    {
        public int AlquilerPeliculaId { get; set; }

        public int AlquilerId { get; set; }
        public Alquiler Alquiler { get; set; }

        public int PeliculaId { get; set; }
        public Pelicula Pelicula { get; set; }
    }
}
