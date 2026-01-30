using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("amirlikler")]
    public partial class Amirlikler_aip6
    {
        public Amirlikler_aip6()
        {
            Personellers = new HashSet<Personel_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("mudur_yardimciligi_id")]
        public int MudurYardimciligiId { get; set; }
        
        [Column("ad")]
        [StringLength(150)]
        public string Ad { get; set; } = null!;
        
        [Column("aktif_mi")]
        public bool? AktifMi { get; set; }

        [Column("amir_personel_id")]
        public int? AmirPersonelId { get; set; }

        [ForeignKey("AmirPersonelId")]
        public virtual Personel_aip6? AmirPersonel { get; set; }

        [ForeignKey("MudurYardimciligiId")]
        [InverseProperty("Amirliklers")]
        public virtual MudurYardimciliklari_aip6 MudurYardimciligi { get; set; } = null!;
       
        [InverseProperty("Amirlik")]
        public virtual ICollection<Personel_aip6> Personellers { get; set; }
    }
}
