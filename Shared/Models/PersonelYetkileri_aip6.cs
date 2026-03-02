using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.Models
{
    [Table("personel_yetkileri")]
    public class PersonelYetkileri_aip6
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("personel_id")]
        public int PersonelId { get; set; }

        [ForeignKey("PersonelId")]
        public virtual Personel_aip6 Personel { get; set; } = null!;

        [Column("yetki_id")]
        public int YetkiId { get; set; }
        [ForeignKey("YetkiId")]
        public virtual Yetkiler_aip6 Yetki { get; set; } = null!;
    }
}
