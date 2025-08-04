using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ustam.Application.Interfaces;
using Ustam.Domain.Entities;

namespace Ustam.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class IlceController : ControllerBase
    {
        private readonly IIlceService _ilceService;

        public IlceController(IIlceService ilceService)
        {
            _ilceService = ilceService;
        }

        // GET: api/ilce
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ilce>>> GetAllIlceler()
        {
            var ilceler = await _ilceService.GetAllIlcelerAsync();
            return Ok(ilceler);
        }

        // GET: api/ilce/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ilce>> GetIlceById(int id)
        {
            var ilce = await _ilceService.GetIlceByIdAsync(id);
            if (ilce == null)
                return NotFound();
            return Ok(ilce);
        }

        // GET: api/ilce/byil/1
        [HttpGet("byil/{ilId}")]
        public async Task<ActionResult<IEnumerable<Ilce>>> GetIlcelerByIlId(int ilId)
        {
            var ilceler = await _ilceService.GetIlcelerByIlIdAsync(ilId);
            return Ok(ilceler);
        }
    }
}
