namespace APPVVideoclub.DTOs
{
    public class CreatePeliculaDto
    {
        public string Nombre { get; set; }
        public string? Director { get; set; }
        public DateTime FechaEstreno { get; set; }
        public decimal PrecioAlquiler { get; set; }
        public int VideoclubId { get; set; }
    }
}
