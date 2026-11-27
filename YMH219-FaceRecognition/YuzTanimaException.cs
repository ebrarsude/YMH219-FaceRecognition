using System;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Kamera, model veya tanıma işlemlerinde oluşan ve kullanıcıya gösterilecek hata.
    /// Mesajı doğrudan kullanıcıya gösterilecek biçimdedir; asıl hata <see cref="Exception.InnerException"/> içindedir.
    /// </summary>
    public class YuzTanimaException : Exception
    {
        public YuzTanimaException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }
    }

    /// <summary>Yüz algılama modeli dosyası beklenen yerde değil.</summary>
    public class ModelDosyasiBulunamadiException : YuzTanimaException
    {
        public ModelDosyasiBulunamadiException(string dosyaYolu)
            : base("Yüz algılama model dosyası bulunamadı:\n" + dosyaYolu + "\n\n" +
                   "Dosya projedeki Modeller klasöründe olmalı ve derlemede çıktı klasörüne kopyalanmalıdır. " +
                   "Projeyi yeniden derleyin ya da dosyayı bu konuma kopyalayın. " +
                   "Bu sorun giderilene kadar yüz algılama ve tanıma yapılamaz.")
        {
            DosyaYolu = dosyaYolu;
        }

        public string DosyaYolu { get; }
    }

    /// <summary>Kamera açılamadı veya kameradan görüntü alınamadı.</summary>
    public class KameraException : YuzTanimaException
    {
        public KameraException(string mesaj, Exception? icHata = null)
            : base(mesaj, icHata)
        {
        }

        /// <summary>Kamera hiç açılamadığında kullanıcıya gösterilen hata.</summary>
        public static KameraException Acilamadi(int kameraNo)
        {
            return new KameraException(
                "Kamera " + kameraNo + " açılamadı. Lütfen şunları denetleyin:\n" +
                "• Bilgisayarda bir kamera takılı mı? Birden çok kamera varsa listeden başka numarayı deneyin.\n" +
                "• Kamera başka bir uygulama (Teams, Zoom vb.) tarafından kullanılıyor mu?\n" +
                "• Windows Ayarları > Gizlilik ve güvenlik > Kamera bölümünde masaüstü uygulamalarına izin verilmiş mi?");
        }

        /// <summary>Kamera açıldığı hâlde görüntü vermediğinde kullanıcıya gösterilen hata.</summary>
        public static KameraException GoruntuYok(int kameraNo)
        {
            return new KameraException("Kamera " + kameraNo + " açıldı ancak görüntü vermiyor. " +
                                       "Kamera başka bir uygulama tarafından kullanılıyor olabilir.");
        }
    }
}
