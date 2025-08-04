using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;

namespace Ustam.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class IllerController : ControllerBase
    {
        private readonly IIlService _ilService;

        public IllerController(IIlService ilService)
        {
            _ilService = ilService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Il>>> GetAll()
        {
            var iller = await _ilService.GetAllIllerAsync();
            return Ok(iller);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Il>> GetById(int id)
        {
            var il = await _ilService.GetIlByIdAsync(id);
            if (il == null)
                return NotFound();

            return Ok(il);
        }
    }
}
