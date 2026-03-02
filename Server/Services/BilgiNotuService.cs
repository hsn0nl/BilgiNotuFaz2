using KurumsalBilgiNotu.Server.Models;
using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Spire.Xls;
using System.IO;

namespace KurumsalBilgiNotu.Server.Services
{
    public class BilgiNotuService
    {
        private readonly BilgiNotuDBContext_aip6 _context;
        private readonly PersonelService _personelService; // <--- YENİ EKLENEN
        public BilgiNotuService(BilgiNotuDBContext_aip6 context, PersonelService personelService)
        {
            _context = context;
            _personelService = personelService;
        }

        // 1. Yeni Not Oluşturma (Transaction ile)
        // 1. Yeni Not Oluşturma (GÜNCELLENMİŞ VERSİYON)
        public async Task KaydetAsync(BilgiNotuEkleRequest_aip6 request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. BAŞLIK KONTROLÜ
                // Eski "BaslikId" kontrolünü kaldırdık. Sadece isme bakıyoruz.
                int baslikId = 0;

                if (!string.IsNullOrWhiteSpace(request.YeniBaslikAdi))
                {
                    var temizBaslik = request.YeniBaslikAdi.Trim();

                    // Veritabanında bu isimde başlık var mı? (Büyük/küçük harf duyarsız)
                    var mevcutBaslik = await _context.BaslikTanimlaris
                        .FirstOrDefaultAsync(b => b.BaslikAdi.ToLower() == temizBaslik.ToLower());

                    if (mevcutBaslik != null)
                    {
                        baslikId = mevcutBaslik.Id;
                    }
                    else
                    {
                        // Yoksa yeni oluştur
                        var yeniBaslik = new BaslikTanimlari_aip6 { BaslikAdi = temizBaslik, AktifMi = true };
                        _context.BaslikTanimlaris.Add(yeniBaslik);
                        await _context.SaveChangesAsync();
                        baslikId = yeniBaslik.Id;
                    }
                }
                else
                {
                    // Eğer metin kutusu boş geldiyse hata fırlat
                    throw new Exception("Lütfen bir başlık giriniz.");
                }

                // 2. NOTU KAYDET
                var yeniNot = new BilgiNotlari_aip6
                {
                    BaslikId = baslikId, // Bulduğumuz veya oluşturduğumuz ID
                    Konu = request.Konu,
                    OlusturanPersonelId = request.OlusturanPersonelId,
                    Tarih = DateTime.Now,
                    Durum = "Acik",
                    BirlestirmeMi = false
                };

                _context.BilgiNotlaris.Add(yeniNot);
                await _context.SaveChangesAsync();

                // 3. ATAMALARI YAP (Standart Mantık)
                var finalHedefListesi = new List<int>();

                if (request.HedefPersonelIds != null && request.HedefPersonelIds.Any())
                {
                    finalHedefListesi.AddRange(request.HedefPersonelIds);
                }

                // Oluşturan kişiyi de listeye ekle (kendi notunu görebilsin)
                if (!finalHedefListesi.Contains(request.OlusturanPersonelId))
                {
                    finalHedefListesi.Add(request.OlusturanPersonelId);
                }

                var temizListe = finalHedefListesi.Distinct().ToList();

                foreach (var personelId in temizListe)
                {
                    var atama = new NotAtamalar_aip6
                    {
                        BilgiNotuId = yeniNot.Id,
                        HedefPersonelId = personelId,
                        OkunduMu = (personelId == request.OlusturanPersonelId), // Oluşturan okumuş sayılır
                        AtanmaTarihi = DateTime.Now
                    };
                    _context.NotAtamalars.Add(atama);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // YENİ METOT: Sadece Bilgi Notu Filtreleme İçin
        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> ListeleFiltreliAsync(BilgiNotuFiltreRequest_aip6 request, int aktifKullaniciId)
        {
            // 1. Temel Sorgu (Senin mevcut yetki mantığın)
            var query = _context.BilgiNotlaris
                .Include(bn => bn.Baslik)
                .Include(bn => bn.OlusturanPersonel)
                .Include(bn => bn.NotAtamalars)
                .Where(bn =>
                    bn.OlusturanPersonelId == aktifKullaniciId ||
                    bn.NotAtamalars.Any(na => na.HedefPersonelId == aktifKullaniciId)
                )
                .AsQueryable();

            // 2. FİLTRELER

            // A) Arama Metni (Başlık veya Konu)
            if (!string.IsNullOrEmpty(request.AramaMetni))
            {
                string arama = request.AramaMetni.ToLower();
                query = query.Where(bn =>
                    bn.Baslik.BaslikAdi.ToLower().Contains(arama) ||
                    bn.Konu.ToLower().Contains(arama));
            }

            // B) Durum Filtresi
            if (!string.IsNullOrEmpty(request.Durum) && request.Durum != "Tümü")
            {
                query = query.Where(bn => bn.Durum == request.Durum);
            }

            // C) TEK TARİH FİLTRESİ
            // Eğer kullanıcı bir tarih seçtiyse, veritabanındaki "Tarih" alanı O GÜN olanları getirir.
            if (request.Tarih.HasValue)
            {
                var secilenGun = request.Tarih.Value.Date;
                // Veritabanındaki tarihin sadece GÜN kısmına bakıyoruz
                query = query.Where(bn => bn.Tarih.Value.Date == secilenGun);
            }

            // 3. Sayfalama ve Veriyi Çekme
            var count = await query.CountAsync();

            var pagedEntities = await query
                .OrderByDescending(bn => bn.Tarih)
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync();

            // 4. Okundu İşaretleme (Senin mantığın aynen korundu)
            var entityIds = pagedEntities.Select(e => e.Id).ToList();
            var okunacakAtamalar = await _context.NotAtamalars
                .Where(na => entityIds.Contains(na.BilgiNotuId) &&
                             na.HedefPersonelId == aktifKullaniciId &&
                             na.OkunduMu == false)
                .ToListAsync();

            if (okunacakAtamalar.Any())
            {
                foreach (var atama in okunacakAtamalar)
                {
                    atama.OkunduMu = true;
                    atama.OkunmaTarihi = DateTime.Now;
                }
                await _context.SaveChangesAsync();
            }

            // 5. DTO Dönüşümü
            var items = pagedEntities.Select(bn => new BilgiNotuListeDto_aip6
            {
                Id = bn.Id,
                BaslikAdi = bn.Baslik.BaslikAdi,
                Konu = bn.Konu.Length > 100 ? bn.Konu.Substring(0, 100) + "..." : bn.Konu,
                Tarih = (DateTime)bn.Tarih,
                OlusturanPersonelAd = bn.OlusturanPersonel.AdSoyad,
                Durum = bn.Durum,
                // ARTIK DOĞRUDAN KOLONA BAKIYORUZ
                BirlesimMi = bn.BirlestirmeMi,
                OkunduMu = true,
                OkunduDurumu = bn.NotAtamalars.All(na => (bool)na.OkunduMu) ? 2 : 1
            })
            .ToList();

            return new PagedResult_aip6<BilgiNotuListeDto_aip6> { TotalCount = count, Items = items };
        }

        // 2. Notları Listele (Giriş Yapan Kişiye Göre)
        // 2. Notları Listele (GÜNCELLENDİ: Otomatik Okundu İşaretleme)
        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> ListeleAsync(PersonelFiltreRequest_aip6 request, int aktifKullaniciId)
        {
            var query = _context.BilgiNotlaris
                .Include(bn => bn.Baslik)
                .Include(bn => bn.OlusturanPersonel)
                .Include(bn => bn.NotAtamalars)
                .Where(bn =>
                    bn.OlusturanPersonelId == aktifKullaniciId ||
                    bn.NotAtamalars.Any(na => na.HedefPersonelId == aktifKullaniciId)
                )
                .AsQueryable();

            var count = await query.CountAsync();

            // Sayfalamayı yapıp veriyi çekiyoruz (Henüz DTO'ya çevirmiyoruz, Entity olarak alıyoruz)
            var pagedEntities = await query
                .OrderByDescending(bn => bn.Tarih)
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync();

            // *** 1. ADIM: Ekrana gelen bu notlar içinde, BENİM henüz okumadıklarımı bul ve OKUNDU yap ***
            // (Transaction açmıyoruz, hızlı olsun)
            var entityIds = pagedEntities.Select(e => e.Id).ToList();

            var okunacakAtamalar = await _context.NotAtamalars
                .Where(na => entityIds.Contains(na.BilgiNotuId) &&
                             na.HedefPersonelId == aktifKullaniciId &&
                             na.OkunduMu == false)
                .ToListAsync();

            if (okunacakAtamalar.Any())
            {
                foreach (var atama in okunacakAtamalar)
                {
                    atama.OkunduMu = true;
                    atama.OkunmaTarihi = DateTime.Now;
                }
                await _context.SaveChangesAsync();
            }

            // *** 2. ADIM: DTO'ya Çevir ve Tik Durumunu Hesapla ***
            var items = pagedEntities.Select(bn => new BilgiNotuListeDto_aip6
            {
                Id = bn.Id,
                BaslikAdi = bn.Baslik.BaslikAdi,
                Konu = bn.Konu.Length > 100 ? bn.Konu.Substring(0, 100) + "..." : bn.Konu,
                Tarih = (DateTime)bn.Tarih,
                OlusturanPersonelAd = bn.OlusturanPersonel.AdSoyad,
                Durum = bn.Durum,
                OkunduMu = true, // Artık kesin okundu çünkü yukarıda işaretledik :)

                // MAVİ TİK HESABI:
                // Bu nota atanmış (NotAtamalars) HERKES okuduysa 2 (Mavi), yoksa 1 (Gri)
                OkunduDurumu = bn.NotAtamalars.All(na => (bool)na.OkunduMu) ? 2 : 1
            })
            .ToList();

            return new PagedResult_aip6<BilgiNotuListeDto_aip6> { TotalCount = count, Items = items };
        }

        // YENİ: Bilgi Notu İçin Okundu Detay Listesi (Popup)
        public async Task<List<OkunduDetayDto>> GetNotOkunduDetayAsync(int bilgiNotuId)
        {
            return await _context.NotAtamalars
                .Where(x => x.BilgiNotuId == bilgiNotuId)
                .Include(x => x.HedefPersonel).ThenInclude(p => p.Amirlik)
                .Select(x => new OkunduDetayDto
                {
                    PersonelAd = x.HedefPersonel.AdSoyad,
                    BirimAdi = x.HedefPersonel.Amirlik != null ? x.HedefPersonel.Amirlik.Ad : "Üst Yönetim",
                    OkunduMu = (bool)x.OkunduMu,
                    OkunmaTarihi = x.OkunmaTarihi
                })
                .OrderBy(x => x.PersonelAd)
                .ToListAsync();
        }

        // 3. Personel Seçimi İçin Liste Getir
        public async Task<List<PersonelSecimDto_aip6>> GetPersonelSecimListesiAsync()
        {
            return await _context.Personellers
                .Include(p => p.Amirlik)
                .Where(p => p.AktifMi == true)
                .Select(p => new PersonelSecimDto_aip6
                {
                    Id = p.Id,
                    AdSoyad = p.AdSoyad,
                    AmirlikId = p.AmirlikId,
                    BirimAdi = p.Amirlik != null ? p.Amirlik.Ad : "Üst Yönetim"
                })
                .OrderBy(p => p.BirimAdi)
                .ThenBy(p => p.AdSoyad)
                .ToListAsync();
        }

        // 4. Detay Getir (Gelişmelerle Birlikte)
        public async Task<BilgiNotuDetayDto_aip6?> GetDetayAsync(int id)
        {
            var not = await _context.BilgiNotlaris
                .Include(bn => bn.Baslik)
                .Include(bn => bn.OlusturanPersonel).ThenInclude(p => p.Amirlik)
                // Birleşen parçaları çek
                .Include(bn => bn.Bilesenler).ThenInclude(b => b.BilesenBilgiNotu).ThenInclude(bb => bb.Baslik)
                // Gelişmeleri ve kaynaklarını çek
                .Include(bn => bn.Gelismelers).ThenInclude(g => g.EkleyenPersonel)
                .Include(bn => bn.Gelismelers).ThenInclude(g => g.SonDuzenleyen)
                .Include(bn => bn.Gelismelers).ThenInclude(g => g.KaynakBilgiNotu).ThenInclude(kb => kb.Baslik)
                .FirstOrDefaultAsync(bn => bn.Id == id);

            if (not == null) return null;

            return new BilgiNotuDetayDto_aip6
            {
                Id = not.Id,
                Baslik = not.Baslik.BaslikAdi,
                Konu = not.Konu,
                Tarih = (DateTime)not.Tarih,
                OlusturanAd = not.OlusturanPersonel.AdSoyad,
                Durum = not.Durum,
                BirimAdi = not.OlusturanPersonel.Amirlik?.Ad ?? "Üst Yönetim",

                // YENİ: Birleştirme Detayları
                BirlestirmeMi = not.BirlestirmeMi,
                BirlestirenPersonelAd = not.OlusturanPersonel.AdSoyad,
                BilesenNotBilgileri = not.Bilesenler
                    .Select(b => $"#{b.BilesenBilgiNotuId} {b.BilesenBilgiNotu.Baslik.BaslikAdi}")
                    .ToList(),

                Gelismeler = not.Gelismelers.OrderByDescending(g => g.Tarih).Select(g => new GelismeDto_aip6
                {
                    Id = g.Id,
                    Tarih = (DateTime)g.Tarih,
                    EkleyenAd = g.EkleyenPersonel.AdSoyad,
                    Aciklama = g.Aciklama,
                    DosyaYolu = g.DosyaYolu,
                    SonDuzenleyenAd = g.SonDuzenleyen?.AdSoyad,
                    SonDuzenlemeTarihi = g.SonDuzenlemeTarihi,

                    // YENİ: Kaynak Bilgisi
                    KaynakBilgiNotuId = g.KaynakBilgiNotuId,
                    KaynakBilgiNotuBaslik = g.KaynakBilgiNotu != null
                        ? $"#{g.KaynakBilgiNotu.Id} {g.KaynakBilgiNotu.Baslik.BaslikAdi}"
                        : null,

                    OkunduDurumu = _context.GelismeOkunduBilgisis
                                    .Where(ok => ok.GelismeId == g.Id)
                                    .Select(ok => ok.OkunduMu)
                                    .ToList().All(ok => ok) ? 2 : 1
                }).ToList()
            };
        }

        // 5. Gelişme Ekle
        public async Task GelismeEkleAsync(GelismeEkleRequest_aip6 request)
        {
            string? dosyaKayitYolu = null;

            // 1. Dosya varsa kaydet
            if (!string.IsNullOrEmpty(request.DosyaVerisiBase64) && !string.IsNullOrEmpty(request.DosyaAdi))
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{request.DosyaAdi}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                var bytes = Convert.FromBase64String(request.DosyaVerisiBase64);
                await File.WriteAllBytesAsync(filePath, bytes);

                dosyaKayitYolu = "uploads/" + fileName;
            }

            // 2. Gelişme Nesnesini Oluştur
            var gelisme = new Gelismeler_aip6
            {
                BilgiNotuId = request.BilgiNotuId,
                EkleyenPersonelId = request.EkleyenPersonelId,
                Aciklama = request.Aciklama,
                Tarih = DateTime.Now,
                DosyaYolu = dosyaKayitYolu
            };

            _context.Gelismelers.Add(gelisme);

            // *** KRİTİK DÜZELTME BURADA ***
            // Önce gelişmeyi kaydediyoruz ki veritabanı ona bir ID versin.
            await _context.SaveChangesAsync();
            // Şu an 'gelisme.Id' artık 0 değil, gerçek bir ID (örn: 15, 16 vs.)

            // 3. Okundu Bilgilerini Oluştur (Artık ID var, hata vermez)
            var atananPersoneller = await _context.NotAtamalars
                .Where(na => na.BilgiNotuId == request.BilgiNotuId)
                .Select(na => na.HedefPersonelId)
                .ToListAsync();

            foreach (var pid in atananPersoneller)
            {
                var okunduBilgisi = new GelismeOkunduBilgisi_aip6
                {
                    GelismeId = gelisme.Id, // Artık geçerli bir ID kullanıyoruz
                    PersonelId = pid,
                    OkunduMu = (pid == request.EkleyenPersonelId),
                    OkunmaTarihi = (pid == request.EkleyenPersonelId) ? DateTime.Now : null
                };
                _context.GelismeOkunduBilgisis.Add(okunduBilgisi);
            }

            // 4. Okundu bilgilerini kaydet
            await _context.SaveChangesAsync();
        }


        // 6. PDF'e Çevir (RAM Üzerinde - MemoryStream)
        public async Task<byte[]> RaporuPdfOlarakGetirAsync(int id, List<int> seciliGelismeIds)
        {
            // 1. Veritabanından veriyi al
            var detay = await GetDetayAsync(id);
            if (detay == null) throw new Exception("Kayıt bulunamadı");

            // 2. Şablon yolunu belirle
            var dosyaYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Sablonlar", "BilgiNotuSablon.xlsx");

            // DOSYA KONTROLÜ (Hata buradaysa yakalayalım)
            if (!File.Exists(dosyaYolu))
            {
                // Geçici çözüm: Dosya yoksa bile kodun çalıştığını görmek için boş bir çalışma kitabı oluştur.
                // Eğer bu kısım çalışırsa sorun kesinlikle dosya yolundadır.
                Console.WriteLine("Şablon bulunamadı, sıfırdan oluşturuluyor...");
            }

            // 3. Spire.XLS Workbook oluştur
            Workbook workbook = new Workbook();

            if (File.Exists(dosyaYolu))
            {
                workbook.LoadFromFile(dosyaYolu); // Şablon varsa yükle
            }
            else
            {
                workbook.Worksheets.Clear();
                Worksheet sheet = workbook.Worksheets.Add("Rapor"); // Şablon yoksa boş sayfa aç
            }

            Worksheet sheet1 = workbook.Worksheets[0];

            // 4. Verileri Doldur
            // Not: Eğer şablon yoksa bu hücre adresleri hata vermez, sadece boş hücreye yazar.
            sheet1.Range["Baslik"].Text = detay.Baslik ?? "";
            sheet1.Range["Tarih"].Text = detay.Tarih.ToString("dd.MM.yyyy");
            sheet1.Range["Birim"].Text = detay.BirimAdi ?? "";
            sheet1.Range["Konu"].Text = detay.Konu ?? "";
            sheet1.Range["Konu"].Style.WrapText = true;

            // 5. Gelişmeleri Yaz
            var yazdirilacakGelismeler = detay.Gelismeler
                                        .Where(g => seciliGelismeIds.Contains(g.Id))
                                        .OrderBy(g => g.Tarih)
                                        .ToList();

            int satir = 11;
            foreach (var g in yazdirilacakGelismeler)
            {
                sheet1.InsertRow(satir, 1);
                string metin = $"{g.Tarih:dd.MM.yyyy HH:mm} - {g.Aciklama} ({g.EkleyenAd})";
                sheet1.Range[$"A{satir}"].Text = metin;
                sheet1.Range[$"A{satir}"].Style.WrapText = true;
                sheet1.AutoFitRow(satir);
                satir++;
            }

            // 6. PDF'e Çevir ve Döndür
            using (MemoryStream ms = new MemoryStream())
            {
                workbook.SaveToStream(ms, FileFormat.PDF);
                return ms.ToArray();
            }
        }

        public async Task DurumDegistirAsync(int id)
        {
            var not = await _context.BilgiNotlaris.FindAsync(id);
            if (not == null) throw new Exception("Kayıt bulunamadı");

            // Toggle mantığı: Açıksa kapat, kapalıysa aç
            if (not.Durum == "Acik")
                not.Durum = "Kapali";
            else
                not.Durum = "Acik";

            await _context.SaveChangesAsync();
        }

        // Tüm Arşivi Getir (Kişi ayrımı olmaksızın, sadece KAPALI olanlar)
        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> GetTumArsivAsync(int skip, int take)
        {
            var query = _context.BilgiNotlaris
                .Include(b => b.OlusturanPersonel)
                .Include(b => b.Baslik)
                .Where(b => b.Durum != "Acik") // Sadece kapanmışlar
                .OrderByDescending(b => b.Tarih) // En yeniden eskiye
                .AsQueryable();

            var totalCount = await query.CountAsync();

            var items = await query.Skip(skip).Take(take)
                .Select(b => new BilgiNotuListeDto_aip6
                {
                    Id = b.Id,
                    BaslikAdi = b.Baslik.BaslikAdi,
                    Konu = b.Konu,
                    Tarih = (DateTime)b.Tarih,
                    Durum = b.Durum,
                    OlusturanPersonelAd = b.OlusturanPersonel.AdSoyad
                })
                .ToListAsync();

            return new PagedResult_aip6<BilgiNotuListeDto_aip6> { Items = items, TotalCount = totalCount };
        }

        public async Task GelismeGuncelleAsync(GelismeGuncelleRequest_aip6 request)
        {
            var gelisme = await _context.Gelismelers.FindAsync(request.Id);
            if (gelisme == null) throw new Exception("Gelişme bulunamadı.");

            // 1. ESKİ HALİNİ YEDEKLE (Audit Log)
            var gecmisKayit = new GelismeGecmisi_aip6
            {
                GelismeId = gelisme.Id,
                EskiAciklama = gelisme.Aciklama, // Değişmeden önceki hali
                DegistirenPersonelId = request.DuzenleyenPersonelId,
                DegisiklikTarihi = DateTime.Now
            };
            _context.GelismeGecmisis.Add(gecmisKayit);

            // 2. YENİ VERİYİ GÜNCELLE
            gelisme.Aciklama = request.Aciklama;
            gelisme.SonDuzenleyenId = request.DuzenleyenPersonelId;
            gelisme.SonDuzenlemeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        // 1. Bir Bilgi Notuna atanmış personelleri listeler (UI'da göstermek için)
        public async Task<List<PersonelSecimDto_aip6>> GetAtananPersonellerAsync(int bilgiNotuId)
        {
            return await _context.NotAtamalars
                .Where(na => na.BilgiNotuId == bilgiNotuId)
                .Include(na => na.HedefPersonel)
                    .ThenInclude(p => p.Amirlik) // Birim adını alabilmek için
                .Select(na => new PersonelSecimDto_aip6
                {
                    Id = na.HedefPersonelId,
                    AdSoyad = na.HedefPersonel.AdSoyad,
                    // Birim adı (Basit kontrol)
                    BirimAdi = na.HedefPersonel.Amirlik != null ? na.HedefPersonel.Amirlik.Ad : "Üst Yönetim"
                })
                .ToListAsync();
        }

        // 2. Sonradan Personel Ekleme (Hiyerarşi Algoritmalı)
        // 2. Sonradan Personel Ekleme (Hiyerarşi Algoritmalı + Gelişme Senkronizasyonu)
        public async Task SonradanPersonelEkleAsync(BilgiNotuPersonelEkleRequest_aip6 request)
        {
            // A) Mevcut atamaları çek (Mükerrer olmasın diye)
            var mevcutAtamaIds = await _context.NotAtamalars
                .Where(na => na.BilgiNotuId == request.BilgiNotuId)
                .Select(na => na.HedefPersonelId)
                .ToListAsync();

            var eklenecekNihaiListe = new List<int>();

            // B) Seçilen her bir kişi için Hiyerarşi Zincirini bul
            foreach (var secilenId in request.EklenecekPersonelIds)
            {
                // 1. Kişinin kendisi
                eklenecekNihaiListe.Add(secilenId);

                // 2. Kişinin üstleri (Servisteki mevcut algoritmayı kullanıyoruz)
                var ustler = await _personelService.GetPersonelHiyerarshiZinciriAsync(secilenId);
                eklenecekNihaiListe.AddRange(ustler);
            }

            // C) Zaten listede olanları çıkar (Distinct & Except)
            var temizListe = eklenecekNihaiListe
                .Distinct()
                .Where(id => !mevcutAtamaIds.Contains(id))
                .ToList();

            // *** KRİTİK EKLEME: Mevcut Gelişmeleri Çek ***
            // Bu notun altında daha önce yazılmış kaç tane gelişme var?
            var mevcutGelismeler = await _context.Gelismelers
                .Where(g => g.BilgiNotuId == request.BilgiNotuId)
                .Select(g => g.Id) // Sadece ID yeterli
                .ToListAsync();

            // D) Kaydet
            foreach (var pid in temizListe)
            {
                // 1. Bilgi Notu Ataması (Zaten Vardı)
                _context.NotAtamalars.Add(new NotAtamalar_aip6
                {
                    BilgiNotuId = request.BilgiNotuId,
                    HedefPersonelId = pid,
                    OkunduMu = false,
                    AtanmaTarihi = DateTime.Now
                });

                // 2. *** YENİ: Geçmiş Gelişmeler İçin Okundu Bilgisi Oluştur ***
                // Yeni gelen personel, eski gelişmeleri de "Okunmadı" olarak listesinde görmeli.
                foreach (var gelismeId in mevcutGelismeler)
                {
                    _context.GelismeOkunduBilgisis.Add(new GelismeOkunduBilgisi_aip6
                    {
                        GelismeId = gelismeId,
                        PersonelId = pid,
                        OkunduMu = false, // Henüz okumadı
                        OkunmaTarihi = null
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        // Personel Yönetim Yetkisi Kontrolü (Oluşturan veya Üstleri mi?)
        public async Task<bool> PersonelYonetimYetkisiVarMiAsync(int bilgiNotuId, int islemYapanPersonelId)
        {
            // 1. Notu Bul
            var not = await _context.BilgiNotlaris
                .Select(b => new { b.Id, b.OlusturanPersonelId }) // Performans için sadece ID'leri çek
                .FirstOrDefaultAsync(b => b.Id == bilgiNotuId);

            if (not == null) return false;

            // 2. Oluşturan Kişi mi?
            if (not.OlusturanPersonelId == islemYapanPersonelId) return true;

            // 3. Oluşturanın Üstü mü?
            // (Mevcut hiyerarşi metodunu kullanarak not sahibinin üstlerini buluyoruz)
            var olusturaninUstleri = await _personelService.GetPersonelHiyerarshiZinciriAsync(not.OlusturanPersonelId);

            // İşlem yapan kişi bu listede var mı?
            return olusturaninUstleri.Contains(islemYapanPersonelId);
        }

        // Gelişme Geçmişini Listele
        public async Task<List<GelismeGecmisiDto_aip6>> GetGelismeGecmisiAsync(int gelismeId)
        {
            return await _context.GelismeGecmisis
                .Where(x => x.GelismeId == gelismeId)
                .Include(x => x.DegistirenPersonel) // İsimleri almak için
                .OrderByDescending(x => x.DegisiklikTarihi) // En son değişiklik en üstte
                .Select(x => new GelismeGecmisiDto_aip6
                {
                    Id = x.Id,
                    EskiAciklama = x.EskiAciklama,
                    DegistirenAdSoyad = x.DegistirenPersonel.AdSoyad,
                    DegisiklikTarihi = x.DegisiklikTarihi 
                })
                .ToListAsync();
        }

        // --- RAPOR TASLAK YÖNETİMİ ---

        // 1. Kişinin o nota ait taslaklarını getir
        public async Task<List<RaporTaslakDto_aip6>> GetKisiselTaslaklarAsync(int bilgiNotuId, int personelId)
        {
            return await _context.RaporTaslaklaris
                .Where(t => t.BilgiNotuId == bilgiNotuId && t.OlusturanPersonelId == personelId)
                .OrderByDescending(t => t.GuncellenmeTarihi)
                .Select(t => new RaporTaslakDto_aip6
                {
                    Id = t.Id,
                    Baslik = t.Baslik,
                    OlusturulmaTarihi = t.OlusturulmaTarihi,
                    GuncellenmeTarihi = t.GuncellenmeTarihi,
                    HeaderHtml = t.HeaderHtml,
                    BodyHtml = t.BodyHtml,
                    FooterHtml = t.FooterHtml // DEĞİŞTİ
                }).ToListAsync();
        }

        // 2. Taslak Kaydet veya Güncelle
        public async Task TaslakKaydetAsync(TaslakOlusturRequest_aip6 request)
        {
            RaporTaslaklari_aip6? taslak = null;

            if (request.Id > 0)
            {
                // Güncelleme
                taslak = await _context.RaporTaslaklaris.FindAsync(request.Id);
            }

            if (taslak == null)
            {
                // Yeni Kayıt
                taslak = new RaporTaslaklari_aip6
                {
                    BilgiNotuId = request.BilgiNotuId,
                    OlusturanPersonelId = request.OlusturanPersonelId,
                    OlusturulmaTarihi = DateTime.Now
                };
                _context.RaporTaslaklaris.Add(taslak);
            }

            taslak.Baslik = request.Baslik;
            // Taslak eklerken veya güncellerken:
            taslak.HeaderHtml = request.HeaderHtml;
            taslak.BodyHtml = request.BodyHtml;
            taslak.FooterHtml = request.FooterHtml; 
            taslak.GuncellenmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        // 3. Taslak Sil
        public async Task TaslakSilAsync(int id)
        {
            var taslak = await _context.RaporTaslaklaris.FindAsync(id);
            if (taslak != null)
            {
                _context.RaporTaslaklaris.Remove(taslak);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<RaporTaslakDto_aip6?> GetTaslakByIdAsync(int id)
        {
            var t = await _context.RaporTaslaklaris.FindAsync(id);
            if (t == null) return null;
            return new RaporTaslakDto_aip6
            {   
                Id = t.Id,
                Baslik = t.Baslik, // Taslakları Listelerken (GetTaslaklar)
                HeaderHtml = t.HeaderHtml,
                BodyHtml = t.BodyHtml,
                FooterHtml = t.FooterHtml,
            };
        }

        // 3. YENİ METOT: Okundu Olarak İşaretle (Kişi detay sayfasına girdiğinde çağrılacak)
        public async Task OkunduIsaretleAsync(int bilgiNotuId, int personelId)
        {
            // Bu nota ait olup, bu kişinin henüz okumadığı gelişmeleri bul
            var okunmamislar = await _context.GelismeOkunduBilgisis
                .Include(x => x.Gelisme)
                .Where(x => x.Gelisme.BilgiNotuId == bilgiNotuId &&
                            x.PersonelId == personelId &&
                            x.OkunduMu == false)
                .ToListAsync();

            if (okunmamislar.Any())
            {
                foreach (var item in okunmamislar)
                {
                    item.OkunduMu = true;
                    item.OkunmaTarihi = DateTime.Now;
                }
                await _context.SaveChangesAsync();
            }
        }

        // 4. YENİ METOT: Kimler Okudu Listesi (Popup İçin)
        public async Task<List<OkunduDetayDto>> GetOkunduBilgisiListesiAsync(int gelismeId)
        {
            return await _context.GelismeOkunduBilgisis
                .Where(x => x.GelismeId == gelismeId)
                .Include(x => x.Personel).ThenInclude(p => p.Amirlik)
                .Select(x => new OkunduDetayDto
                {
                    PersonelAd = x.Personel.AdSoyad,
                    BirimAdi = x.Personel.Amirlik != null ? x.Personel.Amirlik.Ad : "",
                    OkunduMu = x.OkunduMu,
                    OkunmaTarihi = x.OkunmaTarihi
                })
                .OrderBy(x => x.PersonelAd)
                .ToListAsync();
        }

        // ---------------------------------------------------------
        // YENİ: Personeli Listeden ve Okundu Bilgilerinden Çıkar
        // ---------------------------------------------------------
        public async Task PersonelCikarAsync(int bilgiNotuId, int personelId)
        {
            // 1. Not Atamasını Bul ve Sil
            var atama = await _context.NotAtamalars
                .FirstOrDefaultAsync(na => na.BilgiNotuId == bilgiNotuId && na.HedefPersonelId == personelId);

            if (atama != null)
            {
                _context.NotAtamalars.Remove(atama);
            }

            // 2. Bu personelin, BU NOTA AİT gelişmelerdeki okundu bilgilerini temizle
            // (NotAtamalar silinse bile GelişmeOkundu tablosu ayrı olduğu için manuel temizliyoruz)
            var silinecekOkunduBilgileri = await _context.GelismeOkunduBilgisis
                .Include(x => x.Gelisme)
                .Where(x => x.Gelisme.BilgiNotuId == bilgiNotuId && x.PersonelId == personelId)
                .ToListAsync();

            if (silinecekOkunduBilgileri.Any())
            {
                _context.GelismeOkunduBilgisis.RemoveRange(silinecekOkunduBilgileri);
            }

            await _context.SaveChangesAsync();
        }

        // YENİ: Seçilen personellerin hiyerarşisiyle birlikte detaylı listesini döner
        public async Task<List<PersonelSecimDto_aip6>> GetHiyerarşikPersonelListesiAsync(List<int> secilenPersonelIds)
        {
            var nihaiIdListesi = new List<int>();

            foreach (var id in secilenPersonelIds)
            {
                // 1. Kişinin kendisi
                nihaiIdListesi.Add(id);

                // 2. Üstlerini bul (PersonelService'deki mevcut metodu kullanıyoruz)
                var ustler = await _personelService.GetPersonelHiyerarshiZinciriAsync(id);
                nihaiIdListesi.AddRange(ustler);
            }

            // Tekrarları temizle
            var temizListe = nihaiIdListesi.Distinct().ToList();

            // Detayları veritabanından çek (Ad, Birim vs.)
            return await _context.Personellers
                .Where(p => temizListe.Contains(p.Id))
                .Include(p => p.Amirlik)
                .Select(p => new PersonelSecimDto_aip6
                {
                    Id = p.Id,
                    AdSoyad = p.AdSoyad,
                    AmirlikId = p.AmirlikId,
                    BirimAdi = p.Amirlik != null ? p.Amirlik.Ad : "Üst Yönetim"
                })
                .ToListAsync();
        }

        // --- KİŞİSEL YÖNETİCİ GÜNLÜĞÜ (YENİ LİSTE YAPISI) ---

        // 1. Notları Listele
        public async Task<List<YoneticiNotuDto>> GetYoneticiNotlariAsync(int bilgiNotuId, int personelId)
        {
            return await _context.YoneticiNotlaris
                .Where(x => x.BilgiNotuId == bilgiNotuId && x.PersonelId == personelId)
                .OrderByDescending(x => x.Tarih) // En yeni en üstte
                .Select(x => new YoneticiNotuDto
                {
                    Id = x.Id,
                    Icerik = x.Icerik,
                    Tarih = x.Tarih
                })
                .ToListAsync();
        }

        // 2. Yeni Not Ekle (Log At)
        public async Task YoneticiNotuEkleAsync(YoneticiNotuDto request)
        {
            var yeniNot = new YoneticiNotlari_aip6
            {
                BilgiNotuId = request.BilgiNotuId,
                PersonelId = request.PersonelId,
                Icerik = request.Icerik ?? "",
                Tarih = DateTime.Now
            };

            _context.YoneticiNotlaris.Add(yeniNot);
            await _context.SaveChangesAsync();
        }

        // 3. Not Sil (Opsiyonel ama gerekli olur)
        public async Task YoneticiNotuSilAsync(int id)
        {
            var not = await _context.YoneticiNotlaris.FindAsync(id);
            if (not != null)
            {
                _context.YoneticiNotlaris.Remove(not);
                await _context.SaveChangesAsync();
            }
        }

        // --- BİRLEŞTİRME İŞLEMLERİ (MERGE) ---

        // 1. Seçilen notlarda tanımlı olan TÜM personelleri (Tekrarsız) getirir.
        // Dialog açıldığında "Mevcut Personeller" listesini doldurmak için kullanacağız.
        public async Task<List<PersonelSecimDto_aip6>> GetNotlardakiPersonellerAsync(List<int> notIds)
        {
            // Bu notlara atanmış tüm personelleri bul
            var personeller = await _context.NotAtamalars
                .Where(na => notIds.Contains(na.BilgiNotuId))
                .Include(na => na.HedefPersonel)
                .ThenInclude(p => p.Amirlik)
                .Select(na => new PersonelSecimDto_aip6
                {
                    Id = na.HedefPersonelId,
                    AdSoyad = na.HedefPersonel.AdSoyad,
                    AmirlikId = na.HedefPersonel.AmirlikId,
                    BirimAdi = na.HedefPersonel.Amirlik != null ? na.HedefPersonel.Amirlik.Ad : "Üst Yönetim"
                })
                .ToListAsync();

            // Aynı kişi birden fazla notta olabilir, Distinct (Tekilleştirme) yapıyoruz
            return personeller
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .OrderBy(p => p.AdSoyad)
                .ToList();
        }

        // 2. Birleştirme İşlemini Yapan Ana Metot
        public async Task BirlestirVeKaydetAsync(BilgiNotuBirlestirRequest_aip6 request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. BAŞLIK KONTROLÜ
                // Kullanıcının girdiği metne göre ID'yi biz buluyoruz.
                int baslikId = 0;

                if (!string.IsNullOrWhiteSpace(request.YeniBaslikAdi))
                {
                    var temizBaslik = request.YeniBaslikAdi.Trim();

                    // Veritabanında bu isimde başlık var mı?
                    var mevcutBaslik = await _context.BaslikTanimlaris
                        .FirstOrDefaultAsync(b => b.BaslikAdi.ToLower() == temizBaslik.ToLower());

                    if (mevcutBaslik != null)
                    {
                        baslikId = mevcutBaslik.Id;
                    }
                    else
                    {
                        // Yoksa yeni oluştur
                        var yeniBaslik = new BaslikTanimlari_aip6 { BaslikAdi = temizBaslik, AktifMi = true };
                        _context.BaslikTanimlaris.Add(yeniBaslik);
                        await _context.SaveChangesAsync();
                        baslikId = yeniBaslik.Id;
                    }
                }
                else
                {
                    throw new Exception("Lütfen birleştirilen not için bir başlık giriniz.");
                }

                // 2. YENİ NOTU OLUŞTUR (Veritabanındaki BirlestirmeMi = true yapıyoruz)
                var yeniNot = new BilgiNotlari_aip6
                {
                    BaslikId = baslikId,
                    Konu = request.YeniKonu,
                    OlusturanPersonelId = request.OlusturanPersonelId,
                    Tarih = DateTime.Now,
                    Durum = "Acik",
                    BirlestirmeMi = true // <--- KRİTİK NOKTA
                };

                _context.BilgiNotlaris.Add(yeniNot);
                await _context.SaveChangesAsync();


                // *** YENİ: YÖNETİCİ NOTUNU KAYDET (Eğer doluysa) ***
                if (!string.IsNullOrWhiteSpace(request.YeniYoneticiNotu))
                {
                    // Tek bir blok halinde veya satır satır kaydedebiliriz.
                    // Şimdilik tek blok olarak kaydediyorum.
                    _context.YoneticiNotlaris.Add(new YoneticiNotlari_aip6
                    {
                        BilgiNotuId = yeniNot.Id,
                        PersonelId = request.OlusturanPersonelId,
                        Icerik = request.YeniYoneticiNotu,
                        Tarih = DateTime.Now
                    });
                }

                // 3. BİLEŞENLERİ (İLİŞKİLERİ) KAYDET
                foreach (var eskiNotId in request.KaynakNotIds)
                {
                    _context.BilgiNotuBilesenleris.Add(new BilgiNotuBilesenleri_aip6
                    {
                        AnaBilgiNotuId = yeniNot.Id,
                        BilesenBilgiNotuId = eskiNotId
                    });
                }

                // 4. PERSONEL ATAMALARI
                var eklenecekPersoneller = request.HedefPersonelIds ?? new List<int>();
                if (!eklenecekPersoneller.Contains(request.OlusturanPersonelId)) eklenecekPersoneller.Add(request.OlusturanPersonelId);

                foreach (var pid in eklenecekPersoneller.Distinct())
                {
                    _context.NotAtamalars.Add(new NotAtamalar_aip6
                    {
                        BilgiNotuId = yeniNot.Id,
                        HedefPersonelId = pid,
                        OkunduMu = (pid == request.OlusturanPersonelId),
                        AtanmaTarihi = DateTime.Now
                    });
                }

                // 5. TARİHÇE AKTARIMI (GÜNCELLENDİ: Değişken adı çakışması giderildi)
                if (request.SecilenGelismeIds != null && request.SecilenGelismeIds.Any())
                {
                    // ÇAKIŞMAYI ÖNLEMEK İÇİN YENİ İSİM VERDİK: gelismeHedefPersoneller
                    var gelismeHedefPersoneller = request.HedefPersonelIds ?? new List<int>();

                    // Oluşturan kişiyi de listeye garanti ekleyelim
                    if (!gelismeHedefPersoneller.Contains(request.OlusturanPersonelId))
                        gelismeHedefPersoneller.Add(request.OlusturanPersonelId);

                    var temizPersonelListesi = gelismeHedefPersoneller.Distinct().ToList();

                    // Seçilen gelişmeleri çekiyoruz
                    var secilenGelismeler = await _context.Gelismelers
                        .Where(g => request.SecilenGelismeIds.Contains(g.Id))
                        .OrderBy(g => g.Tarih)
                        .ToListAsync();

                    foreach (var eskiG in secilenGelismeler)
                    {
                        // A) Yeni Gelişmeyi Oluştur
                        var kopyaGelisme = new Gelismeler_aip6
                        {
                            BilgiNotuId = yeniNot.Id,
                            EkleyenPersonelId = eskiG.EkleyenPersonelId,
                            Aciklama = eskiG.Aciklama,
                            Tarih = DateTime.Now, // Yeni tarih
                            DosyaYolu = eskiG.DosyaYolu,
                            KaynakBilgiNotuId = eskiG.BilgiNotuId,
                            SonDuzenleyenId = eskiG.SonDuzenleyenId,
                            SonDuzenlemeTarihi = eskiG.SonDuzenlemeTarihi
                        };
                        _context.Gelismelers.Add(kopyaGelisme);

                        // ID oluşması için ara kayıt yapıyoruz
                        await _context.SaveChangesAsync();

                        // B) Varsa Düzenleme Geçmişini (History) Kopyala
                        var eskiGecmisKayitlari = await _context.GelismeGecmisis
                            .Where(gg => gg.GelismeId == eskiG.Id)
                            .ToListAsync();

                        if (eskiGecmisKayitlari.Any())
                        {
                            foreach (var hist in eskiGecmisKayitlari)
                            {
                                var yeniGecmis = new GelismeGecmisi_aip6
                                {
                                    GelismeId = kopyaGelisme.Id,
                                    EskiAciklama = hist.EskiAciklama,
                                    DegistirenPersonelId = hist.DegistirenPersonelId,
                                    DegisiklikTarihi = hist.DegisiklikTarihi
                                };
                                _context.GelismeGecmisis.Add(yeniGecmis);
                            }
                        }

                        // C) OKUNDU BİLGİLERİNİ OLUŞTUR
                        foreach (var pid in temizPersonelListesi)
                        {
                            bool olusturanMi = (pid == request.OlusturanPersonelId);

                            _context.GelismeOkunduBilgisis.Add(new GelismeOkunduBilgisi_aip6
                            {
                                GelismeId = kopyaGelisme.Id,
                                PersonelId = pid,
                                OkunduMu = olusturanMi, // Sadece oluşturan okumuş sayılır
                                OkunmaTarihi = olusturanMi ? DateTime.Now : null
                            });
                        }

                        // Hem geçmişi hem okundu bilgilerini toplu kaydet
                        await _context.SaveChangesAsync();
                    }
                }

                // 6. Eski Notları Kapat
                var eskiNotlar = await _context.BilgiNotlaris
                    .Where(bn => request.KaynakNotIds.Contains(bn.Id))
                    .ToListAsync();
                
                foreach (var not in eskiNotlar) not.Durum = "Kapali";

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Birleştirme dialogunda göstermek için kaynak notların gelişmelerini çeker
        public async Task<List<GelismeDto_aip6>> GetNotlardakiGelismelerAsync(List<int> notIds)
        {
            return await _context.Gelismelers
                .Where(g => notIds.Contains(g.BilgiNotuId))
                .Include(g => g.EkleyenPersonel)
                .Include(g => g.BilgiNotu).ThenInclude(b => b.Baslik) // Hangi nottan geldiğini göstermek için
                .OrderBy(g => g.Tarih)
                .Select(g => new GelismeDto_aip6
                {
                    Id = g.Id,
                    Tarih = (DateTime)g.Tarih,
                    EkleyenAd = g.EkleyenPersonel.AdSoyad,
                    Aciklama = g.Aciklama,
                    // Dialogda göstermek için kaynak bilgisi
                    KaynakBilgiNotuBaslik = $"#{g.BilgiNotu.Id} {g.BilgiNotu.Baslik.BaslikAdi}",
                    SeciliMi = true // Varsayılan hepsi seçili gelsin
                })
                .ToListAsync();
        }

        // Birleştirme ekranı için kaynak notların Konularını ve Kişiye Özel Notlarını çeker
        public async Task<List<BirlestirmeKaynakVeriDto>> GetBirlestirmeKaynakVerileriAsync(List<int> notIds, int userId)
        {
            var notlar = await _context.BilgiNotlaris
                .Where(bn => notIds.Contains(bn.Id))
                .Include(bn => bn.Baslik)
                .ToListAsync();

            var sonuc = new List<BirlestirmeKaynakVeriDto>();

            foreach (var not in notlar)
            {
                // O nota ait, SADECE bu kullanıcının notlarını çek
                var kisiselNotlar = await _context.YoneticiNotlaris
                    .Where(yn => yn.BilgiNotuId == not.Id && yn.PersonelId == userId)
                    .Select(yn => yn.Icerik)
                    .ToListAsync();

                sonuc.Add(new BirlestirmeKaynakVeriDto
                {
                    NotId = not.Id,
                    Baslik = not.Baslik.BaslikAdi,
                    Konu = not.Konu,
                    KisiselNotlar = kisiselNotlar
                });
            }

            return sonuc;
        }

        // Veritabanındaki toplam arşiv belgesi sayısını sayan metot
        public async Task<int> GetArsivBelgeSayisiAsync()
        {
            return await _context.ArsivBelgeleris.CountAsync();
        }
    }
}