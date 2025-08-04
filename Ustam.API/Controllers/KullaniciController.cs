using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciController : ControllerBase
    {

        private readonly IKullaniciService _kullaniciService;
        public KullaniciController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }

        // GET: api/kullanici
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var kullanicilar = await _kullaniciService.GetAllAsync();
            return Ok(kullanicilar);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? isim, [FromQuery] string? meslek, [FromQuery] bool? durum)
        {
            var kullanicilar = await _kullaniciService.GetAllAsync(durum);

            if (!string.IsNullOrWhiteSpace(isim))
                kullanicilar = kullanicilar.Where(k => k.AdSoyad.Contains(isim, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrWhiteSpace(meslek))
                kullanicilar = kullanicilar.Where(k => k.Rol.Contains(meslek, StringComparison.OrdinalIgnoreCase)).ToList();

            return Ok(kullanicilar);
        }


        // GET: api/kullanici/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kullanici = await _kullaniciService.GetByIdAsync(id);
            if (kullanici == null)
                return NotFound();
            return Ok(kullanici);
        }

        // POST: api/kullanici
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Kullanici kullanici)
        {
            await _kullaniciService.AddAsync(kullanici);
            return Ok("Kullanıcı başarıyla eklendi.");
        }

        // POST: api/kullanici
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Kullanici kullanici)
        {
            await _kullaniciService.UpdateAsync(kullanici);
            return Ok("Kullanıcı başarıyla güncellendi.");
        }

        // PUT: api/kullanici/durum
        [HttpPut("durum")]
        public async Task<IActionResult> DurumGuncelle([FromBody] DurumGuncelleModel model)
        {
            var kullanici = await _kullaniciService.GetByIdAsync(model.Id);
            if (kullanici == null)
                return NotFound("Kullanıcı bulunamadı.");

            kullanici.IsActive = model.IsActive;
            await _kullaniciService.UpdateAsync(kullanici);

            return Ok($"Kullanıcı {(model.IsActive ? "aktifleştirildi" : "pasifleştirildi")}.");
        }

        public class DurumGuncelleModel
        {
            public int Id { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
