using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("yonetici_notlari")]
    public class YoneticiNotlari_aip6
    {
        [Key, Column("id")]
        public int Id { get; set; }

        [Column("bilgi_notu_id")]
        public int BilgiNotuId { get; set; }

        [Column("personel_id")]
        public int PersonelId { get; set; }

        [Column("icerik")]
        public string Icerik { get; set; } = null!;

        [Column("tarih")]
        public DateTime Tarih { get; set; }
    }
}