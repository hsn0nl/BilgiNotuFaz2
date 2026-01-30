using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PagedResult_aip6<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; } // Veritabanındaki toplam kayıt sayısı (filtreye uyan)
    }
}
