using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class RolYetkiUpdateRequest_aip6
    {
        public int RolId { get; set; }
        public List<int> SeciliYetkiIdleri { get; set; } = new();
    }
}
