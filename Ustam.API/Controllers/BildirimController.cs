using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.Interfaces;

namespace Ustam.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BildirimController : ControllerBase
    {
        private readonly IBildirimService _bildirimService;

        public BildirimController(IBildirimService bildirimService)
        {
            _bildirimService = bildirimService;
        }

        [HttpGet("{kullaniciId}")]
        public async Task<IActionResult> GetBildirimler(int kullaniciId)
        {
            var bildirimler = await _bildirimService.GetBildirimlerAsync(kullaniciId);
            return Ok(bildirimler);
        }

        [HttpPost("okundu/{id}")]
        public async Task<IActionResult> BildirimOkundu(int id)
        {
            await _bildirimService.BildirimOkunduYapAsync(id);
            return Ok();
        }
    }
}
