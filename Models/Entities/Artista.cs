using System.ComponentModel.DataAnnotations;

namespace Progetto_Venerdi.Models.Entities
{
    public class Artista
    {
        [Key]
        public int ArtistaId { get; set; }

        [Required]
        public string Nome { get; set; } = null!;

        public string Genere { get; set; } = null!;

        public string Biografia { get; set; } = null!;

        public ICollection<Evento> Eventi { get; set; } = new List<Evento>();
    }
}
