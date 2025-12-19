using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Models.Entities;

namespace Progetto_Venerdi.Services.Interfaces
{
    public interface IEventoService
    {
        Task<List<EventoDto>> GetAllAsync();
        Task<Evento?> GetByIdAsync(int id);
        Task<Evento> CreateAsync(Evento evento);
        Task UpdateAsync(Evento evento);
        Task DeleteAsync(int id);
    }
}
