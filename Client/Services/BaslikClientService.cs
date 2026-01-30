using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Client.Services
{
    public class BaslikClientService
    {
        private readonly HttpClient _http;
        public BaslikClientService(HttpClient http) => _http = http;

        public async Task<PagedResult_aip6<BaslikDto_aip6>> Listele(BaslikListeRequest_aip6 req)
        {
            var res = await _http.PostAsJsonAsync("api/baslik/list", req);
            return await res.Content.ReadFromJsonAsync<PagedResult_aip6<BaslikDto_aip6>>() ?? new();
        }

        public async Task Kaydet(BaslikDto_aip6 model)
        {
            await _http.PostAsJsonAsync("api/baslik/kaydet", model);
        }

        public async Task Sil(int id)
        {
            await _http.PostAsJsonAsync("api/baslik/sil", new IdRequest_aip6 { Id = id });
        }
    }
}