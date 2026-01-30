using System;

namespace KurumsalBilgiNotu.Shared.DTOs
{
    public class RaporTaslakDto_aip6
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = null!;
        public string IcerikHtml { get; set; } = null!;
        public DateTime OlusturulmaTarihi { get; set; }
        public DateTime GuncellenmeTarihi { get; set; }
    }

    public class TaslakOlusturRequest_aip6
    {
        public int BilgiNotuId { get; set; }
        public int OlusturanPersonelId { get; set; }
        public string Baslik { get; set; } = null!;
        public string IcerikHtml { get; set; } = null!;
        public int? Id { get; set; } // Güncelleme için de kullanabiliriz
    }
}