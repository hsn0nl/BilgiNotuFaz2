using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("gelismeler")]
    public partial class Gelismeler_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("bilgi_notu_id")]
        public int BilgiNotuId { get; set; }
        [Column("ekleyen_personel_id")]
        public int EkleyenPersonelId { get; set; }
        [Column("aciklama")]
        public string Aciklama { get; set; } = null!;
        [Column("tarih", TypeName = "timestamp without time zone")]
        public DateTime? Tarih { get; set; }
        [Column("dosya_yolu")]
        [StringLength(500)]
        public string? DosyaYolu { get; set; }

        [ForeignKey("BilgiNotuId")]
        [InverseProperty("Gelismelers")]
        public virtual BilgiNotlari_aip6 BilgiNotu { get; set; } = null!;
        [ForeignKey("EkleyenPersonelId")]
        [InverseProperty("Gelismelers")]
        public virtual Personel_aip6 EkleyenPersonel { get; set; } = null!;

        // YENİ EKLENEN KOLONLAR
        [Column("son_duzenleyen_id")]
        public int? SonDuzenleyenId { get; set; }

        [Column("son_duzenleme_tarihi", TypeName = "timestamp without time zone")]
        public DateTime? SonDuzenlemeTarihi { get; set; }

        // Eğer bu gelişme birleştirme sonucu geldiyse, orijinal notun ID'si burada duracak
        [Column("kaynak_bilgi_notu_id")]
        public int? KaynakBilgiNotuId { get; set; }

        [ForeignKey("KaynakBilgiNotuId")]
        public virtual BilgiNotlari_aip6? KaynakBilgiNotu { get; set; }

        // İlişki (Personel tablosuna)
        [ForeignKey("SonDuzenleyenId")]
        [InverseProperty("DuzenlenenGelismeler")] // Personel modeline bu ismi ekleyeceğiz
        public virtual Personel_aip6? SonDuzenleyen { get; set; }

        // Geçmiş Listesi
        [InverseProperty("Gelisme")]
        public virtual ICollection<GelismeGecmisi_aip6> GecmisKayitlari { get; set; } = new List<GelismeGecmisi_aip6>();
    }
}
