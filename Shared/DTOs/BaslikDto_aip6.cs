using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BaslikDto_aip6
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public bool AktifMi { get; set; } = true;
    }
}
