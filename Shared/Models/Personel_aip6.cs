using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("personeller")]
    [Index("SicilNo", Name = "personeller_sicil_no_key", IsUnique = true)]
    public partial class Personel_aip6
    {
        public Personel_aip6()
        {
            BilgiNotlaris = new HashSet<BilgiNotlari_aip6>();
            Gelismelers = new HashSet<Gelismeler_aip6>();
            NotAtamalars = new HashSet<NotAtamalar_aip6>();
        }

        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("ad_soyad")]
        [StringLength(100)]
        public string AdSoyad { get; set; } = null!;
        [Column("sicil_no")]
        [StringLength(20)]
        public string SicilNo { get; set; } = null!;
        [Column("email")]
        [StringLength(100)]
        public string? Email { get; set; }
        [Column("sifre_hash")]
        [StringLength(255)]
        public string? SifreHash { get; set; }
        [Column("amirlik_id")]
        public int? AmirlikId { get; set; }
        [Column("rol_id")]
        
        public int RolId { get; set; }
        // Eğer burada "public virtual Roller Roller { get; set; }" yazıyorsa
        // Şuna değiştir (Adını 'Rol' yap):
        [ForeignKey("RolId")]
        [InverseProperty("Personellers")]

        public bool? AktifMi { get; set; }

        [ForeignKey("AmirlikId")]
        [InverseProperty("Personellers")]
        public virtual Amirlikler_aip6? Amirlik { get; set; } = null!;
        
        [ForeignKey("RolId")]
        [InverseProperty("Personellers")]
        public virtual Roller_aip6 Rol { get; set; } = null!;
       
        [InverseProperty("OlusturanPersonel")]
        public virtual ICollection<BilgiNotlari_aip6> BilgiNotlaris { get; set; }
        
        [InverseProperty("EkleyenPersonel")]
        public virtual ICollection<Gelismeler_aip6> Gelismelers { get; set; }
       
        [InverseProperty("HedefPersonel")]
        public virtual ICollection<NotAtamalar_aip6> NotAtamalars { get; set; }

        // "Beni Müdür olarak atayan Müdürlük var mı?"
        [InverseProperty("MudurPersonel")]
        public virtual Mudurlukler_aip6? YonettigiMudurluk { get; set; }

        // "Beni Müdür Yrd. olarak atayan birim var mı?"
        [InverseProperty("MudurYrdPersonel")]
        public virtual MudurYardimciliklari_aip6? YonettigiMudurYardimciligi { get; set; }

        // "Beni Başkan olarak atayan Daire var mı?"
        [InverseProperty("BaskanPersonel")]
        public virtual DaireBaskanliklari_aip6? YonettigiDaireBaskanligi { get; set; }

        // "Beni Amir olarak atayan Amirlik var mı?" (Amirler için de bu lazım)
        [InverseProperty("AmirPersonel")]
        public virtual Amirlikler_aip6? YonettigiAmirlik { get; set; }


        [InverseProperty("Personel")]
        // BU SATIRI EKLE: Personelin yetki tablosuyla bağlantısı
        public virtual ICollection<PersonelYetkileri_aip6> PersonelYetkileri { get; set; }
        [NotMapped] // Veritabanında böyle bir kolon yok, biz dolduracağız
        public List<string> YetkiKodlari { get; set; } = new List<string>();

        [InverseProperty("SonDuzenleyen")]
        public virtual ICollection<Gelismeler_aip6> DuzenlenenGelismeler { get; set; } = new List<Gelismeler_aip6>();
    }
}
