namespace Progetto_Venerdi.Models.DTOs
{
    public class ArtistaDto
    {
        public int ArtistaId { get; set; }
        public string Nome { get; set; } = null!;
        public string Genere { get; set; } = null!;
        public string Biografia { get; set; } = null!;
    }
}
