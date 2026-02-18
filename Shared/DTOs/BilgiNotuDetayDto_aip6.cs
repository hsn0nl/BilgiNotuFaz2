using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuDetayDto_aip6
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = null!;
        public string Konu { get; set; } = null!;
        public DateTime Tarih { get; set; }
        public string OlusturanAd { get; set; } = null!;
        public string Durum { get; set; } = null!; // Acik, Kapali
        public string BirimAdi { get; set; } = null!; // Rapor için lazım

        // YENİ: Birleştirme Bilgileri
        public bool BirlestirmeMi { get; set; }
        public string? BirlestirenPersonelAd { get; set; }
        // Birleşen eski notların ID ve Başlıkları (Örn: "15 - Yıllık Rapor")
        public List<string> BilesenNotBilgileri { get; set; } = new();

        public List<GelismeDto_aip6> Gelismeler { get; set; } = new();
    }
}