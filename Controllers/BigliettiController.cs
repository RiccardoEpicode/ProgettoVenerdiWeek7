using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Progetto_Venerdi.Models.DTOs;
using Progetto_Venerdi.Services.Interfaces;
using System.Security.Claims;

namespace Progetto_Venerdi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BigliettiController : ControllerBase
    {
        private readonly IBigliettoService _service;

        public BigliettiController(IBigliettoService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Acquista(AcquistoBigliettoDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            await _service.AcquistaAsync(dto.EventoId, userId, dto.Quantita);
            return Ok();
        }

        [Authorize]
        [HttpGet("miei")]
        public async Task<IActionResult> Miei()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            return Ok(await _service.GetByUserAsync(userId));
        }

        [Authorize(Roles = "Amministratore")]
        [HttpGet]
        public async Task<IActionResult> Tutti() =>
            Ok(await _service.GetAllAsync());
    }
}
