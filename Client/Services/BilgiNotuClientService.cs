using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace KurumsalBilgiNotu.Client.Services
{
    public class BilgiNotuClientService
    {
        private readonly HttpClient _http;
        public BilgiNotuClientService(HttpClient http) => _http = http;

        public async Task Kaydet(BilgiNotuEkleRequest_aip6 model)
        {
            await _http.PostAsJsonAsync("api/bilginotu/kaydet", model);
        }

        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> Listele(int kullaniciId, PersonelFiltreRequest_aip6 req)
        {
            var res = await _http.PostAsJsonAsync($"api/bilginotu/listele/{kullaniciId}", req);
            return await res.Content.ReadFromJsonAsync<PagedResult_aip6<BilgiNotuListeDto_aip6>>() ?? new();
        }

        public async Task<List<PersonelSecimDto_aip6>> GetPersonelSecimListesi()
        {
            var res = await _http.PostAsJsonAsync("api/bilginotu/personel-secim-listesi", new { });
            return await res.Content.ReadFromJsonAsync<List<PersonelSecimDto_aip6>>() ?? new();
        }

        // 1. Atananları Getir (POST ile)
        public async Task<List<PersonelSecimDto_aip6>> GetAtananPersoneller(int bilgiNotuId)
        {
            // ID'yi bir nesne içinde gönderiyoruz (IdRequest)
            var req = new IdRequest_aip6 { Id = bilgiNotuId };

            var response = await _http.PostAsJsonAsync("api/bilginotu/atananlar", req);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<PersonelSecimDto_aip6>>() ?? new();
            }
            return new List<PersonelSecimDto_aip6>();
        }

        // 2. Sonradan Personel Ekle
        public async Task SonradanPersonelEkle(BilgiNotuPersonelEkleRequest_aip6 request)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/personel-ekle", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Hata: {error}");
            }
        }

        public async Task<bool> PersonelYonetimYetkisiVarMi(int notId, int personelId)
        {
            var req = new NotYetkiRequest_aip6 { BilgiNotuId = notId, PersonelId = personelId };
            var response = await _http.PostAsJsonAsync("api/bilginotu/yetki-kontrol", req);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<bool>();
            }
            return false;
        }

        public async Task<BilgiNotuDetayDto_aip6?> GetDetay(int id)
        {
            var res = await _http.PostAsJsonAsync("api/bilginotu/detay", new IdRequest_aip6 { Id = id });
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<BilgiNotuDetayDto_aip6>();
        }

        public async Task GelismeEkle(GelismeEkleRequest_aip6 request)
        {
            await _http.PostAsJsonAsync("api/bilginotu/gelisme-ekle", request);
        }

        public async Task DurumDegistir(int id)
        {
            await _http.PostAsJsonAsync("api/bilginotu/durum-degistir", new IdRequest_aip6 { Id = id });
        }

        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> TumArsiviGetir(int skip, int take)
        {
            var request = new PersonelFiltreRequest_aip6 { Skip = skip, Take = take };
            var response = await _http.PostAsJsonAsync("api/bilginotu/tum-arsiv", request);
            return await response.Content.ReadFromJsonAsync<PagedResult_aip6<BilgiNotuListeDto_aip6>>()
                   ?? new PagedResult_aip6<BilgiNotuListeDto_aip6>();
        }

        public async Task GelismeGuncelle(int id, string aciklama,int personelId)
        {
            var req = new GelismeGuncelleRequest_aip6
            {
                Id = id,
                Aciklama = aciklama,
                DuzenleyenPersonelId = personelId
            };
            await _http.PostAsJsonAsync("api/bilginotu/gelisme-guncelle", req);
        }
        public async Task<List<GelismeGecmisiDto_aip6>> GetGelismeGecmisi(int gelismeId)
        {
            return await _http.GetFromJsonAsync<List<GelismeGecmisiDto_aip6>>($"api/bilginotu/gelisme-gecmisi/{gelismeId}") ?? new();
        }

        //---------------------------------------------------------------
        public async Task<List<RaporTaslakDto_aip6>> GetTaslaklar(int notId, int personelId)
        {
            var req = new NotYetkiRequest_aip6 { BilgiNotuId = notId, PersonelId = personelId };
            var res = await _http.PostAsJsonAsync("api/bilginotu/taslaklar", req);
            return await res.Content.ReadFromJsonAsync<List<RaporTaslakDto_aip6>>() ?? new();
        }

        public async Task TaslakKaydet(TaslakOlusturRequest_aip6 req)
        {
            // İsteği yap
            var response = await _http.PostAsJsonAsync("api/bilginotu/taslak-kaydet", req);

            // *** KRİTİK KONTROL ***
            if (!response.IsSuccessStatusCode)
            {
                // Hata varsa mesajı oku ve fırlat
                var hataMesaji = await response.Content.ReadAsStringAsync();
                throw new Exception($"Sunucu Hatası: {response.StatusCode} - {hataMesaji}");
            }
        }

        public async Task TaslakSil(int id)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/taslak-sil", new IdRequest_aip6 { Id = id });

            if (!response.IsSuccessStatusCode)
            {
                var hataMesaji = await response.Content.ReadAsStringAsync();
                throw new Exception($"Silme Hatası: {hataMesaji}");
            }
        }
        public async Task<RaporTaslakDto_aip6?> GetTaslakById(int id)
        {
            return await _http.GetFromJsonAsync<RaporTaslakDto_aip6>($"api/bilginotu/taslak/{id}");
        }

        public async Task OkunduIsaretle(int notId, int personelId)
        {
            var req = new NotYetkiRequest_aip6 { BilgiNotuId = notId, PersonelId = personelId };
            await _http.PostAsJsonAsync("api/bilginotu/okundu-isaretle", req);
        }

        public async Task<List<OkunduDetayDto>> GetOkunduDetay(int gelismeId)
        {
            return await _http.GetFromJsonAsync<List<OkunduDetayDto>>($"api/bilginotu/okundu-detay/{gelismeId}") ?? new();
        }

        public async Task<List<OkunduDetayDto>> GetNotOkunduDetay(int bilgiNotuId)
        {
            return await _http.GetFromJsonAsync<List<OkunduDetayDto>>($"api/bilginotu/not-okundu-detay/{bilgiNotuId}") ?? new();
        }

        public async Task PersonelCikar(int notId, int personelId)
        {
            var req = new NotYetkiRequest_aip6 { BilgiNotuId = notId, PersonelId = personelId };
            var response = await _http.PostAsJsonAsync("api/bilginotu/personel-cikar", req);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Hata: {error}");
            }
        }

        public async Task<List<PersonelSecimDto_aip6>> GetHiyerarşikListe(List<int> ids)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/hiyerarsi-getir", ids);
            return await response.Content.ReadFromJsonAsync<List<PersonelSecimDto_aip6>>() ?? new();
        }

        public async Task<List<YoneticiNotuDto>> GetYoneticiNotlari(int notId, int personelId)
        {
            var req = new NotYetkiRequest_aip6 { BilgiNotuId = notId, PersonelId = personelId };
            var res = await _http.PostAsJsonAsync("api/bilginotu/yonetici-notlari-getir", req);
            return await res.Content.ReadFromJsonAsync<List<YoneticiNotuDto>>() ?? new();
        }

        public async Task YoneticiNotuEkle(YoneticiNotuDto req)
        {
            await _http.PostAsJsonAsync("api/bilginotu/yonetici-notu-ekle", req);
        }

        public async Task YoneticiNotuSil(int id)
        {
            await _http.PostAsJsonAsync("api/bilginotu/yonetici-notu-sil", new IdRequest_aip6 { Id = id });
        }

        // Not ID listesini gönderip, bu notlardaki tekil personel listesini alır
        public async Task<List<PersonelSecimDto_aip6>> GetBirlestirilecekPersoneller(List<int> notIds)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/birlestirilecek-personeller", notIds);
            return await response.Content.ReadFromJsonAsync<List<PersonelSecimDto_aip6>>();
        }

        // Birleştirme isteğini sunucuya gönderir
        public async Task Birlestir(BilgiNotuBirlestirRequest_aip6 request)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/birlestir", request);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        // Parametre olarak personelId ekledik
        public async Task<PagedResult_aip6<BilgiNotuListeDto_aip6>> ListeleFiltreli(int personelId, BilgiNotuFiltreRequest_aip6 request)
        {
            // URL'nin sonuna ID'yi ekleyerek gönderiyoruz
            var response = await _http.PostAsJsonAsync($"api/bilginotu/listele-filtreli/{personelId}", request);
            return await response.Content.ReadFromJsonAsync<PagedResult_aip6<BilgiNotuListeDto_aip6>>();
        }

        public async Task<List<GelismeDto_aip6>> GetBirlestirilecekGelismeler(List<int> notIds)
        {
            var response = await _http.PostAsJsonAsync("api/bilginotu/birlestirilecek-gelismeler", notIds);
            return await response.Content.ReadFromJsonAsync<List<GelismeDto_aip6>>();
        }

        // Kaynak verileri (Konular, Notlar) getir
        public async Task<List<BirlestirmeKaynakVeriDto>> GetBirlestirmeKaynakVerileri(List<int> notIds, int userId)
        {
            var response = await _http.PostAsJsonAsync($"api/bilginotu/birlestirilecek-kaynaklar/{userId}", notIds);
            return await response.Content.ReadFromJsonAsync<List<BirlestirmeKaynakVeriDto>>() ?? new();
        }

        // Arşivdeki belge sayısını getiren metot
        public async Task<int> GetArsivBelgeSayisi()
        {
            try
            {
                return await _http.GetFromJsonAsync<int>("api/bilginotu/arsiv-belge-sayisi");
            }
            catch
            {
                return 0; // Hata olursa 0 dönsün, sayfa patlamasın
            }
        }
    }
}