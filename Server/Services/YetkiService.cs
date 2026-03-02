using Microsoft.EntityFrameworkCore;
using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models;

namespace KurumsalBilgiNotu.Server.Services
{
    public class YetkiService
    {
        private readonly BilgiNotuDBContext_aip6 _context;

        public YetkiService(BilgiNotuDBContext_aip6 context)
        {
            _context = context;
        }

        // 1. Personel Listesi (Dropdown için)
        public async Task<List<PersonelListesiDto_aip6>> GetPersonelListesiAsync()
        {
            return await _context.Personellers
                .Include(p => p.Rol)
                .Where(p => p.AktifMi == true)
                .OrderBy(p => p.AdSoyad)
                .Select(p => new PersonelListesiDto_aip6
                {
                    Id = p.Id,
                    AdSoyad = p.AdSoyad,
                    Unvan = p.Rol.Ad
                })
                .ToListAsync();
        }

        // 2. Personelin Yetkilerini Getir (SADECE KİŞİSEL)
        public async Task<List<YetkiDto_aip6>> GetYetkilerByPersonelIdAsync(int personelId)
        {
            // ARTIK ROL HESABI YOK. Doğrudan kişiye atanmış yetkileri çekiyoruz.
            var kisiselYetkiIds = await _context.PersonelYetkileris
                .Where(py => py.PersonelId == personelId)
                .Select(py => py.YetkiId)
                .ToListAsync();

            var tumYetkiler = await _context.Yetkilers.ToListAsync();

            return tumYetkiler.Select(y => new YetkiDto_aip6
            {
                Id = y.Id,
                Kod = y.Kod,
                Aciklama = y.Aciklama,
                // Listede varsa 'VarMi' true olur
                VarMi = kisiselYetkiIds.Contains(y.Id)
            }).ToList();
        }

        // 3. Personel Yetkilerini Güncelle (SADE VE NET)
        public async Task PersonelYetkileriGuncelleAsync(PersonelYetkiUpdateRequest_aip6 request)
        {
            // 1. Mevcut yetkileri temizle (Önce hepsini sil)
            var mevcutlar = await _context.PersonelYetkileris
                                          .Where(py => py.PersonelId == request.PersonelId)
                                          .ToListAsync();

            _context.PersonelYetkileris.RemoveRange(mevcutlar);

            // 2. Yeni seçilenleri ekle (Insert)
            if (request.SeciliYetkiIdleri != null && request.SeciliYetkiIdleri.Any())
            {
                foreach (var yetkiId in request.SeciliYetkiIdleri)
                {
                    _context.PersonelYetkileris.Add(new PersonelYetkileri_aip6
                    {
                        PersonelId = request.PersonelId,
                        YetkiId = yetkiId
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}