using Microsoft.EntityFrameworkCore;
using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models; // Entityler burada

namespace KurumsalBilgiNotu.Server.Services
{
    public class BaslikService
    {
        private readonly BilgiNotuDBContext_aip6 _context;

        public BaslikService(BilgiNotuDBContext_aip6 context)
        {
            _context = context;
        }

        // Listeleme (POST ve Pagination ile)
        public async Task<PagedResult_aip6<BaslikDto_aip6>> ListeleAsync(BaslikListeRequest_aip6 request)
        {
            var query = _context.BaslikTanimlaris.AsQueryable();

            if (!string.IsNullOrEmpty(request.AramaMetni))
            {
                query = query.Where(b => b.BaslikAdi.ToLower().Contains(request.AramaMetni.ToLower()));
            }

            var count = await query.CountAsync();

            var items = await query
                .OrderBy(b => b.BaslikAdi)
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(b => new BaslikDto_aip6
                {
                    Id = b.Id,
                    Ad = b.BaslikAdi,
                    AktifMi = b.AktifMi ?? true
                })
                .ToListAsync();

            return new PagedResult_aip6<BaslikDto_aip6> { TotalCount = count, Items = items };
        }

        // Ekleme ve Güncelleme (Tek metotla halledelim)
        public async Task<BaslikDto_aip6> KaydetAsync(BaslikDto_aip6 model)
        {
            BaslikTanimlari_aip6? entity;

            if (model.Id > 0)
            {
                // Güncelleme
                entity = await _context.BaslikTanimlaris.FindAsync(model.Id);
                if (entity == null) throw new Exception("Kayıt bulunamadı");
            }
            else
            {
                // Yeni Kayıt
                entity = new BaslikTanimlari_aip6();
                _context.BaslikTanimlaris.Add(entity);
            }

            entity.BaslikAdi = model.Ad;
            entity.AktifMi = model.AktifMi;

            await _context.SaveChangesAsync();
            model.Id = entity.Id; // Yeni ID'yi geri dön
            return model;
        }

        // Silme (Soft Delete mi Hard Delete mi? Şimdilik Hard Delete yapıyorum)
        public async Task SilAsync(int id)
        {
            var entity = await _context.BaslikTanimlaris.FindAsync(id);
            if (entity != null)
            {
                _context.BaslikTanimlaris.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}