using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuEkleRequest_aip6
    {
        public int? BaslikId { get; set; } // Konu Başlığı (Örn: Araç Arızası)
        public string? YeniBaslikAdi { get; set; }

        public string Konu { get; set; } = null!; // Detaylı Açıklama
        public int OlusturanPersonelId { get; set; } // Kim oluşturuyor?

        // Notun kimlere gideceği listesi (Personel ID'leri)
        public List<int> HedefPersonelIds { get; set; } = new();
    }
}
