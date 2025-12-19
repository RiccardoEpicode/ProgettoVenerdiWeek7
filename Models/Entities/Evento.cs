using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Progetto_Venerdi.Models.Entities
{
    public class Evento
    {
        [Key]
        public int EventoId { get; set; }

        public string Titolo { get; set; } = null!;
        public DateTime Data { get; set; }
        public string Luogo { get; set; } = null!;

        public int ArtistaId { get; set; }

        [ForeignKey(nameof(ArtistaId))]
        public Artista Artista { get; set; } = null!;

        public ICollection<Biglietto> Biglietti { get; set; } = new List<Biglietto>();
    }
}
