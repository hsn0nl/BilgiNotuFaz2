using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("bilgi_notlari")]
    public partial class BilgiNotlari_aip6
    {
        public BilgiNotlari_aip6()
        {
            Gelismelers = new HashSet<Gelismeler_aip6>();
            NotAtamalars = new HashSet<NotAtamalar_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("baslik_id")]
        public int BaslikId { get; set; }
        [Column("konu")]
        public string Konu { get; set; } = null!;
        [Column("olusturan_personel_id")]
        public int OlusturanPersonelId { get; set; }
        [Column("tarih", TypeName = "timestamp without time zone")]
        public DateTime? Tarih { get; set; }
        [Column("durum")]
        [StringLength(20)]
        public string? Durum { get; set; }

        [ForeignKey("BaslikId")]
        [InverseProperty("BilgiNotlaris")]
        public virtual BaslikTanimlari_aip6 Baslik { get; set; } = null!;
        [ForeignKey("OlusturanPersonelId")]
        [InverseProperty("BilgiNotlaris")]
        public virtual Personel_aip6 OlusturanPersonel { get; set; } = null!;
        [InverseProperty("BilgiNotu")]
        public virtual ICollection<Gelismeler_aip6> Gelismelers { get; set; }
        [InverseProperty("BilgiNotu")]
        public virtual ICollection<NotAtamalar_aip6> NotAtamalars { get; set; }
    }
}
