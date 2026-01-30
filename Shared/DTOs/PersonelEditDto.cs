using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelEditDto_aip6
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string SicilNo { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int RolId { get; set; } // Rolü buradan değiştireceğiz
        public int? AmirlikId { get; set; } // Birimi buradan değiştireceğiz
        public bool AktifMi { get; set; }
    }
}
