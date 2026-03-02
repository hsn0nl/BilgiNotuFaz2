using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("bilgi_notu_bilesenleri")]
    public class BilgiNotuBilesenleri_aip6
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ana_bilgi_notu_id")] // Yeni oluşan (Büyük) not
        public int AnaBilgiNotuId { get; set; }

        [Column("bilesen_bilgi_notu_id")] // İçine katılan (Eski) not
        public int BilesenBilgiNotuId { get; set; }

        [ForeignKey("AnaBilgiNotuId")]
        [InverseProperty("Bilesenler")]
        public virtual BilgiNotlari_aip6 AnaBilgiNotu { get; set; } = null!;

        [ForeignKey("BilesenBilgiNotuId")]
        public virtual BilgiNotlari_aip6 BilesenBilgiNotu { get; set; } = null!;
    }
}