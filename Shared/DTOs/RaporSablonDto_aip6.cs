using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class RaporSablonDto_aip6
    {
        public int Id { get; set; }
        public string Ad { get; set; } = null!;
        public string? HeaderHtml { get; set; }
        public string? BodyHtml { get; set; }
        public string? FooterHtml { get; set; }
        public bool VarsayilanMi { get; set; }
        public int? OlusturanPersonelId { get; set; }
    }
}
