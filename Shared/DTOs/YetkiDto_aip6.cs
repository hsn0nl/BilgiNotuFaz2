using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class YetkiDto_aip6
    {
        public int Id { get; set; }
        public string Kod { get; set; } = null!;     // Örn: NOT_OLUSTUR
        public string Aciklama { get; set; } = null!; // Örn: Yeni Not Oluşturabilir
        public bool VarMi { get; set; } // Seçili rol için bu yetki var mı? (UI için)
    }
}
