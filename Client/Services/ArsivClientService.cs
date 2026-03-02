using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.DTOs;

namespace KurumsalBilgiNotu.Client.Services
{
    public class ArsivClientService
    {
        private readonly HttpClient _http;

        public ArsivClientService(HttpClient http)
        {
            _http = http;
        }

        // 1. Belge Yükleme (Multipart Form Data)
        public async Task Yukle(MultipartFormDataContent content)
        {
            var response = await _http.PostAsync("api/arsiv/yukle", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        // 2. Arama ve Listeleme
        // POST İle Arama
        public async Task<List<ArsivListeDto>> Ara(string aramaKelimesi = "")
        {
            // 1. İstek Paketini Hazırla
            var kriter = new ArsivAramaKriterleriDto
            {
                AramaKelimesi = aramaKelimesi ?? ""
            };

            // 2. POST Olarak Gönder (PostAsJsonAsync kullanıyoruz)
            var response = await _http.PostAsJsonAsync("api/arsiv/ara", kriter);

            // 3. Cevabı Oku
            if (response.IsSuccessStatusCode)
            {
                // Gelen veriyi listeye çevir
                return await response.Content.ReadFromJsonAsync<List<ArsivListeDto>>() ?? new();
            }
            else
            {
                // Hata varsa boş dön veya hata fırlat
                var hata = await response.Content.ReadAsStringAsync();
                Console.WriteLine("Arama Hatası: " + hata);
                return new List<ArsivListeDto>();
            }
        }

        public async Task<int> GetArsivBelgeSayisi()
        {
            // Sunucudan sayıyı istiyoruz
            return await _http.GetFromJsonAsync<int>("api/bilginotu/arsiv-belge-sayisi");
        }
    }
}