using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SablonController : ControllerBase
    {
        private readonly SablonService _service;

        public SablonController(SablonService service)
        {
            _service = service;
        }

        [HttpGet("list/{personelId}")]
        public async Task<IActionResult> GetList(int personelId)
        {
            return Ok(await _service.GetSablonlarAsync(personelId));
        }

        [HttpPost("kaydet")]
        public async Task<IActionResult> Kaydet([FromBody] RaporSablonDto_aip6 model)
        {
            await _service.KaydetAsync(model);
            return Ok();
        }

        [HttpPost("sil/{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            await _service.SilAsync(id);
            return Ok();
        }

        // Bu endpoint'e gerek yok, merge işlemini Client'ta string replace ile değil
        // Server'dan hazır html isteyerek de yapabiliriz ama
        // Client tarafında şablonu alıp replace yapmak daha hızlıdır. 
        // O yüzden şablon listesini çekip Client'ta birleştireceğiz.
    }
}
