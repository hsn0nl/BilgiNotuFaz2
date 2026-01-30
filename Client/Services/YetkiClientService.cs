using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Client.Services
{
    public class YetkiClientService
    {
        private readonly HttpClient _http;
        public YetkiClientService(HttpClient http) => _http = http;

        // --- SADECE PERSONEL METODLARI KALDI ---

        public async Task<List<PersonelListesiDto_aip6>> GetPersonelListesi()
        {
            var res = await _http.PostAsJsonAsync("api/yetki/personel-listesi", new { });
            return await res.Content.ReadFromJsonAsync<List<PersonelListesiDto_aip6>>() ?? new();
        }

        public async Task<List<YetkiDto_aip6>> GetPersonelYetkiler(int personelId)
        {
            var res = await _http.PostAsJsonAsync("api/yetki/personel-yetkiler", new IdRequest_aip6 { Id = personelId });
            return await res.Content.ReadFromJsonAsync<List<YetkiDto_aip6>>() ?? new();
        }

        public async Task PersonelYetkiKaydet(int personelId, IEnumerable<int> yetkiIds)
        {
            var req = new PersonelYetkiUpdateRequest_aip6
            {
                PersonelId = personelId,
                SeciliYetkiIdleri = yetkiIds.ToList()
            };
            await _http.PostAsJsonAsync("api/yetki/personel-guncelle", req);
        }
    }
}