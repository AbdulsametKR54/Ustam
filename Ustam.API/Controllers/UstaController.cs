using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Application.DTOs;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UstaController : ControllerBase
    {
        private readonly IUstaService _ustaService;
        public UstaController(IUstaService ustaService)
        {
            _ustaService = ustaService;
        }

        // GET: api/usta
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ustalar = await _ustaService.GetAllAsync();
            return Ok(ustalar);
        }

        // GET: api/usta/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usta = await _ustaService.GetByIdAsync(id);
            if (usta == null)
                return NotFound();
            return Ok(usta);
        }

        // POST: api/usta
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Usta usta)
        {
            await _ustaService.AddAsync(usta);
            return Ok("Usta başarıyla eklendi.");
        }

        // PUT: api/usta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UstaDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID uyuşmuyor.");

            var existingUsta = await _ustaService.GetByIdAsync(id);
            if (existingUsta == null)
                return NotFound("Usta bulunamadı.");

            await _ustaService.UpdateAsync(dto);

            return Ok("Usta başarıyla güncellendi.");
        }



        // POST: api/usta/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            await _ustaService.DeleteAsync(id);
            return Ok("Usta başarıyla silindi.");
        }

        // GET: api/usta/ara
        [HttpGet("ara")]
        public async Task<IActionResult> Ara([FromQuery] string? sehir, [FromQuery] string? meslek, [FromQuery] string? adSoyad)
        {
            var ustalar = await _ustaService.AraAsync(sehir, meslek, adSoyad);
            return Ok(ustalar);
        }

        // GET: api/usta/kullanici/5
        [HttpGet("kullanici/{kullaniciId}")]
        public async Task<IActionResult> GetByKullaniciId(int kullaniciId)
        {
            var usta = await _ustaService.GetByKullaniciIdAsync(kullaniciId);
            if (usta == null)
                return NotFound("Usta bilgisi bulunamadı.");

            return Ok(usta);
        }

    }
}
