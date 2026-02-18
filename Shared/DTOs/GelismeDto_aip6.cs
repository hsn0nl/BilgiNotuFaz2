using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class GelismeDto_aip6
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string EkleyenAd { get; set; } = null!;
        public string Aciklama { get; set; } = null!;
        public string? DosyaYolu { get; set; }
        public bool SeciliMi { get; set; } = false; // Checkbox için
        // YENİ ALANLAR:
        public string? SonDuzenleyenAd { get; set; }
        public DateTime? SonDuzenlemeTarihi { get; set; }

        // YENİ: Okundu Durumu
        // 0: Henüz kimse okumadı (veya ben okumadım)
        // 1: Gri Tik (Ben okudum ama herkes okumadı)
        // 2: Mavi Tik (Herkes okudu)
        public int OkunduDurumu { get; set; }

        // YENİ: Bu gelişme hangi nottan geldi?
        public int? KaynakBilgiNotuId { get; set; }
        public string? KaynakBilgiNotuBaslik { get; set; } // Tabloda göstermek için
    }

}

