namespace Progetto_Venerdi.Models.DTOs
{
    public class EventoDto
    {
        public int EventoId { get; set; }

        public string Titolo { get; set; } = null!;

        public DateTime Data { get; set; }

        public string Luogo { get; set; } = null!;

        public int ArtistaId { get; set; }

        public string? ArtistaNome { get; set; }
    }
}
