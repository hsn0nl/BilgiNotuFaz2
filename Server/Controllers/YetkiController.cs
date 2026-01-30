using Microsoft.AspNetCore.Mvc;
using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YetkiController : ControllerBase
    {
        private readonly YetkiService _service;

        public YetkiController(YetkiService service)
        {
            _service = service;
        }

        // Personel Listesi
        [HttpPost("personel-listesi")]
        public async Task<IActionResult> GetPersonelListesi([FromBody] object empty)
        {
            return Ok(await _service.GetPersonelListesiAsync());
        }

        // Personel Yetkileri
        [HttpPost("personel-yetkiler")]
        public async Task<IActionResult> GetPersonelYetkiler([FromBody] IdRequest_aip6 request)
        {
            return Ok(await _service.GetYetkilerByPersonelIdAsync(request.Id));
        }

        // Personel Yetki Güncelleme
        [HttpPost("personel-guncelle")]
        public async Task<IActionResult> PersonelGuncelle([FromBody] PersonelYetkiUpdateRequest_aip6 request)
        {
            await _service.PersonelYetkileriGuncelleAsync(request);
            return Ok();
        }
    }
}