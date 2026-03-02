using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly PersonelService _personelService;
        private readonly BilgiNotuDBContext_aip6 _context; // EKSİK OLAN KISIM 1: Tanımlama
        public AuthController(PersonelService personelService, BilgiNotuDBContext_aip6 context)
        {
            _personelService = personelService;
            _context = context; // EKSİK OLAN KISIM 3: Atama
        }

        [HttpGet("users")]
        public async Task<ActionResult<List<Personel_aip6>>> GetUsers()
        {
            return Ok(await _personelService.TumPersoneliGetirAsync());
        }

        [HttpGet("login/{id}")]
        //public async Task<IActionResult> Login1(int id)
        //{
        //    // 1. Personeli ve Rolünü Çek
        //    var user = await _context.Personellers
        //        .Include(p => p.Rol)
        //        .ThenInclude(r => r.Yetkis) // Rolün yetkilerini de getir
        //        .FirstOrDefaultAsync(u => u.Id == id);

        //    if (user == null) return NotFound("Kullanıcı bulunamadı");

        //    // 3. Kişiye Özel Verilmiş Yetki Kodları (Ekstra Tablodan)
        //    var kisiselYetkiler = await _context.PersonelYetkileris
        //        .Where(py => py.PersonelId == id)
        //        .Join(_context.Yetkilers, // Yetkiler tablosuyla birleştirip kodu alalım
        //              py => py.YetkiId,
        //              y => y.Id,
        //              (py, y) => y.Kod)
        //        .ToListAsync();

        //    // 5. Paketlenmiş User'ı (Yetkileriyle birlikte) gönder
        //    return Ok(user);
        //}

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] IdRequest_aip6 request)
        {
            // 1. Personeli Temel Bilgileriyle Çek
            var personel = await _context.Personellers
                .Include(p => p.Amirlik)
                .Include(p => p.Rol) // Rolü de gelsin (Admin kontrolü için lazım olabilir)
                .FirstOrDefaultAsync(p => p.Id == request.Id);

            if (personel == null) return NotFound("Kullanıcı bulunamadı");

            // 2. Kişiye Özel Yetkileri Çek (Senin kodun doğruydu, sadece atama eksikti)
            var kisiselYetkiler = await _context.PersonelYetkileris
                .Where(py => py.PersonelId == request.Id)
                .Join(_context.Yetkilers,
                      py => py.YetkiId,
                      y => y.Id,
                      (py, y) => y.Kod) // Sadece KOD'ları alıyoruz (Örn: "NOT_OLUSTUR")
                .ToListAsync();

            // 3. EKSİK OLAN KISIM BURASIYDI: Listeyi personelin içine doldur
            personel.YetkiKodlari = kisiselYetkiler;

            // 4. Artık dolu paketle gönderiyoruz
            return Ok(personel);
        }
    }
}