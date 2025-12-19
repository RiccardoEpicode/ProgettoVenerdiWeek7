using Progetto_Venerdi.Models.DTOs;

namespace Progetto_Venerdi.Services.Interfaces
{
    public interface IBigliettoService
    {
        Task AcquistaAsync(int eventoId, string userId, int quantita);
        Task<List<BigliettoDto>> GetByUserAsync(string userId);
        Task<List<BigliettoDto>> GetAllAsync();
    }
}
