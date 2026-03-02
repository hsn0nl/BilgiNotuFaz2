using Microsoft.AspNetCore.Mvc;
using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArsivController : ControllerBase
    {
        private readonly ArsivService _arsivService;

        public ArsivController(ArsivService arsivService)
        {
            _arsivService = arsivService;
        }

        [HttpPost("yukle")]
        public async Task<IActionResult> Yukle([FromForm] IFormFile dosya, [FromForm] string baslik, [FromForm] int personelId)
        {
            if (dosya == null || dosya.Length == 0)
                return BadRequest("Dosya seçilmedi.");

            try
            {
                await _arsivService.ArsivBelgeYukleAsync(dosya, baslik, personelId);
                return Ok(new { Message = "Belge tarandı, metinler çıkarıldı ve arşive kaydedildi." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "OCR Hatası: " + ex.Message);
            }
        }

        [HttpPost("ara")] // <--- ARTIK POST OLDU
        public async Task<IActionResult> Ara([FromBody] ArsivAramaKriterleriDto kriter)
        {
            // Gelen kriter null ise veya boşsa önlem alalım
            var kelime = kriter?.AramaKelimesi ?? "";

            // Servisimiz hala string bekliyor, onu değiştirmemize gerek yok
            var sonuc = await _arsivService.ArsivAraAsync(kelime);

            return Ok(sonuc);
        }

        [HttpGet("arsiv-belge-sayisi")]
        public async Task<IActionResult> GetArsivBelgeSayisi()
        {
            var count = await _arsivService.GetArsivBelgeSayisiAsync();
            return Ok(count);
        }
    }
}