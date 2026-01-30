using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class YoneticiNotuDto
    {
        public int Id { get; set; }
        public int BilgiNotuId { get; set; }
        public int PersonelId { get; set; }
        public string? Icerik { get; set; } // Ekleme yaparken kullanıyoruz
        public DateTime Tarih { get; set; } // Listelerken kullanıyoruz
    }
}
