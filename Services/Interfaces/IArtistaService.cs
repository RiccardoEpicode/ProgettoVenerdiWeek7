using Progetto_Venerdi.Models.Entities;

namespace Progetto_Venerdi.Services.Interfaces
{
    public interface IArtistaService
    {
        Task<List<Artista>> GetAllAsync();
        Task<Artista?> GetByIdAsync(int id);
        Task<Artista> CreateAsync(Artista artista);
        Task UpdateAsync(Artista artista);
        Task DeleteAsync(int id);
    }
}
