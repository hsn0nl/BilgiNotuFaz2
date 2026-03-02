using KurumsalBilgiNotu.Shared.DTOs;
using KurumsalBilgiNotu.Shared.Models; // Shared referansı sayesinde Personel'i tanır
using System.Net.Http.Json;

namespace KurumsalBilgiNotu.Client.Services
{
    public class UserStateService
    {
        private readonly HttpClient _http;

        // Aktif Kullanıcı (O an seçili olan)
        public Personel_aip6? CurrentUser { get; private set; }

        // Kullanıcı değiştiğinde sayfaları yenilemek için olay (Event)
        public event Action? OnChange;

        public UserStateService(HttpClient http)
        {
            _http = http;
        }

        // Dropdown'ı doldurmak için
        public async Task<List<Personel_aip6>> GetUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<Personel_aip6>>("api/auth/users") ?? new List<Personel_aip6>();
        }

        // Kullanıcı değiştirildiğinde çalışır
        /*public async Task SwitchUser(int userId)
        {
            // Backend'den FULL hiyerarşi ile çekiyoruz
            var user = await _http.GetFromJsonAsync<Personel_aip6>($"api/auth/login/{userId}");

            if (user != null)
            {
                CurrentUser = user;
                NotifyStateChanged();
            }
        }*/

        // Kullanıcı değiştirildiğinde çalışır
        public async Task SwitchUser(int userId)
        {
            try
            {
                // 1. ID'yi kutuya (DTO) koyuyoruz
                var request = new IdRequest_aip6 { Id = userId };

                // 2. Server'a POST olarak JSON formatında gönderiyoruz
                var response = await _http.PostAsJsonAsync("api/auth/login", request);

                if (response.IsSuccessStatusCode)
                {
                    // 3. Gelen cevabı (Personel nesnesini) okuyoruz
                    var user = await response.Content.ReadFromJsonAsync<Personel_aip6>();

                    if (user != null)
                    {
                        CurrentUser = user;
                        NotifyStateChanged();
                    }
                }
                else
                {
                    Console.WriteLine("Kullanıcı değiştirme hatası: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: " + ex.Message);
            }
        }

        // BU METODU EKLE: Sayfalarda yetki kontrolü bununla yapılacak
        public bool YetkisiVarMi(string yetkiKodu)
        {
            if (CurrentUser == null) return false;

            // Admin veya Yönetici ise her şeye yetkisi olsun (Opsiyonel, istersen kaldırabilirsin)
            if (CurrentUser.Rol?.Ad == "Admin" || CurrentUser.Rol?.Ad == "Daire Başkanı") return true;

            if (CurrentUser.YetkiKodlari == null) return false;
            // Listede bu kod var mı?
            return CurrentUser.YetkiKodlari.Contains(yetkiKodu);
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
