using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Server.Services;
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
        public async Task<IActionResult> Login(int id)
        {
            // 1. Personeli ve Rolünü Çek
            var user = await _context.Personellers
                .Include(p => p.Rol)
                .ThenInclude(r => r.Yetkis) // Rolün yetkilerini de getir
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null) return NotFound("Kullanıcı bulunamadı");

            // 2. Rolünden Gelen Yetki Kodları
            var rolYetkileri = user.Rol.Yetkis.Select(y => y.Kod).ToList();

            // 3. Kişiye Özel Verilmiş Yetki Kodları (Ekstra Tablodan)
            var kisiselYetkiler = await _context.PersonelYetkileris
                .Where(py => py.PersonelId == id)
                .Join(_context.Yetkilers, // Yetkiler tablosuyla birleştirip kodu alalım
                      py => py.YetkiId,
                      y => y.Id,
                      (py, y) => y.Kod)
                .ToListAsync();

            // 4. İkisini Birleştir (Union) ve Tekrarlananları Temizle (Distinct)
            user.YetkiKodlari = rolYetkileri.Union(kisiselYetkiler).Distinct().ToList();

            // 5. Paketlenmiş User'ı (Yetkileriyle birlikte) gönder
            return Ok(user);
        }
    }
}