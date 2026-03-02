using KurumsalBilgiNotu.Server.Services;
using KurumsalBilgiNotu.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using System.IO;
namespace KurumsalBilgiNotu.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BilgiNotuController : ControllerBase
    {
        private readonly BilgiNotuService _service;

        public BilgiNotuController(BilgiNotuService service)
        {
            _service = service;
        }

        [HttpPost("kaydet")]
        public async Task<IActionResult> Kaydet([FromBody] BilgiNotuEkleRequest_aip6 request)
        {
            await _service.KaydetAsync(request);
            return Ok();
        }

        // Listeleme (Kullanıcı ID'sini şimdilik parametre olarak alıyoruz, ilerde Token'dan alırız)
        [HttpPost("listele/{kullaniciId}")]
        public async Task<IActionResult> Listele(int kullaniciId, [FromBody] PersonelFiltreRequest_aip6 request)
        {
            return Ok(await _service.ListeleAsync(request, kullaniciId));
        }

        [HttpPost("personel-secim-listesi")]
        public async Task<IActionResult> GetPersonelSecimListesi([FromBody] object empty)
        {
            return Ok(await _service.GetPersonelSecimListesiAsync());
        }

        [HttpPost("detay")]
        public async Task<IActionResult> GetDetay([FromBody] IdRequest_aip6 request)
        {
            var result = await _service.GetDetayAsync(request.Id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("gelisme-ekle")]
        public async Task<IActionResult> GelismeEkle([FromBody] GelismeEkleRequest_aip6 request)
        {
            await _service.GelismeEkleAsync(request);
            return Ok();
        }

        //[HttpGet("rapor-pdf/{id}")]
        //public async Task<IActionResult> RaporPdf(int id)
        //{
        //    try
        //    {
        //        // Servisten byte dizisi (PDF) geliyor
        //        byte[] pdfBytes = await _service.RaporuPdfOlarakGetirAsync(id);

        //        // Tarayıcıya "Bu bir PDF dosyasıdır" diyerek gönderiyoruz
        //        return File(pdfBytes, "application/pdf", $"BilgiNotu_{id}.pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        //[HttpPost("rapor-pdf-indir")]
        //public async Task<IActionResult> RaporPdfIndir([FromBody] RaporIstegiDto_aip6 request)
        //{
        //    try
        //    {
        //        // Servisten byte dizisi (PDF) geliyor
        //        byte[] pdfBytes = await _service.RaporuPdfOlarakGetirAsync(request.BilgiNotuId, request.SeciliGelismeIds);

        //        // Tarayıcıya dosya olarak gönder
        //        return File(pdfBytes, "application/pdf", $"BilgiNotu_{request.BilgiNotuId}.pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpPost("rapor-excel-indir")]
        public async Task<IActionResult> RaporExcelIndir([FromBody] RaporIstegiDto_aip6 request)
        {
            try
            {
                // 1. Veriyi Veritabanından Çek
                // (Servisindeki GetDetayAsync metodunu kullanıyoruz)
                var detay = await _service.GetDetayAsync(request.BilgiNotuId);
                if (detay == null) return NotFound("Kayıt bulunamadı");

                // 2. Şablon Yolunu Bul
                var sablonYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Sablonlar", "BilgiNotuSablon.xlsx");
                if (!System.IO.File.Exists(sablonYolu)) return NotFound("Şablon dosyası sunucuda bulunamadı.");

                // 3. Seçili Gelişmeleri Filtrele ve Hazırla
                var seciliGelismeler = detay.Gelismeler
                    .Where(g => request.SeciliGelismeIds.Contains(g.Id))
                    .OrderBy(g => g.Tarih)
                    .Select(g => new {
                        Tarih = g.Tarih.ToString("dd.MM.yyyy HH:mm"),
                        Aciklama = g.Aciklama,
                        Ekleyen = g.EkleyenAd
                    })
                    .ToList();

                // 4. Şablona Gönderilecek Veri Paketi (Value Object)
                var value = new
                {
                    Baslik = detay.Baslik,
                    Tarih = detay.Tarih.ToString("dd.MM.yyyy"),
                    Birim = detay.BirimAdi,
                    Konu = detay.Konu,
                    Gelismeler = seciliGelismeler // MiniExcel bunu görünce otomatik liste yapacak
                };

                // 5. MemoryStream ile RAM'de Excel Oluştur
                using (var stream = new MemoryStream())
                {
                    // Şablonu (sablonYolu) kullanarak, verileri (value) içine bas ve sonucu (stream) e yaz.
                    await MiniExcel.SaveAsByTemplateAsync(stream, sablonYolu, value);

                    // Stream'in başına dön (Önemli!)
                    stream.Seek(0, SeekOrigin.Begin);

                    // Dosyayı İstemciye Gönder
                    string dosyaAdi = $"BilgiNotu_{detay.Id}.xlsx";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", dosyaAdi);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Excel oluşturulurken hata: " + ex.Message);
            }
        }

        [HttpPost("durum-degistir")]
        public async Task<IActionResult> DurumDegistir([FromBody] IdRequest_aip6 request)
        {
            await _service.DurumDegistirAsync(request.Id);
            return Ok();
        }

        [HttpPost("tum-arsiv")]
        public async Task<IActionResult> GetTumArsiv([FromBody] PersonelFiltreRequest_aip6 request)
        {
            // Request içindeki Skip/Take'i kullanıyoruz, UserId'ye gerek yok.
            var result = await _service.GetTumArsivAsync(request.Skip, request.Take);
            return Ok(result);
        }

        [HttpPost("gelisme-guncelle")]
        public async Task<IActionResult> GelismeGuncelle([FromBody] GelismeGuncelleRequest_aip6 request)
        {
            await _service.GelismeGuncelleAsync(request);
            return Ok();
        }

        // 1. Atanan Personelleri Getir (POST isteği ile)
        [HttpPost("atananlar")]
        public async Task<IActionResult> GetAtananPersoneller([FromBody] IdRequest_aip6 request)
        {
            var result = await _service.GetAtananPersonellerAsync(request.Id);
            return Ok(result);
        }

        // 2. Sonradan Personel Ekle
        [HttpPost("personel-ekle")]
        public async Task<IActionResult> SonradanPersonelEkle([FromBody] BilgiNotuPersonelEkleRequest_aip6 request)
        {
            await _service.SonradanPersonelEkleAsync(request);
            return Ok(); // Başarılı, geriye veri dönmeye gerek yok (200 OK)
        }

        // Yetki Kontrolü (POST ile ID ve UserId alıyoruz)
        [HttpPost("yetki-kontrol")]
        public async Task<IActionResult> YetkiKontrol([FromBody] NotYetkiRequest_aip6 request)
        {
            var sonuc = await _service.PersonelYonetimYetkisiVarMiAsync(request.BilgiNotuId, request.PersonelId);
            return Ok(sonuc);
        }

        [HttpGet("gelisme-gecmisi/{id}")]
        public async Task<IActionResult> GetGelismeGecmisi(int id)
        {
            var list = await _service.GetGelismeGecmisiAsync(id);
            return Ok(list);
        }
        //-------------------------------------------------------

        [HttpPost("taslaklar")]
        public async Task<IActionResult> GetTaslaklar([FromBody] NotYetkiRequest_aip6 req)
        {
            // NotYetkiRequest içinde BilgiNotuId ve PersonelId zaten var, onu tekrar kullanıyorum pratik olsun diye
            return Ok(await _service.GetKisiselTaslaklarAsync(req.BilgiNotuId, req.PersonelId));
        }

        [HttpPost("taslak-kaydet")]
        public async Task<IActionResult> TaslakKaydet([FromBody] TaslakOlusturRequest_aip6 req)
        {
            try
            {
                await _service.TaslakKaydetAsync(req);
                return Ok();
            }
            catch (Exception ex)
            {
                // InnerException varsa onu da mesaja ekle ki asıl sorunu görelim
                var hataMesaji = ex.InnerException != null
                                 ? $"{ex.Message} || DETAY: {ex.InnerException.Message}"
                                 : ex.Message;

                return BadRequest(hataMesaji);
            }
        }

        [HttpPost("taslak-sil")]
        public async Task<IActionResult> TaslakSil([FromBody] IdRequest_aip6 req)
        {
            await _service.TaslakSilAsync(req.Id);
            return Ok();
        }

        [HttpGet("taslak/{id}")]
        public async Task<IActionResult> GetTaslak(int id)
        {
            return Ok(await _service.GetTaslakByIdAsync(id));
        }

        [HttpPost("okundu-isaretle")]
        public async Task<IActionResult> OkunduIsaretle([FromBody] NotYetkiRequest_aip6 req)
        {
            // NotYetkiRequest içinde BilgiNotuId ve PersonelId var, onları kullanıyoruz
            await _service.OkunduIsaretleAsync(req.BilgiNotuId, req.PersonelId);
            return Ok();
        }

        [HttpGet("okundu-detay/{gelismeId}")]
        public async Task<IActionResult> GetOkunduDetay(int gelismeId)
        {
            return Ok(await _service.GetOkunduBilgisiListesiAsync(gelismeId));
        }

        [HttpGet("not-okundu-detay/{id}")]
        public async Task<IActionResult> GetNotOkunduDetay(int id)
        {
            return Ok(await _service.GetNotOkunduDetayAsync(id));
        }

        [HttpPost("personel-cikar")]
        public async Task<IActionResult> PersonelCikar([FromBody] NotYetkiRequest_aip6 request)
        {
            await _service.PersonelCikarAsync(request.BilgiNotuId, request.PersonelId);
            return Ok();
        }

        [HttpPost("hiyerarsi-getir")]
        public async Task<IActionResult> GetHiyerarşikListe([FromBody] List<int> ids)
        {
            var result = await _service.GetHiyerarşikPersonelListesiAsync(ids);
            return Ok(result);
        }

        [HttpPost("yonetici-notlari-getir")]
        public async Task<IActionResult> GetYoneticiNotlari([FromBody] NotYetkiRequest_aip6 req)
        {
            return Ok(await _service.GetYoneticiNotlariAsync(req.BilgiNotuId, req.PersonelId));
        }

        [HttpPost("yonetici-notu-ekle")]
        public async Task<IActionResult> EkleYoneticiNotu([FromBody] YoneticiNotuDto req)
        {
            await _service.YoneticiNotuEkleAsync(req);
            return Ok();
        }

        [HttpPost("yonetici-notu-sil")]
        public async Task<IActionResult> SilYoneticiNotu([FromBody] IdRequest_aip6 req)
        {
            await _service.YoneticiNotuSilAsync(req.Id);
            return Ok();
        }

        [HttpPost("birlestirilecek-personeller")]
        public async Task<IActionResult> GetBirlestirilecekPersoneller([FromBody] List<int> notIds)
        {
            var list = await _service.GetNotlardakiPersonellerAsync(notIds);
            return Ok(list);
        }

        [HttpPost("birlestir")]
        public async Task<IActionResult> Birlestir([FromBody] BilgiNotuBirlestirRequest_aip6 request)
        {
            await _service.BirlestirVeKaydetAsync(request);
            return Ok(new { message = "Birleştirme başarılı." });
        }

        // YENİ VE DÜZELTİLMİŞ FİLTRELEME ENDPOINT'İ
        [HttpPost("listele-filtreli/{kullaniciId}")]
        public async Task<IActionResult> ListeleFiltreli(int kullaniciId, [FromBody] BilgiNotuFiltreRequest_aip6 request)
        {
            // Kullanıcı ID'sini artık URL'den alıyoruz, hata vermeyecek.
            var result = await _service.ListeleFiltreliAsync(request, kullaniciId);
            return Ok(result);
        }

        // GELİŞME SEÇEREK BİRLEŞTİRME
        [HttpPost("birlestirilecek-gelismeler")]
        public async Task<IActionResult> GetBirlestirilecekGelismeler([FromBody] List<int> notIds)
        {
            var list = await _service.GetNotlardakiGelismelerAsync(notIds);
            return Ok(list);
        }

        [HttpPost("birlestirilecek-kaynaklar/{userId}")]
        public async Task<IActionResult> GetBirlestirilecekKaynaklar(int userId, [FromBody] List<int> notIds)
        {
            var list = await _service.GetBirlestirmeKaynakVerileriAsync(notIds, userId);
            return Ok(list);
        }
        [HttpGet("arsiv-belge-sayisi")]
        public async Task<IActionResult> GetArsivBelgeSayisi()
        {
            var count = await _service.GetArsivBelgeSayisiAsync();
            return Ok(count);
        }
    }
}