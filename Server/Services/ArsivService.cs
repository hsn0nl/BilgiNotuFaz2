using Docnet.Core;
using Docnet.Core.Models;
using KurumsalBilgiNotu.Server.Models; // DB Context'in olduğu yer
using KurumsalBilgiNotu.Shared.DTOs; // DTO'ların olduğu yer
using KurumsalBilgiNotu.Shared.Models; // Entity'lerin olduğu yer
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Text;
using Tesseract;

namespace KurumsalBilgiNotu.Server.Services
{
    public class ArsivService
    {
        private readonly BilgiNotuDBContext_aip6 _context;
        private readonly IWebHostEnvironment _env;

        public ArsivService(BilgiNotuDBContext_aip6 context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task ArsivBelgeYukleAsync(IFormFile dosya, string baslik, int personelId)
        {
            // 1. Dosyayı Fiziksel Olarak Kaydet
            var uploadsPath = Path.Combine(_env.WebRootPath, "arsiv_belgeleri");
            if (!Directory.Exists(uploadsPath)) Directory.CreateDirectory(uploadsPath);

            var dosyaAdi = $"{Guid.NewGuid()}_{dosya.FileName}";
            var tamYol = Path.Combine(uploadsPath, dosyaAdi);

            using (var stream = new FileStream(tamYol, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            // 2. OCR İŞLEMİ BAŞLIYOR (Sihirli Kısım)
            var ocrMetni = OcrIsleminiBaslat(tamYol);

            // 3. Veritabanına Kaydet
            var yeniArsiv = new ArsivBelgeleri_aip6 // Bu entity'i oluşturmuştuk
            {
                Baslik = baslik,
                Konu = dosyaAdi,         // YENİ: Dosyanın Özel Adı
                DosyaYolu = "arsiv_belgeleri/" + dosyaAdi,
                OcrMetni = ocrMetni, // Tüm metni buraya gömüyoruz
                Tarih = DateTime.Now,
                YukleyenPersonelId = personelId
            };

            _context.ArsivBelgeleris.Add(yeniArsiv);
            await _context.SaveChangesAsync();
        }

        private string OcrIsleminiBaslat(string pdfYolu)
        {
            var sb = new StringBuilder();
            var tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");

            // Docnet ile PDF'i aç
            using (var docReader = DocLib.Instance.GetDocReader(pdfYolu, new PageDimensions(2.0))) // 2.0 Scale: Yazıları büyüt ki daha net okunsun
            {
                var sayfaSayisi = docReader.GetPageCount();

                // Tesseract Motorunu Başlat
                using (var engine = new TesseractEngine(tessDataPath, "tur", EngineMode.Default))
                {
                    // Sayfa Sayfa Dön
                    for (int i = 0; i < sayfaSayisi; i++)
                    {
                        using (var pageReader = docReader.GetPageReader(i))
                        {
                            // A) Sayfayı Ham Resim (Byte Dizisi) Olarak Al
                            var rawBytes = pageReader.GetImage();
                            var width = pageReader.GetPageWidth();
                            var height = pageReader.GetPageHeight();

                            // B) ImageSharp ile Bunu Tesseract'ın Anlayacağı Formata Çevir
                            // Docnet genelde BGRA32 formatında verir
                            using (var image = Image.LoadPixelData<Bgra32>(rawBytes, width, height))
                            {
                                // Resmi işlemeye uygun hale getir (Siyah/Beyaz yapmak başarıyı artırır)
                                image.Mutate(x => x.BlackWhite());

                                // Resmi bellekte bir akışa (Stream) çevir
                                using (var ms = new MemoryStream())
                                {
                                    image.SaveAsPng(ms);
                                    ms.Position = 0;

                                    // C) Tesseract ile Oku
                                    using (var img = Pix.LoadFromMemory(ms.ToArray()))
                                    {
                                        using (var page = engine.Process(img))
                                        {
                                            var text = page.GetText();
                                            sb.AppendLine(text);
                                            sb.AppendLine("--- SAYFA SONU ---"); // Sayfa ayracı
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return sb.ToString();
        }

        // --- HİBRİT ARAMA VE LİSTELEME ---
        public async Task<List<ArsivListeDto>> ArsivAraAsync(string aramaKelimesi)
        {
            var sonucListesi = new List<ArsivListeDto>();
            aramaKelimesi = aramaKelimesi?.ToLower() ?? "";

            // 1. SORGU: Sistem Notlarını Çek (GÜNCELLENDİ)
            var sistemNotlariQuery = _context.BilgiNotlaris
                .Include(x => x.Baslik) // <--- JOIN İŞLEMİ (Başlığı çekebilmek için)
                .AsNoTracking()
                .Where(x => x.Durum == "Kapali");

            if (!string.IsNullOrEmpty(aramaKelimesi))
            {
                // Hem konuda hem de başlık isminde arama yapalım
                sistemNotlariQuery = sistemNotlariQuery.Where(x =>
                    x.Konu.ToLower().Contains(aramaKelimesi) ||
                    (x.Baslik != null && x.Baslik.BaslikAdi.ToLower().Contains(aramaKelimesi))
                );
            }

            var sistemListesi = await sistemNotlariQuery
                .OrderByDescending(x => x.Tarih)
                .Take(50)
                .Select(x => new ArsivListeDto
                {
                    Id = x.Id,
                    Tarih = (DateTime)x.Tarih,
                    // Eğer Başlık Tanımı silinmişse veya yoksa 'Genel' yazsın, varsa adını yazsın
                    Baslik = x.Baslik != null ? x.Baslik.BaslikAdi : "Genel Bilgi Notu",
                    Ozet = x.Konu.Length > 100 ? x.Konu.Substring(0, 97) + "..." : x.Konu,
                    Tur = BelgeTuru.SistemNotu,
                    DosyaYolu = null
                })
                .ToListAsync();

            // 2. SORGU: Taranmış PDF'leri Çek (AYNI KALDI)
            var pdfQuery = _context.ArsivBelgeleris.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(aramaKelimesi))
            {
                pdfQuery = pdfQuery.Where(x =>
                    x.Baslik.ToLower().Contains(aramaKelimesi) ||
                    // 2. (YENİ) Dosya Adında / Konuda Ara (Örn: "Mali Tablo")
                    (x.Konu != null && x.Konu.ToLower().Contains(aramaKelimesi)) ||
                    // 3. (YENİ) Fiziksel Dosya Yolunda Ara (Örn: "Odev2.pdf")
                    x.DosyaYolu.ToLower().Contains(aramaKelimesi) ||
                    (x.OcrMetni != null && x.OcrMetni.ToLower().Contains(aramaKelimesi))
                );
            }

            var pdfListesi = await pdfQuery
                .OrderByDescending(x => x.Tarih)
                .Take(50)
                .Select(x => new ArsivListeDto
                {
                    Id = x.Id,
                    Tarih = x.Tarih,
                    Baslik = x.Baslik,
                    DosyaAdi = x.Konu ?? x.DosyaYolu,
                    Ozet = x.OcrMetni != null
                        ? (x.OcrMetni.Length > 100 ? x.OcrMetni.Substring(0, 97) + "..." : x.OcrMetni)
                        : "İçerik metni bulunamadı.",
                    Tur = BelgeTuru.ArsivPdf,
                    DosyaYolu = x.DosyaYolu
                })
                .ToListAsync();

            // 3. BİRLEŞTİR VE SIRALA
            var hibritListe = sistemListesi
                .Concat(pdfListesi)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return hibritListe;
        }
        public async Task<int> GetArsivBelgeSayisiAsync()
        {
            // Sadece ArsivBelgeleris tablosundaki kayıt sayısını döndürür
            return await _context.ArsivBelgeleris.CountAsync();
        }
    }
}