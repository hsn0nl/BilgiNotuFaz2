using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class OkunduDetayDto
    {
        public string PersonelAd { get; set; } = null!;
        public string BirimAdi { get; set; } = null!;
        public bool OkunduMu { get; set; }
        public DateTime? OkunmaTarihi { get; set; }
    }
}
