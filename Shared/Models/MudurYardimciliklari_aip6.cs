using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("mudur_yardimciliklari")]
    public partial class MudurYardimciliklari_aip6
    {
        public MudurYardimciliklari_aip6()
        {
            Amirliklers = new HashSet<Amirlikler_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
       
        [Column("ad")]
        [StringLength(150)]
        public string Ad { get; set; } = null!;
        
        [Column("aktif_mi")]
        public bool? AktifMi { get; set; }

        [Column("mudur_yrd_personel_id")]
        public int? MudurYrdPersonelId { get; set; }

        [ForeignKey("MudurYrdPersonelId")]
        public virtual Personel_aip6? MudurYrdPersonel { get; set; }

        [Column("mudurluk_id")]
        public int MudurlukId { get; set; }
       
        [ForeignKey("MudurlukId")]
        [InverseProperty("MudurYardimciliklaris")]
        public virtual Mudurlukler_aip6 Mudurluk { get; set; }
        
        [InverseProperty("MudurYardimciligi")]
        public virtual ICollection<Amirlikler_aip6> Amirliklers { get; set; }
    }
}
