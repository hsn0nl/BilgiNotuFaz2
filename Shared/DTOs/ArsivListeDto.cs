using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class ArsivListeDto
    {
        public int Id { get; set; }              // Kaydın ID'si
        public DateTime Tarih { get; set; }      // Ne zaman oluşturuldu?
        public string Baslik { get; set; }       // Başlık veya Konu
        public string Ozet { get; set; }         // Listede görünecek kısa metin
        public BelgeTuru Tur { get; set; }       // Mavi İkon mu, Kırmızı İkon mu?
        public string? DosyaYolu { get; set; }   // Eğer PDF ise dosya yolu (Tıklayınca açmak için)
        public string DosyaAdi { get; set; } // YENİ ALAN
    }

    public enum BelgeTuru
    {
        SistemNotu = 1,  // Uygulama içinden yazılanlar (Mavi)
        ArsivPdf = 2     // Taranıp yüklenenler (Kırmızı)
    }
}