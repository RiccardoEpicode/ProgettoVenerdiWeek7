using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Progetto_Venerdi.Models.Entities
{
    public class Biglietto
    {
        [Key]
        public int BigliettoId { get; set; }

        public DateTime DataAcquisto { get; set; }

        public int EventoId { get; set; }

        [ForeignKey(nameof(EventoId))]
        public Evento Evento { get; set; } = null!;

        public string UserId { get; set; } = null!;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser User { get; set; } = null!;
    }
}
