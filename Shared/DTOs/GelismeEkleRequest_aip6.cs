using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class GelismeEkleRequest_aip6
    {
        public int BilgiNotuId { get; set; }
        public int EkleyenPersonelId { get; set; }
        public string Aciklama { get; set; } = null!;

        // Dosya yükleme için (Basitlik adına Base64 kullanıyoruz)
        public string? DosyaAdi { get; set; }
        public string? DosyaVerisiBase64 { get; set; }
    }
}
