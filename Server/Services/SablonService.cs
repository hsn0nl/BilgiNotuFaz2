using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Server.Services
{
    public class SablonService
    {
        private readonly BilgiNotuDBContext_aip6 _context;

        public SablonService(BilgiNotuDBContext_aip6 context)
        {
            _context = context;
        }

        // 1. Şablonları Listele (Varsayılanlar + Benim Oluşturduklarım)
        public async Task<List<RaporSablonDto_aip6>> GetSablonlarAsync(int personelId)
        {
            return await _context.RaporSablonlaris
                .Where(x => x.VarsayilanMi == true || x.OlusturanPersonelId == personelId)
                .OrderByDescending(x => x.VarsayilanMi) // Önce sistem şablonları gelsin
                .ThenBy(x => x.Ad)
                .Select(x => new RaporSablonDto_aip6
                {
                    Id = x.Id,
                    Ad = x.Ad,
                    IcerikHtml = x.IcerikHtml,
                    VarsayilanMi = x.VarsayilanMi,
                    OlusturanPersonelId = x.OlusturanPersonelId
                })
                .ToListAsync();
        }

        // 2. Şablon Kaydet / Güncelle
        public async Task KaydetAsync(RaporSablonDto_aip6 model)
        {
            RaporSablonlari_aip6? entity = null;
            if (model.Id > 0)
            {
                entity = await _context.RaporSablonlaris.FindAsync(model.Id);
            }

            if (entity == null)
            {
                entity = new RaporSablonlari_aip6();
                _context.RaporSablonlaris.Add(entity);
            }

            entity.Ad = model.Ad;
            entity.IcerikHtml = model.IcerikHtml;
            entity.VarsayilanMi = model.VarsayilanMi;
            entity.OlusturanPersonelId = model.OlusturanPersonelId;

            await _context.SaveChangesAsync();
        }

        // 3. Şablon Sil
        public async Task SilAsync(int id)
        {
            var entity = await _context.RaporSablonlaris.FindAsync(id);
            if (entity != null)
            {
                _context.RaporSablonlaris.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        // 4. ŞABLON MERGE MOTORU (En Kritik Kısım)
        // Verilen şablonun içindeki {{KODLARI}} gerçek verilerle değiştirir.
        public string SablonuBirlestir(string sablonHtml, BilgiNotuDetayDto_aip6 detay, List<int> seciliGelismeIds)
        {
            var sbGelismeler = new System.Text.StringBuilder();

            // Seçili gelişmeleri filtrele
            var secilenler = detay.Gelismeler.Where(g => seciliGelismeIds.Contains(g.Id)).OrderBy(g => g.Tarih).ToList();

            foreach (var item in secilenler)
            {
                // Liste elemanı (li) olarak ekle
                sbGelismeler.Append($"<li><strong>{item.Tarih:dd.MM.yyyy HH:mm} ({item.EkleyenAd}):</strong> {item.Aciklama}</li>");
            }

            // HTML içindeki yer tutucuları değiştir (Replace)
            string sonuc = sablonHtml
                .Replace("{{BASLIK}}", detay.Baslik)
                .Replace("{{KONU}}", detay.Konu)
                .Replace("{{TARIH}}", detay.Tarih.ToString("dd.MM.yyyy"))
                .Replace("{{BIRIM}}", detay.BirimAdi ?? "")
                .Replace("{{OLUSTURAN}}", detay.OlusturanAd)
                .Replace("{{GELISMELER}}", sbGelismeler.ToString());

            return sonuc;
        }
    }
}