using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class PersonelListesiDto_aip6
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = null!;
        public string Unvan { get; set; } = null!; // Seçerken kolaylık olsun (Müdür, Memur vb.)
    }
}
