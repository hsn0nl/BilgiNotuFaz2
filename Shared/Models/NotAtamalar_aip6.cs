using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("not_atamalar")]
    public partial class NotAtamalar_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }


        [Column("bilgi_notu_id")]
        public int BilgiNotuId { get; set; }


        [Column("hedef_personel_id")]
        public int HedefPersonelId { get; set; }


        [Column("okundu_mu")]
        public bool? OkunduMu { get; set; }

        [Column("okunma_tarihi")]
        public DateTime? OkunmaTarihi { get; set; }


        [Column("atanma_tarihi", TypeName = "timestamp without time zone")]
        public DateTime? AtanmaTarihi { get; set; }

        [ForeignKey("BilgiNotuId")]
        [InverseProperty("NotAtamalars")]
        public virtual BilgiNotlari_aip6 BilgiNotu { get; set; } = null!;
        [ForeignKey("HedefPersonelId")]
        [InverseProperty("NotAtamalars")]
        public virtual Personel_aip6 HedefPersonel { get; set; } = null!;
    }
}
