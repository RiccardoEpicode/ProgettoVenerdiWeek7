using Microsoft.EntityFrameworkCore;
using Progetto_Venerdi.Data;
using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Models.Entities;
using Progetto_Venerdi.Services.Interfaces;

namespace Progetto_Venerdi.Services.Implementations
{
    public class BigliettoService : IBigliettoService
    {
        private readonly AppDbContext _db;

        public BigliettoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task AcquistaAsync(int eventoId, string userId, int quantita)
        {
            for (int i = 0; i < quantita; i++)
            {
                _db.Biglietti.Add(new Biglietto
                {
                    EventoId = eventoId,
                    UserId = userId,
                    DataAcquisto = DateTime.UtcNow
                });
            }

            await _db.SaveChangesAsync();
        }

        public async Task<List<BigliettoDto>> GetByUserAsync(string userId)
        {
            return await _db.Biglietti
                .Include(b => b.Evento)
                .Where(b => b.UserId == userId)
                .Select(b => new BigliettoDto
                {
                    BigliettoId = b.BigliettoId,
                    DataAcquisto = b.DataAcquisto,
                    EventoId = b.EventoId,
                    TitoloEvento = b.Evento.Titolo,
                    Luogo = b.Evento.Luogo,
                    DataEvento = b.Evento.Data
                })
                .ToListAsync();
        }

        public async Task<List<BigliettoDto>> GetAllAsync()
        {
            return await _db.Biglietti
                .Include(b => b.Evento)
                .Select(b => new BigliettoDto
                {
                    BigliettoId = b.BigliettoId,
                    DataAcquisto = b.DataAcquisto,
                    EventoId = b.EventoId,
                    TitoloEvento = b.Evento.Titolo,
                    Luogo = b.Evento.Luogo,
                    DataEvento = b.Evento.Data
                })
                .ToListAsync();
        }
    }
}
