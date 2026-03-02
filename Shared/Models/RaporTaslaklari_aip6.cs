using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("rapor_taslaklari")]
    public class RaporTaslaklari_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("bilgi_notu_id")]
        public int BilgiNotuId { get; set; }

        [Column("olusturan_personel_id")]
        public int OlusturanPersonelId { get; set; }

        [Column("baslik")]
        public string Baslik { get; set; } = null!;

        [Column("header_html")]
        public string? HeaderHtml { get; set; }

        [Column("body_html")]
        public string? BodyHtml { get; set; }

        [Column("footer_html")]
        public string? FooterHtml { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Column("guncellenme_tarihi")]
        public DateTime GuncellenmeTarihi { get; set; } = DateTime.Now;

        [ForeignKey("BilgiNotuId")]
        public virtual BilgiNotlari_aip6 BilgiNotu { get; set; } = null!;

        [ForeignKey("OlusturanPersonelId")]
        public virtual Personel_aip6 OlusturanPersonel { get; set; } = null!;
    }
}