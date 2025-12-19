using Microsoft.EntityFrameworkCore;
using Progetto_Venerdi.Data;
using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Models.Entities;
using Progetto_Venerdi.Services.Interfaces;

namespace Progetto_Venerdi.Services.Implementations
{
    public class EventoService : IEventoService
    {
        private readonly AppDbContext _db;

        public EventoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<EventoDto>> GetAllAsync()
        {
            return await _db.Eventi
                .Include(e => e.Artista)
                .Select(e => new EventoDto
                {
                    EventoId = e.EventoId,
                    Titolo = e.Titolo,
                    Data = e.Data,
                    Luogo = e.Luogo,
                    ArtistaNome = e.Artista!.Nome
                })
                .ToListAsync();
        }

        public Task<Evento?> GetByIdAsync(int id) =>
            _db.Eventi
               .Include(e => e.Artista)
               .FirstOrDefaultAsync(e => e.EventoId == id);

        public async Task<Evento> CreateAsync(Evento evento)
        {
            _db.Eventi.Add(evento);
            await _db.SaveChangesAsync();
            return evento;
        }

        public async Task UpdateAsync(Evento evento)
        {
            _db.Eventi.Update(evento);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var e = await GetByIdAsync(id);
            if (e != null)
            {
                _db.Eventi.Remove(e);
                await _db.SaveChangesAsync();
            }
        }
    }
}
