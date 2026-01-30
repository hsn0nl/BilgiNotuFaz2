using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonelController : ControllerBase
    {
        private readonly PersonelService _personelService;

        public PersonelController(PersonelService personelService)
        {
            _personelService = personelService;
        }

        // POST kullanıyoruz (GET değil!)
        [HttpPost("list")]
        public async Task<IActionResult> GetPersonelList([FromBody] PersonelFiltreRequest_aip6 request)
        {
            var result = await _personelService.PersonelListesiGetirAsync(request);
            return Ok(result);
        }

        [HttpPut("guncelle")]
        public async Task<IActionResult> UpdatePersonel([FromBody] PersonelEditDto_aip6 model)
        {
            var sonuc = await _personelService.PersonelGuncelleAsync(model);

            if (sonuc == null) return NotFound("Personel bulunamadı.");
            return Ok(sonuc);
        }

        // Düzenleme ekranını doldurmak için tekil getirme
        [HttpPost("getir")]
        public async Task<IActionResult> GetPersonelById([FromBody] IdRequest_aip6 request)
        {
            // Servisteki metot aynı kalabilir, sadece çağırma şeklimiz değişti
            var personelDto = await _personelService.PersonelEditGetirAsync(request.Id);

            if (personelDto == null) return NotFound("Personel bulunamadı.");

            return Ok(personelDto);
        }

        [HttpPost("amirlikler")]
        public async Task<IActionResult> GetAmirlikler([FromBody] object empty)
        {
            // Dropdown verisi olduğu için parametreye gerek yok
            return Ok(await _personelService.TumAmirlikleriGetirAsync());
        }
    }
}