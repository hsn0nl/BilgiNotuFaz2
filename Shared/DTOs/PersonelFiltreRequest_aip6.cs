using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelFiltreRequest_aip6
    {
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10; // Varsayılan sayfa boyutu
        public string? AramaMetni { get; set; } // Ad, Soyad veya Sicil no araması için
        public int? AmirlikId { get; set; } // Belirli bir amirliğe göre filtreleme

        // Sıralama (Opsiyonel, şimdilik isme göre varsayarız ama buraya eklenebilir)
        public string? SiralamaKolonu { get; set; }
        public bool ArtanSiralama { get; set; } = true;

        // Kolon Bazlı Filtreler
        public string? Sicil { get; set; }
        public string? AdSoyad { get; set; }
        public string? Birim { get; set; } // BirimAdi filtresi için
        public bool? AktifMi { get; set; } // Durum filtresi için
        public string? Rol { get; set; } // "Müdür", "Amir" araması için
    }
}
