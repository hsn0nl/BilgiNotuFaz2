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

        [Column("icerik_html")]
        public string IcerikHtml { get; set; } = null!;

        [Column("varsayilan_mi")]
        public bool VarsayilanMi { get; set; }

        [Column("olusturan_personel_id")]
        public int? OlusturanPersonelId { get; set; }

        [Column("olusturulma_tarihi")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}