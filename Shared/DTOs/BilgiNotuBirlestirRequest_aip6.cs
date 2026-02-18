using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuBirlestirRequest_aip6
    {
        // Birleştirilecek (Kaynak) Notların ID'leri
        public List<int> KaynakNotIds { get; set; } = new();

        // Yeni Oluşacak Notun Başlığı
        public int? BaslikId { get; set; }
        public string? YeniBaslikAdi { get; set; } // Listede yoksa yeni eklemek için

        // Yeni Oluşacak Notun Konusu
        [Required(ErrorMessage = "Konu alanı zorunludur.")]
        public string YeniKonu { get; set; } = null!;

        // İşlemi Yapan Personel (Yeni notun sahibi olacak)
        public int OlusturanPersonelId { get; set; }

        // Yeni Nota Atanacak Personellerin ID Listesi
        public List<int> HedefPersonelIds { get; set; } = new();
        
        // Eğer boş gelirse hiç gelişme aktarılmaz. 
        public List<int> SecilenGelismeIds { get; set; } = new();

    }
}