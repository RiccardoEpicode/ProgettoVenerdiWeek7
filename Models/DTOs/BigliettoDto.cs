namespace Progetto_Venerdi.Models.DTOs
{
    public class BigliettoDto
    {
        public int BigliettoId { get; set; }
        public DateTime DataAcquisto { get; set; }

        public int EventoId { get; set; }
        public string TitoloEvento { get; set; } = null!;
        public string Luogo { get; set; } = null!;
        public DateTime DataEvento { get; set; }
    }
}
