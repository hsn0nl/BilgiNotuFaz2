using System.Net.Http.Json;
using KurumsalBilgiNotu.Shared.Models; // Shared referansı sayesinde Personel'i tanır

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
        public async Task SwitchUser(int userId)
        {
            // Backend'den FULL hiyerarşi ile çekiyoruz
            var user = await _http.GetFromJsonAsync<Personel_aip6>($"api/auth/login/{userId}");

            if (user != null)
            {
                CurrentUser = user;
                NotifyStateChanged();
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
