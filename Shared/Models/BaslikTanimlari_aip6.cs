using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("baslik_tanimlari")]
    [Index("BaslikAdi", Name = "baslik_tanimlari_baslik_adi_key", IsUnique = true)]
    public partial class BaslikTanimlari_aip6
    {
        public BaslikTanimlari_aip6()
        {
            BilgiNotlaris = new HashSet<BilgiNotlari_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
       
        [Column("baslik_adi")]
        [StringLength(150)]
        public string BaslikAdi { get; set; } = null!;
        
        [Column("aktif_mi")]
        public bool? AktifMi { get; set; }

        [InverseProperty("Baslik")]
        public virtual ICollection<BilgiNotlari_aip6> BilgiNotlaris { get; set; }
    }
}
