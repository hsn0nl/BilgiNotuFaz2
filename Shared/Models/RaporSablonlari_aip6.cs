using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("rapor_sablonlari")]
    public class RaporSablonlari_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ad")]
        public string Ad { get; set; } = null!;

        [Column("header_html")]
        public string? HeaderHtml { get; set; }

        [Column("body_html")]
        public string? BodyHtml { get; set; }

        [Column("footer_html")]
        public string? FooterHtml { get; set; }

        [Column("varsayilan_mi")]
        public bool VarsayilanMi { get; set; }

        [Column("olusturan_personel_id")]
        public int? OlusturanPersonelId { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}