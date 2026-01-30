using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("mudurlukler")]
    public partial class Mudurlukler_aip6
    {
        public Mudurlukler_aip6()
        {
            MudurYardimciliklaris = new HashSet<MudurYardimciliklari_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
       
        [Column("daire_baskanligi_id")]
        public int DaireBaskanligiId { get; set; }
        
        [Column("ad")]
        [StringLength(150)]
        public string Ad { get; set; } = null!;
        
        [Column("aktif_mi")]
        public bool? AktifMi { get; set; }

        [Column("mudur_personel_id")]
        public int? MudurPersonelId { get; set; }
        
        [ForeignKey("MudurPersonelId")]
        public virtual Personel_aip6? MudurPersonel { get; set; }

        [ForeignKey("DaireBaskanligiId")]
        [InverseProperty("Mudurluklers")]
        public virtual DaireBaskanliklari_aip6 DaireBaskanligi { get; set; } 
        [InverseProperty("Mudurluk")]
        public virtual ICollection<MudurYardimciliklari_aip6> MudurYardimciliklaris { get; set; }
    }
}
