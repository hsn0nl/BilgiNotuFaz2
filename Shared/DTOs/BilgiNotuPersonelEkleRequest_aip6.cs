using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BilgiNotuPersonelEkleRequest_aip6
    {
        public int BilgiNotuId { get; set; }
        public List<int>EklenecekPersonelIds { get; set; } = new ();
    }
}
