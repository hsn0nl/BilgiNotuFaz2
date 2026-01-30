using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class BaslikListeRequest_aip6
    {
        public int Skip { get; set; } = 0;
        public int Take { get; set; } = 10;
        public string? AramaMetni { get; set; }
    }
}
