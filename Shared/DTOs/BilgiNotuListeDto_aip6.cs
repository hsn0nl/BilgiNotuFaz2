using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuListeDto_aip6
    {
        public int Id { get; set; }
        public string BaslikAdi { get; set; } = null!;
        public string Konu { get; set; } = null!; // Belki sadece ilk 50 karakteri gösteririz
        public DateTime Tarih { get; set; }
        public string OlusturanPersonelAd { get; set; } = null!;
        public string Durum { get; set; } = null!; // Acik, Kapali
        public bool OkunduMu { get; set; } // Giriş yapan kişi okudu mu?

        // YENİ: Okundu Durumu
        // 0: Henüz okunmadı
        // 1: Gri Tik (Ben okudum ama herkes okumadı)
        // 2: Mavi Tik (Herkes okudu)
        public int OkunduDurumu { get; set; }
        public bool BirlesimMi { get; set; }
    }
}
