using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelGridDto_aip6
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string SicilNo { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string RolAdi { get; set; } = null!; // Rol nesnesi yerine sadece adı
        public string BirimAdi { get; set; } = null!; // Amirlik nesnesi yerine adı
        public bool AktifMi { get; set; }
    }
}
