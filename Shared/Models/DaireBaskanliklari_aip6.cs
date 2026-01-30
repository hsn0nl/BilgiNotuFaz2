using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("daire_baskanliklari")]
    public partial class DaireBaskanliklari_aip6
    {
        public DaireBaskanliklari_aip6()
        {
            Mudurluklers = new HashSet<Mudurlukler_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("ad")]
        [StringLength(150)]
        public string Ad { get; set; } = null!;
        [Column("aktif_mi")]
        public bool? AktifMi { get; set; }

        // Veritabanındaki "baskan_personel_id" sütunu
        [Column("baskan_personel_id")]
        public int? BaskanPersonelId { get; set; }

        // İlişki (Navigation Property)
        [ForeignKey("BaskanPersonelId")]
        public virtual Personel_aip6? BaskanPersonel { get; set; }

        [InverseProperty("DaireBaskanligi")]
        public virtual ICollection<Mudurlukler_aip6> Mudurluklers { get; set; }
    }
}
