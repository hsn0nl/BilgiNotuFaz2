using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuFiltreRequest_aip6
    {
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;

        // FİLTRELER
        public string? AramaMetni { get; set; } // Başlık veya Konu için
        public string? Durum { get; set; }      // "Acik", "Kapali" veya "Tümü"

        // SENİN İSTEDİĞİN GİBİ: Tek Tarih
        // Kullanıcı buradan tarih seçerse, veritabanındaki oluşturulma tarihi BU GÜN olanları getireceğiz.
        public DateTime? Tarih { get; set; }
    }
}
