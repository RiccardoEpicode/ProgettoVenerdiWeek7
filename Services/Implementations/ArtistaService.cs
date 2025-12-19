using Microsoft.EntityFrameworkCore;
using Progetto_Venerdi.Data;
using Progetto_Venerdi.Models.Entities;
using Progetto_Venerdi.Services.Interfaces;

namespace Progetto_Venerdi.Services.Implementations
{
    public class ArtistaService : IArtistaService
    {
        private readonly AppDbContext _db;

        public ArtistaService(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<Artista>> GetAllAsync() =>
            _db.Artisti.ToListAsync();

        public Task<Artista?> GetByIdAsync(int id) =>
            _db.Artisti.FindAsync(id).AsTask();

        public async Task<Artista> CreateAsync(Artista artista)
        {
            _db.Artisti.Add(artista);
            await _db.SaveChangesAsync();
            return artista;
        }

        public async Task UpdateAsync(Artista artista)
        {
            _db.Artisti.Update(artista);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var a = await GetByIdAsync(id);
            if (a != null)
            {
                _db.Artisti.Remove(a);
                await _db.SaveChangesAsync();
            }
        }
    }
}
