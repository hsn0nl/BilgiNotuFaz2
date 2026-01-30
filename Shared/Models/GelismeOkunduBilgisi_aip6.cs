using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("gelisme_okundu_bilgisi")]
    public class GelismeOkunduBilgisi_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("gelisme_id")]
        public int GelismeId { get; set; }

        [Column("personel_id")]
        public int PersonelId { get; set; }

        [Column("okundu_mu")]
        public bool OkunduMu { get; set; }

        [Column("okunma_tarihi")]
        public DateTime? OkunmaTarihi { get; set; }

        // İlişkiler
        [ForeignKey("GelismeId")]
        public virtual Gelismeler_aip6 Gelisme { get; set; } = null!;

        [ForeignKey("PersonelId")]
        public virtual Personel_aip6 Personel { get; set; } = null!;
    }
}