using Microsoft.AspNetCore.Identity;

namespace Progetto_Venerdi.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Biglietto> Biglietti { get; set; } = new List<Biglietto>();
    }
}
