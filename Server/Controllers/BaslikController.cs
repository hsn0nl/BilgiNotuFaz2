using Microsoft.AspNetCore.Mvc;
using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaslikController : ControllerBase
    {
        private readonly BaslikService _service;

        public BaslikController(BaslikService service)
        {
            _service = service;
        }

        [HttpPost("list")]
        public async Task<IActionResult> Listele([FromBody] BaslikListeRequest_aip6 request)
        {
            return Ok(await _service.ListeleAsync(request));
        }

        [HttpPost("kaydet")]
        public async Task<IActionResult> Kaydet([FromBody] BaslikDto_aip6 model)
        {
            return Ok(await _service.KaydetAsync(model));
        }

        [HttpPost("sil")]
        public async Task<IActionResult> Sil([FromBody] IdRequest_aip6 request) // IdRequest'i ortak kullanabiliriz veya IdRequest_aip6 yapabilirsin
        {
            await _service.SilAsync(request.Id);
            return Ok();
        }
    }
}