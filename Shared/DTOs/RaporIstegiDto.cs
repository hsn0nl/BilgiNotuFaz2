using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class RaporIstegiDto_aip6
    {
        public int BilgiNotuId { get; set; }
        public List<int> SeciliGelismeIds { get; set; } = new();
    }
}
