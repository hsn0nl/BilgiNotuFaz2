using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class ArsivAramaKriterleriDto
    {
        // Varsayılan değer "" (boş string) atadık ki asla null gitmesin.
        public string AramaKelimesi { get; set; } = "";
    }
}
