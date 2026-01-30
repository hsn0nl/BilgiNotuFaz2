using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Client.Services
{
    public class SablonClientService
    {
        private readonly HttpClient _http;

        public SablonClientService(HttpClient http) => _http = http;

        public async Task<List<RaporSablonDto_aip6>> GetSablonlar(int personelId)
        {
            return await _http.GetFromJsonAsync<List<RaporSablonDto_aip6>>($"api/sablon/list/{personelId}") ?? new();
        }

        public async Task Kaydet(RaporSablonDto_aip6 model)
        {
            await _http.PostAsJsonAsync("api/sablon/kaydet", model);
        }

        public async Task Sil(int id)
        {
            await _http.PostAsJsonAsync($"api/sablon/sil/{id}", new { });
        }
    }
}