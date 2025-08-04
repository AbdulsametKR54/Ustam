using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.Dtos;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;
using Ustam.Infrastructure.Services;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TalepController : ControllerBase
    {
        private readonly ITalepService _talepService;
        private readonly IBildirimService _bildirimService;
        private readonly UstamDbContext _ustamDb;
        public TalepController(ITalepService talepService, IBildirimService bildirimService,UstamDbContext ustamDb)
        {
            _talepService = talepService;
            _bildirimService = bildirimService;
            _ustamDb = ustamDb;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var talepler = await _talepService.GetAllAsync();
            return Ok(talepler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var talep = await _talepService.GetByIdAsync(id);
            if (talep == null)
                return NotFound();
            return Ok(talep);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TalepDto dto)
        {
            await _talepService.AddAsync(dto);

            // 1. Müşteriye bildirim gönder
            await _bildirimService.BildirimEkleAsync(
                dto.KullaniciId,
                "Tebrikler! Talebiniz oluşturuldu. 🎉"
            );

            // 2. Ustaya bildirim gönder
            // Usta'yı DbContext üzerinden çek
            var usta = await _ustamDb.Ustalar.FirstOrDefaultAsync(u => u.Id == dto.UstaId);

            if (usta != null)
            {
                await _bildirimService.BildirimEkleAsync(
                    usta.KullaniciId, // ✅ Doğru Kullanıcıya gönder
                    "Yeni bir randevu talebi aldınız! 📩"
                );
            }

            return Ok("Talep başarıyla eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] TalepDto dto)
        {
            await _talepService.UpdateAsync(dto);
            return Ok("Talep başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _talepService.DeleteAsync(id);
            return Ok("Talep başarıyla silindi.");
        }

        [HttpPost("onayla/{id}")]
        public async Task<IActionResult> Onayla(int id)
        {
            var talep = await _ustamDb.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            talep.Durum = "Onaylandı";
            await _ustamDb.SaveChangesAsync();

            // Müşteriye bildirim gönder (isteğe bağlı)
            await _bildirimService.BildirimEkleAsync(
                talep.KullaniciId,
                "Talebiniz usta tarafından onaylandı. ✅"
            );

            return Ok("Talep onaylandı.");
        }

        [HttpPost("reddet/{id}")]
        public async Task<IActionResult> Reddet(int id)
        {
            var talep = await _ustamDb.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            talep.Durum = "Reddedildi";
            await _ustamDb.SaveChangesAsync();

            // Müşteriye bildirim gönder (isteğe bağlı)
            await _bildirimService.BildirimEkleAsync(
                talep.KullaniciId,
                "Üzgünüz, talebiniz reddedildi. ❌"
            );

            return Ok("Talep reddedildi.");
        }

        [HttpGet("usta-talepleri/{kullaniciId}")]
        public async Task<IActionResult> GetTaleplerByUstaKullaniciId(int kullaniciId)
        {
            var usta = await _ustamDb.Ustalar.FirstOrDefaultAsync(u => u.KullaniciId == kullaniciId);

            if (usta == null)
                return NotFound("Usta bulunamadı.");

            var talepler = await _ustamDb.Talepler
                .Include(t=>t.Kullanici)
                .Where(t => t.UstaId == usta.Id)
                .Select(t => new TalepDto
                {
                    Id = t.Id,
                    KullaniciId = t.KullaniciId,
                    Durum = t.Durum,
                    MusteriAdSoyad=t.Kullanici.AdSoyad,
                    Tarih=t.Tarih
                })
                .ToListAsync();

            return Ok(talepler);
        }

        [HttpGet("usta/{kullaniciId}/takvim")]
        public async Task<IActionResult> GetTakvimIcinRandevular(int kullaniciId)
        {
            var usta = await _ustamDb.Ustalar.FirstOrDefaultAsync(u => u.KullaniciId == kullaniciId);

            if (usta == null)
                return NotFound("Usta bulunamadı.");

            var randevular = await _ustamDb.Talepler
                .Include(t => t.Kullanici)
                .Where(t => t.UstaId == usta.Id) 
                //&& t.Durum == "Onaylandı")
                .Select(t => new TalepDto
                {
                    Id = t.Id,
                    KullaniciId = t.KullaniciId,
                    UstaId = t.UstaId,
                    MusteriAdSoyad = t.Kullanici.AdSoyad,
                    Aciklama = t.Aciklama,
                    Tarih = t.Tarih,
                    Durum = t.Durum
                })
                .ToListAsync();

            return Ok(randevular);
        }

        [HttpPut("{id}/durum")]
        public async Task<IActionResult> DurumGuncelle(int id, [FromBody] TalepDto guncelTalep)
        {
            var talep = await _ustamDb.Talepler.FindAsync(id);
            if (talep == null)
                return NotFound();

            talep.Durum = guncelTalep.Durum;
            await _ustamDb.SaveChangesAsync();
            return NoContent();
        }


    }
}
