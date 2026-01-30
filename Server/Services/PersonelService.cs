using Microsoft.EntityFrameworkCore;
using KurumsalBilgiNotu.Server.Models; 
using KurumsalBilgiNotu.Shared.Models; // Entityler artık burada!
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Server.Services
{
    public class PersonelService
    {
        private readonly BilgiNotuDBContext_aip6 _context;

        public PersonelService(BilgiNotuDBContext_aip6 context)
        {
            _context = context;
        }

        // Dropdown için tüm listeyi getirir
        public async Task<List<Personel_aip6>> TumPersoneliGetirAsync()
        {
            return await _context.Personellers // DbSet adı veritabanında çoğul olabilir (Personellers)
                .Include(p => p.Rol) // Rol bilgisini al (Müdür, Amir vb.)
                .Include(p => p.Amirlik) // Hangi amirlikte?
                .OrderByDescending(p => p.Rol.Seviye) // En yetkili en üstte görünsün
                .ToListAsync();
        }

        // Seçilen kişinin TÜM hiyerarşisini getirir (Senin istediğin özel yapı)
        public async Task<Personel_aip6?> PersonelDetayGetirAsync(int id)
        {
            return await _context.Personellers
                .Include(p => p.Rol)
                // --- KRİTİK HİYERARŞİ ZİNCİRİ ---
                .Include(p => p.Amirlik)
                    .ThenInclude(a => a.MudurYardimciligi)
                        .ThenInclude(my => my.Mudurluk)
                            .ThenInclude(m => m.DaireBaskanligi)
                // --------------------------------
                .FirstOrDefaultAsync(p => p.Id == id);
        }


        // Filtreli ve sayfalı personel listesi getirir
        public async Task<PagedResult_aip6<PersonelGridDto_aip6>> PersonelListesiGetirAsync(PersonelFiltreRequest_aip6 request)
        {
            //  Temel Sorgu ve İlişkiler
            var query = _context.Personellers
                .Include(p => p.Rol)
                .Include(p => p.Amirlik)
                // 2. Yöneticiler için (Yönettiği yerler)
                .Include(p => p.YonettigiDaireBaskanligi)
                .Include(p => p.YonettigiMudurluk)
                .Include(p => p.YonettigiAmirlik)
                // Müdür Yrd. için üst müdürlüğü de çekelim ki adını yazabilelim
                .Include(p => p.YonettigiMudurYardimciligi)
                    .ThenInclude(my => my.Mudurluk)
                        .AsQueryable();

            //// 2. Filtreleme (Arama Metni)
            //if (!string.IsNullOrEmpty(request.AramaMetni))
            //{
            //    var arama = request.AramaMetni.ToLower();
            //    query = query.Where(p =>
            //        p.AdSoyad.ToLower().Contains(arama) ||
            //        p.SicilNo.ToLower().Contains(arama) ||
            //        p.Email.ToLower().Contains(arama));
            //}

            //// 3. Filtreleme (Amirlik)
            //if (request.AmirlikId.HasValue)
            //{
            //    query = query.Where(p => p.AmirlikId == request.AmirlikId.Value);
            //}

            //// Rol Araması (EKLENDİ)
            //if (!string.IsNullOrEmpty(request.Rol))
            //{
            //    // İlişkili tablo olduğu için Rol.Ad üzerinde arıyoruz
            //    query = query.Where(p => p.Rol.Ad.ToLower().Contains(request.Rol.ToLower()));
            //}

            // 1. Sicil Numarası Filtresi
            if (!string.IsNullOrEmpty(request.Sicil))
            {
                query = query.Where(p => p.SicilNo.Contains(request.Sicil));
            }

            // 2. Ad Soyad Filtresi
            if (!string.IsNullOrEmpty(request.AdSoyad))
            {
                // Büyük/Küçük harf duyarsız arama
                query = query.Where(p => p.AdSoyad.ToLower().Contains(request.AdSoyad.ToLower()));
            }

            // 3. Rol Filtresi (Bu zaten çalışıyordu, kalsın)
            if (!string.IsNullOrEmpty(request.Rol))
            {
                query = query.Where(p => p.Rol.Ad.ToLower().Contains(request.Rol.ToLower()));
            }

            // 4. Durum (Aktif/Pasif) Filtresi
            if (request.AktifMi.HasValue)
            {
                query = query.Where(p => p.AktifMi == request.AktifMi.Value);
            }

            // 5. Birim (BirimAdi) Filtresi - EN KRİTİK KISIM
            // Birim adı tek bir kolonda olmadığı için, ilişkili tüm tablolarda arama yapmalıyız.
            if (!string.IsNullOrEmpty(request.Birim))
            {
                string arama = request.Birim.ToLower();
                query = query.Where(p =>
                    // Memursa Amirlik tablosunda ara
                    (p.Amirlik != null && p.Amirlik.Ad.ToLower().Contains(arama)) ||

                    // Yöneticiyse yönettiği yerlerde ara
                    (p.YonettigiDaireBaskanligi != null && p.YonettigiDaireBaskanligi.Ad.ToLower().Contains(arama)) ||
                    (p.YonettigiMudurluk != null && p.YonettigiMudurluk.Ad.ToLower().Contains(arama)) ||
                    (p.YonettigiAmirlik != null && p.YonettigiAmirlik.Ad.ToLower().Contains(arama)) ||

                    // Müdür Yrd. ise bağlı olduğu müdürlüğün adında ara
                    (p.YonettigiMudurYardimciligi != null && p.YonettigiMudurYardimciligi.Mudurluk.Ad.ToLower().Contains(arama))
                );
            }

        //  ----------------------------------------------------------------------------

            //  Toplam Sayıyı Al (Sayfalama için şart)
            var totalCount = await query.CountAsync();

            //  Sıralama (Varsayılan olarak Role göre, sonra Ada göre)
            query = query.OrderByDescending(p => p.Rol.Seviye).ThenBy(p => p.AdSoyad);

            //  Sayfalama (Skip/Take) ve DTO'ya Çevirme (Projection)
            var items = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(p => new PersonelGridDto_aip6
                {
                    Id = p.Id,
                    AdSoyad = p.AdSoyad,
                    SicilNo = p.SicilNo,
                    Email = p.Email ?? "",
                    RolAdi = p.Rol.Ad,

                        // --- YENİ VE TEMİZ BİRİM MANTIĞI ---
                        // Artık liste yok, direkt nesne var mı diye bakıyoruz.

                        BirimAdi =
                            // A) Normal Memur mu? (AmirlikId doluysa)
                            p.Amirlik != null ? p.Amirlik.Ad :

                            // B) Değilse; Yönetici olduğu birimlere bak (Tek tek kontrol et)

                            // Daire Başkanı mı?
                            p.YonettigiDaireBaskanligi != null ? p.YonettigiDaireBaskanligi.Ad :

                            // Müdür mü?
                            p.YonettigiMudurluk != null ? p.YonettigiMudurluk.Ad :

                            // Müdür Yardımcısı mı? (Özel Format)
                            p.YonettigiMudurYardimciligi != null ?
                                $"{p.YonettigiMudurYardimciligi.Mudurluk.Ad}" :

                            // Amir mi?
                            p.YonettigiAmirlik != null ? p.YonettigiAmirlik.Ad :

                            "-", // Hiçbiri değilse

                        AktifMi = p.AktifMi ?? true
                    })
                    .ToListAsync();

                        return new PagedResult_aip6<PersonelGridDto_aip6>
                        {
                            Items = items,
                            TotalCount = totalCount
                        };
                    }

        // Mevcut metotların altına ekle:
        public async Task<Personel_aip6?> PersonelGuncelleAsync(PersonelEditDto_aip6 model)
        {
            var personel = await _context.Personellers.FindAsync(model.Id);
            if (personel == null) throw new Exception("Personel bulunamadı.");

            personel.AdSoyad = model.AdSoyad;
            personel.SicilNo = model.SicilNo;
            personel.Email = model.Email;
            personel.RolId = model.RolId;
            personel.AktifMi = model.AktifMi;

            // Eğer request.AmirlikId 0 gelirse (seçim iptal edilirse) null yap, yoksa değeri ata
            if (model.AmirlikId == 0)
                personel.AmirlikId = null;
            else
                personel.AmirlikId = model.AmirlikId;

            await _context.SaveChangesAsync();
            return personel;
        }

        // Edit sayfası için tekil personel getirme metodu
        public async Task<PersonelEditDto_aip6?> PersonelEditGetirAsync(int id)
        {
            var p = await _context.Personellers.FindAsync(id);
            if (p == null) return null;

            return new PersonelEditDto_aip6
            {
                Id = p.Id,
                AdSoyad = p.AdSoyad,
                SicilNo = p.SicilNo,
                Email = p.Email ?? "",
                RolId = p.RolId,
                AmirlikId = p.AmirlikId,
                AktifMi = p.AktifMi ?? true
            };
        }

        // Dropdown için Amirlik listesini getir
        public async Task<List<Amirlikler_aip6>> TumAmirlikleriGetirAsync()
        {
            return await _context.Amirliklers
                .Where(a => a.AktifMi == true)
                .OrderBy(a => a.Ad)
                .ToListAsync();
        }

        public async Task<List<int>> GetPersonelHiyerarshiZinciriAsync(int personelId)
        {
            var zincirIds = new List<int>();

            // 1. ADIM: Bu kişi bir YÖNETİCİ mi? (Yönettiği birimleri kontrol et)

            // A) Daire Başkanı mı? (En üst makam, kimseye göndermez veya Genel Sekretere gönderir - şimdilik boş)
            var daireBaskaniMi = await _context.DaireBaskanliklaris
                .AnyAsync(x => x.BaskanPersonelId == personelId);
            if (daireBaskaniMi) return zincirIds; // Zincirin tepesi

            // B) Müdür mü? -> Hedef: Daire Başkanı
            var yonettigiMudurluk = await _context.Mudurluklers
                .Include(m => m.DaireBaskanligi)
                .FirstOrDefaultAsync(x => x.MudurPersonelId == personelId);

            if (yonettigiMudurluk != null)
            {
                if (yonettigiMudurluk.DaireBaskanligi?.BaskanPersonelId != null)
                    zincirIds.Add(yonettigiMudurluk.DaireBaskanligi.BaskanPersonelId.Value);

                return zincirIds; // İşlem tamam
            }

            // C) Müdür Yardımcısı mı? -> Hedef: Müdür -> Daire Başkanı
            var yonettigiMudurYrd = await _context.MudurYardimciliklaris
                .Include(my => my.Mudurluk)
                    .ThenInclude(m => m.DaireBaskanligi)
                .FirstOrDefaultAsync(x => x.MudurYrdPersonelId == personelId);

            if (yonettigiMudurYrd != null)
            {
                // 1. Müdür
                if (yonettigiMudurYrd.Mudurluk?.MudurPersonelId != null)
                    zincirIds.Add(yonettigiMudurYrd.Mudurluk.MudurPersonelId.Value);

                // 2. Daire Başkanı
                if (yonettigiMudurYrd.Mudurluk?.DaireBaskanligi?.BaskanPersonelId != null)
                    zincirIds.Add(yonettigiMudurYrd.Mudurluk.DaireBaskanligi.BaskanPersonelId.Value);

                return zincirIds; // İşlem tamam
            }

            // D) Amir mi? -> Hedef: Md. Yrd -> Müdür -> Daire Başkanı
            var yonettigiAmirlik = await _context.Amirliklers
                .Include(a => a.MudurYardimciligi)
                    .ThenInclude(my => my.Mudurluk)
                        .ThenInclude(m => m.DaireBaskanligi)
                .FirstOrDefaultAsync(x => x.AmirPersonelId == personelId);

            if (yonettigiAmirlik != null)
            {
                // 1. Bağlı Olduğu Md. Yrd.
                if (yonettigiAmirlik.MudurYardimciligi?.MudurYrdPersonelId != null)
                    zincirIds.Add(yonettigiAmirlik.MudurYardimciligi.MudurYrdPersonelId.Value);

                // 2. Müdür
                if (yonettigiAmirlik.MudurYardimciligi?.Mudurluk?.MudurPersonelId != null)
                    zincirIds.Add(yonettigiAmirlik.MudurYardimciligi.Mudurluk.MudurPersonelId.Value);

                // 3. Daire Başkanı
                if (yonettigiAmirlik.MudurYardimciligi?.Mudurluk?.DaireBaskanligi?.BaskanPersonelId != null)
                    zincirIds.Add(yonettigiAmirlik.MudurYardimciligi.Mudurluk.DaireBaskanligi.BaskanPersonelId.Value);

                return zincirIds; // İşlem tamam
            }

            // 2. ADIM: Hiçbiri değilse MEMURDUR. (Amirlik tablosundan yukarı tırman)
            // Memur -> Amir -> Md.Yrd -> Müdür -> Daire Başkanı

            var memur = await _context.Personellers
                .Include(p => p.Amirlik)
                    .ThenInclude(a => a.MudurYardimciligi)
                        .ThenInclude(my => my.Mudurluk)
                            .ThenInclude(m => m.DaireBaskanligi)
                .FirstOrDefaultAsync(p => p.Id == personelId);

            if (memur?.Amirlik != null)
            {
                // 1. Amir
                if (memur.Amirlik.AmirPersonelId != null)
                    zincirIds.Add(memur.Amirlik.AmirPersonelId.Value);

                // 2. Md. Yrd.
                if (memur.Amirlik.MudurYardimciligi?.MudurYrdPersonelId != null)
                    zincirIds.Add(memur.Amirlik.MudurYardimciligi.MudurYrdPersonelId.Value);

                // 3. Müdür
                if (memur.Amirlik.MudurYardimciligi?.Mudurluk?.MudurPersonelId != null)
                    zincirIds.Add(memur.Amirlik.MudurYardimciligi.Mudurluk.MudurPersonelId.Value);

                // 4. Daire Başkanı
                if (memur.Amirlik.MudurYardimciligi?.Mudurluk?.DaireBaskanligi?.BaskanPersonelId != null)
                    zincirIds.Add(memur.Amirlik.MudurYardimciligi.Mudurluk.DaireBaskanligi.BaskanPersonelId.Value);
            }

            // Kendisine atama yapılmasını engelle (Her ihtimale karşı)
            zincirIds.RemoveAll(id => id == personelId);

            return zincirIds.Distinct().ToList();
        }
    }
}