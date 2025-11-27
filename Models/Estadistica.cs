namespace APPVVideoclub.Models
{
    public class Estadistica
    {
        public int EstadisticaId { get; set; }

        public int SocioId { get; set; }
        public Socio Socio { get; set; }

        public int Anio { get; set; }
        public int Mes { get; set; }

        public DateTime FechaCreacion { get; set; }

        public decimal TotalGastado { get; set; }
    }
}
