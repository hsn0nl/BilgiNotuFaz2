using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class GelismeGecmisiDto_aip6
    {
        public int Id { get; set; }
        public string EskiAciklama { get; set; }
        public string DegistirenAdSoyad { get; set; }
        public DateTime? DegisiklikTarihi { get; set; }
    }
}
