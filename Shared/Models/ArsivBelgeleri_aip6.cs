using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("arsiv_belgeleri")]
    public class ArsivBelgeleri_aip6
    {
        [Key, Column("id")]
        public int Id { get; set; }

        [Column("baslik")]
        public string Baslik { get; set; } = null!;

        [Column("dosya_yolu")]
        public string DosyaYolu { get; set; } = null!;

        [Column("ocr_metni")]
        public string? OcrMetni { get; set; } // İçerik Araması İçin

        [Column("tarih")]
        public DateTime Tarih { get; set; }

        [Column("yukleyen_personel_id")]
        public int? YukleyenPersonelId { get; set; }

        [Column("konu")]
        public string? Konu { get; set; } // Dosyanın özel adı
    }
}