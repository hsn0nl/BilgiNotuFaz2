using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("gelisme_gecmisi")]
    public class GelismeGecmisi_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("gelisme_id")]
        public int GelismeId { get; set; }

        [Column("eski_aciklama")]
        public string EskiAciklama { get; set; } = null!;

        [Column("degistiren_personel_id")]
        public int DegistirenPersonelId { get; set; }

        [Column("degisiklik_tarihi", TypeName = "timestamp without time zone")]
        public DateTime DegisiklikTarihi { get; set; }

        // İlişkiler
        [ForeignKey("GelismeId")]
        [InverseProperty("GecmisKayitlari")]
        public virtual Gelismeler_aip6 Gelisme { get; set; } = null!;

        [ForeignKey("DegistirenPersonelId")]
        public virtual Personel_aip6 DegistirenPersonel { get; set; } = null!;
    }
}
