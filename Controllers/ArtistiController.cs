using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Models.Entities;
using Progetto_Venerdi.Services.Interfaces;

namespace Progetto_Venerdi.Controllers
{
    [ApiController]
    [Route("api/artisti")]
    public class ArtistiController : ControllerBase
    {
        private readonly IArtistaService _service;

        public ArtistiController(IArtistaService service)
        {
            _service = service;
        }

        // GET ALL (PUBBLICO)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Errore nel recupero degli artisti",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // CREATE (ADMIN)
        [Authorize(Roles = "Amministratore")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ArtistaDto dto)
        {
            try
            {
                var artista = new Artista
                {
                    Nome = dto.Nome,
                    Genere = dto.Genere,
                    Biografia = dto.Biografia
                };

                var result = await _service.CreateAsync(artista);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Errore nella creazione dell'artista",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // UPDATE (ADMIN)
        [Authorize(Roles = "Amministratore")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ArtistaDto dto)
        {
            try
            {
                var artista = await _service.GetByIdAsync(id);
                if (artista == null)
                    return NotFound("Artista non trovato");

                artista.Nome = dto.Nome;
                artista.Genere = dto.Genere;
                artista.Biografia = dto.Biografia;

                await _service.UpdateAsync(artista);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Errore nell'aggiornamento dell'artista",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        // DELETE (ADMIN)
        [Authorize(Roles = "Amministratore")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Errore nella cancellazione dell'artista",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
