using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("roller")]
    public partial class Roller_aip6
    {
        public Roller_aip6()
        {
            Personellers = new HashSet<Personel_aip6>();
            //Yetkis = new HashSet<Yetkiler_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("ad")]
        [StringLength(50)]
        public string Ad { get; set; } = null!;
        [Column("seviye")]
        public int Seviye { get; set; }
        [Column("aciklama")]
        [StringLength(200)]
        public string? Aciklama { get; set; }

        public string Kod { get; set; } = null!;

        [InverseProperty("Rol")]
        public virtual ICollection<Personel_aip6> Personellers { get; set; }

        //[ForeignKey("RolId")]
        //[InverseProperty("Rols")]
        //public virtual ICollection<Yetkiler_aip6> Yetkis { get; set; }
    }
}
