using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class GelismeGuncelleRequest_aip6
    {
        public int Id { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public int DuzenleyenPersonelId { get; set; } // YENİ: Kim düzenliyor?
    }
}
