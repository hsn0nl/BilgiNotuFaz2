using System;
using System.IO;
using Tesseract;

namespace KurumsalBilgiNotu.Server.Helpers
{
    public class OcrHelper
    {
        private readonly string _tessDataPath;

        public OcrHelper()
        {
            // tessdata klasörünün yolunu buluyoruz (Proje çalıştığı dizinde)
            _tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
        }

        public string ResimdenYaziOku(byte[] resimDosyasi)
        {
            try
            {
                // Motoru Başlat (Türkçe dil dosyasıyla)
                using (var engine = new TesseractEngine(_tessDataPath, "tur", EngineMode.Default))
                {
                    // Resmi Yükle
                    using (var img = Pix.LoadFromMemory(resimDosyasi))
                    {
                        // Okuma İşlemi
                        using (var page = engine.Process(img))
                        {
                            // Sonucu String olarak al
                            var metin = page.GetText();
                            return metin;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata olursa loglanabilir ama şimdilik boş dönelim
                Console.WriteLine("OCR Hatası: " + ex.Message);
                return "";
            }
        }
    }
}