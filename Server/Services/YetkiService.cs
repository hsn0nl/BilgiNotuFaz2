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

        // 2. Personelin Yetkilerini Getir (Hem rol hem özel yetkileri birleştirir)
        public async Task<List<YetkiDto_aip6>> GetYetkilerByPersonelIdAsync(int personelId)
        {
            var personel = await _context.Personellers
                .Include(p => p.Rol)
                .ThenInclude(r => r.Yetkis)
                .FirstOrDefaultAsync(p => p.Id == personelId);

            if (personel == null) throw new Exception("Personel bulunamadı");

            // Rolden gelen yetkiler (Bunlar otomatik var sayılır)
            var rolYetkiIds = personel.Rol.Yetkis.Select(y => y.Id).ToList();

            // Kişiye özel atanmış yetkiler
            var kisiselYetkiIds = await _context.PersonelYetkileris
                .Where(py => py.PersonelId == personelId)
                .Select(py => py.YetkiId)
                .ToListAsync();

            var tumYetkiler = await _context.Yetkilers.ToListAsync();

            return tumYetkiler.Select(y => new YetkiDto_aip6
            {
                Id = y.Id,
                Kod = y.Kod,
                // Eğer yetki rolden geliyorsa açıklamaya not düşüyoruz
                Aciklama = rolYetkiIds.Contains(y.Id) ? $"{y.Aciklama} (Rolden Geliyor)" : y.Aciklama,
                // Yetki var mı? (Rolde varsa VEYA Kişiselde varsa)
                VarMi = rolYetkiIds.Contains(y.Id) || kisiselYetkiIds.Contains(y.Id)
            }).ToList();
        }

        // 3. Personel Yetkilerini Güncelle
        public async Task PersonelYetkileriGuncelleAsync(PersonelYetkiUpdateRequest_aip6 request)
        {
            // Personelin rolünü kontrol edelim (Rolden gelenleri veritabanına kaydetmemek için)
            var personel = await _context.Personellers
                .Include(p => p.Rol)
                .ThenInclude(r => r.Yetkis)
                .FirstOrDefaultAsync(p => p.Id == request.PersonelId);

            if (personel == null) throw new Exception("Personel bulunamadı");

            var rolYetkiIds = personel.Rol.Yetkis.Select(y => y.Id).ToList();

            // Mevcut kişisel yetkileri temizle
            var mevcutlar = await _context.PersonelYetkileris
                                    .Where(py => py.PersonelId == request.PersonelId)
                                    .ToListAsync();

            _context.PersonelYetkileris.RemoveRange(mevcutlar);

            // Yeni seçilenleri ekle
            // İyileştirme: Sadece rolde OLMAYAN ama seçilen yetkileri tabloya ekliyoruz.
            // Böylece veritabanını şişirmiyoruz. Rolden gelen zaten geliyor.
            foreach (var yetkiId in request.SeciliYetkiIdleri)
            {
                // Eğer bu yetki zaten rolden geliyorsa, ekstradan kişiye atamaya gerek yok.
                // Ancak kullanıcı arayüzünde "seçili" kalması için rolde olsa bile DB'ye yazmak
                // bazen UI tutarlılığı için tercih edilebilir.
                // Biz senin isteğin üzerine "Kişiye Özel" sistem kurduğumuz için
                // rolden bağımsız hepsini kaydedebiliriz veya sadece farkı.
                // En garantisi: Hepsini kaydedelim (UI'da tiklediği her şey kalsın).

                // NOT: Eğer "Rolden gelenleri çıkaralım, sadece ekstraları tutalım" dersen if koşulu koyarız.
                // Şimdilik UI'da ne seçtiyse onu kaydediyorum:

                if (!rolYetkiIds.Contains(yetkiId)) // Sadece rolde olmayanları kaydet (Veri tasarrufu)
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