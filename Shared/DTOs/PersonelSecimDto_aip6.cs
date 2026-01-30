using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelSecimDto_aip6
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string BirimAdi { get; set; } = null!;
        public int? AmirlikId { get; set; } // Toplu seçim filtresi için
        public bool Secildi { get; set; } // UI'da checkbox yönetimi için
    }
}
