using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;
using Ustam.Infrastructure.Data;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UstaBasvuruController : ControllerBase
    {
        private readonly IUstaBasvuruService _service;
        private readonly UstamDbContext _context; 
        private readonly IBildirimService _bildirimService;

        public UstaBasvuruController(IUstaBasvuruService service,UstamDbContext context, IBildirimService bildirimService)
        {
            _service = service;
            _context = context;
            _bildirimService = bildirimService;
        }

        // GET: api/UstaBasvuru
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var basvurular = await _context.UstaBasvurular
                    .Include(b => b.Kullanici)
                    .ToListAsync();

                return Ok(basvurular);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu hatası: {ex.Message}");
            }
        }


        // GET: api/UstaBasvurucu/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var basvuru = await _service.GetByIdAsync(id);
            if (basvuru == null)
                return NotFound();
            
            return Ok(basvuru);
        }

        // POST: api/UstaBasvuru
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UstaBasvuruRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var basvuru = new UstaBasvuru
            {
                KullaniciId = request.KullaniciId,
                Meslek = request.Meslek,
                Sehir = request.Sehir,
                Ilce = request.Ilce,
                Telefon = request.Telefon,
                Aciklama = request.Aciklama,
                Durum = "Bekliyor",
                BasvuruTarihi = DateTime.Now
            };

            var result = await _service.CreateAsync(basvuru);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        // PUT: api/UstaBasvuru/5/durum
        [HttpPut("{id}/durum")]
        public async Task<IActionResult> PutDurum(int id, [FromBody] string yeniDurum)
        {
            var basvuru = await _context.UstaBasvurular
                .Include(b => b.Kullanici)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (basvuru == null)
                return NotFound();

            basvuru.Durum = yeniDurum;
            _context.UstaBasvurular.Update(basvuru);
            await _context.SaveChangesAsync();

            if (yeniDurum == "Onaylı")
            {
                // Daha önce eklenmiş mi kontrol et
                var ustaVarMi = await _context.Ustalar
                    .AnyAsync(u => u.KullaniciId == basvuru.KullaniciId);

                if (!ustaVarMi)
                {
                    var yeniUsta = new Usta
                    {
                        KullaniciId = basvuru.KullaniciId,
                        AdSoyad = basvuru.Kullanici.AdSoyad,
                        Telefon = basvuru.Telefon,
                        Sehir = basvuru.Sehir,
                        Ilce = basvuru.Ilce,
                        Meslek = basvuru.Meslek
                    };

                    _context.Ustalar.Add(yeniUsta);
                    await _context.SaveChangesAsync();
                }        
                // ✅ Bildirim gönder
                await _bildirimService.BildirimEkleAsync(
                    basvuru.KullaniciId,
                    "Tebrikler! Usta başvurunuz onaylandı 🎉"
                );
            }

            return NoContent();
        }


        // DELETE: api/UstaBasvuru/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        // GET: api/ustabavuru/onaylikontrol/5
        [HttpGet("onaylikontrol/{kullaniciId}")]
        public async Task<IActionResult> BasvuruOnayliMi(int kullaniciId)
        {
            var basvuru = await _context.UstaBasvurular
                .FirstOrDefaultAsync(b => b.KullaniciId == kullaniciId && b.Durum == "Onaylı");

            return Ok(basvuru != null); // true dönerse onaylıdır
        }

    }
}
