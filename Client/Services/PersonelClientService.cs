using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Client.Services
{
    public class PersonelClientService
    {
        private readonly HttpClient _http;

        public PersonelClientService(HttpClient http)
        {
            _http = http;
        }

        public async Task<PagedResult_aip6<PersonelGridDto_aip6>> GetPersoneller(PersonelFiltreRequest_aip6 request)
        {
            // POST isteği atıyoruz
            var response = await _http.PostAsJsonAsync("api/personel/list", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<PagedResult_aip6<PersonelGridDto_aip6>>();
            }

            return new PagedResult_aip6<PersonelGridDto_aip6>(); // Hata varsa boş dön
        }
    }
}