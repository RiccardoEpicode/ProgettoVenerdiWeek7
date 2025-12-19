using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Models.Entities;
using Progetto_Venerdi.Services.Interfaces;

namespace Progetto_Venerdi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventiController : ControllerBase
    {
        private readonly IEventoService _service;

        public EventiController(IEventoService service)
        {
            _service = service;
        }

        // PUBBLICO
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // ADMIN
        [Authorize(Roles = "Amministratore")]
        [HttpPost]
        public async Task<IActionResult> Create(EventoDto dto)
        {
            var e = new Evento
            {
                Titolo = dto.Titolo,
                Data = dto.Data,
                Luogo = dto.Luogo,
                ArtistaId = dto.ArtistaId
            };

            return Ok(await _service.CreateAsync(e));
        }

        // ADMIN
        [Authorize(Roles = "Amministratore")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EventoDto dto)
        {
            var e = await _service.GetByIdAsync(id);
            if (e == null) return NotFound();

            e.Titolo = dto.Titolo;
            e.Data = dto.Data;
            e.Luogo = dto.Luogo;
            e.ArtistaId = dto.ArtistaId;

            await _service.UpdateAsync(e);
            return NoContent(); 
        }

        // ADMIN
        [Authorize(Roles = "Amministratore")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
