using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelYetkiUpdateRequest_aip6
    {
        public int PersonelId { get; set; }
        public List<int> SeciliYetkiIdleri { get; set; } = new();
    }
}
