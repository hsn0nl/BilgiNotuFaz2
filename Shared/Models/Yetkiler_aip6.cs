using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("yetkiler")]
    [Index("Kod", Name = "yetkiler_kod_key", IsUnique = true)]
    public partial class Yetkiler_aip6
    {
        public Yetkiler_aip6()
        {
            Rols = new HashSet<Roller_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("kod")]
        [StringLength(50)]
        public string Kod { get; set; } = null!;
        [Column("aciklama")]
        [StringLength(150)]
        public string? Aciklama { get; set; }

        [ForeignKey("YetkiId")]
        [InverseProperty("Yetkis")]
        public virtual ICollection<Roller_aip6> Rols { get; set; }
    }
}
