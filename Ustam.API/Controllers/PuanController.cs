using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PuanController : ControllerBase
    {
        private readonly IPuanService _puanService;

        public PuanController(IPuanService puanService)
        {
            _puanService = puanService;
        }

        // Tüm puanları getir
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var puanlar = await _puanService.GetAllAsync();
            return Ok(puanlar);
        }

        // Belirli bir puanı getir
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var puan = await _puanService.GetByIdAsync(id);
            if (puan == null)
                return NotFound("Puan bulunamadı.");
            return Ok(puan);
        }

        // Belirli bir usta ve kullanıcıya ait puanı getir
        [HttpGet("by-usta/{ustaId}/kullanici/{kullaniciId}")]
        public async Task<IActionResult> GetByUstaAndKullanici(int ustaId, int kullaniciId)
        {
            var puan = await _puanService.GetByUstaAndKullaniciAsync(ustaId, kullaniciId);
            if (puan == null)
                return NotFound("Puan bulunamadı.");

            // Eğer dönüştürme gerekiyorsa DTO'ya dönüştür
            var puanDto = new PuanDto
            {
                Id = puan.Id,
                UstaId = puan.UstaId,
                KullaniciId = puan.KullaniciId,
                Temizlik = puan.Temizlik,
                Davranis = puan.Davranis,
                Fiyat = puan.Fiyat,
                Yorum = puan.Yorum,
                Tarih = puan.Tarih
            };

            return Ok(puanDto);
        }


        // Belirli bir ustaya yapılan tüm yorumları getir
        [HttpGet("usta/{ustaId}/yorumlar")]
        public async Task<IActionResult> GetYorumlarByUstaId(int ustaId)
        {
            var yorumlar = await _puanService.GetYorumlarByUstaIdAsync(ustaId);
            return Ok(yorumlar);
        }



        // Yeni puan ekle
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] PuanDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var puan = new Puan
            {
                Id = 0, // ya da hiç set etme
                KullaniciId = dto.KullaniciId,
                UstaId = dto.UstaId,
                Temizlik = dto.Temizlik,
                Davranis = dto.Davranis,
                Fiyat = dto.Fiyat,
                Yorum = dto.Yorum,
                Tarih = DateTime.Now // burada sistem zamanı kullan
            };

            await _puanService.AddAsync(puan);
            return Ok("Puan başarıyla eklendi.");
        }



        // Puan güncelle
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Puan puan)
        {
            if (puan == null || puan.Id != id)
                return BadRequest("Geçersiz puan bilgisi.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var mevcutPuan = await _puanService.GetByIdAsync(id);
            if (mevcutPuan == null)
                return NotFound("Güncellenecek puan bulunamadı.");

            await _puanService.UpdateAsync(puan);
            return Ok("Puan başarıyla güncellendi.");
        }


        // Puan sil
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _puanService.DeleteAsync(id);
            return Ok("Puan başarıyla silindi.");
        }
    }
}
