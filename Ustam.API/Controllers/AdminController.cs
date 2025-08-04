using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.DTOs;
using Ustam.Application.Interfaces;

namespace Ustam.API.Controllers
{
    [Authorize(Roles="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("istatistikler")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            try
            {
                var result = new DashboardStatsDto
                {
                    ToplamKullanici = await _adminService.GetToplamKullaniciSayisiAsync(),
                    AktifKullanici = await _adminService.GetAktifKullaniciSayisiAsync(),
                    PasifKullanici = await _adminService.GetPasifKullaniciSayisiAsync(),
                    ToplamUsta = await _adminService.GetUstaSayisiAsync(),
                    BekleyenUstaBasvuru = await _adminService.GetBekleyenUstaBasvuruAsync(),
                    ToplamTalep = await _adminService.GetToplamTalepSayisiAsync(),
                    OrtalamaPuan = await _adminService.GetOrtalamaPuanAsync()
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Geliştirici hatayı burada görsün
                Console.WriteLine("HATA: " + ex.Message);
                return StatusCode(500, "Sunucu hatası: " + ex.Message);
            }
        }
    }
}
