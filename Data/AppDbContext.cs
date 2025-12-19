using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Progetto_Venerdi.Models.Entities;

namespace Progetto_Venerdi.Data
{
    public class AppDbContext
        : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Artista> Artisti { get; set; } = null!;
        public DbSet<Evento> Eventi { get; set; } = null!;
        public DbSet<Biglietto> Biglietti { get; set; } = null!;
    }
}
