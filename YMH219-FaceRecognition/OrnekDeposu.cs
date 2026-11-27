using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;

namespace YMH219_FaceRecognition
{
    /// <summary>Eğitim için saklanan tek bir yüz örneği.</summary>
    public sealed class YuzOrnegi
    {
        public YuzOrnegi(string kisi, string dosyaYolu)
        {
            Kisi = kisi;
            DosyaYolu = dosyaYolu;
        }

        public string Kisi { get; }

        public string DosyaYolu { get; }
    }

    /// <summary>Kayıtlı bir kişi ve örnek sayısı.</summary>
    public sealed class KisiBilgisi
    {
        public KisiBilgisi(string ad, int ornekSayisi, string klasor)
        {
            Ad = ad;
            OrnekSayisi = ornekSayisi;
            Klasor = klasor;
        }

        public string Ad { get; }

        public int OrnekSayisi { get; }

        public string Klasor { get; }
    }

    /// <summary>
    /// Yüz örneklerini bilgisayarda saklar: her kişi için bir klasör, her örnek için bir PNG dosyası.
    /// <code>
    /// Ornekler\
    ///   Ayşe\ornek_20261127_153012_481.png
    ///   Mehmet\...
    /// </code>
    /// Dosyalar .NET ile okunup yazılır; böylece Türkçe karakterli klasör adlarında sorun çıkmaz.
    /// </summary>
    public sealed class OrnekDeposu
    {
        private const string Desen = "*.png";

        public OrnekDeposu(string kokKlasor)
        {
            KokKlasor = kokKlasor;
        }

        public string KokKlasor { get; }

        /// <summary>Kayıtlı kişiler, ada göre sıralı.</summary>
        public List<KisiBilgisi> Kisiler()
        {
            if (!Directory.Exists(KokKlasor))
                return new List<KisiBilgisi>();

            return new DirectoryInfo(KokKlasor).GetDirectories()
                .Select(d => new KisiBilgisi(d.Name, d.GetFiles(Desen).Length, d.FullName))
                .Where(k => k.OrnekSayisi > 0)
                .OrderBy(k => k.Ad, StringComparer.CurrentCulture)
                .ToList();
        }

        public List<YuzOrnegi> TumOrnekler()
        {
            List<YuzOrnegi> ornekler = new List<YuzOrnegi>();
            foreach (KisiBilgisi kisi in Kisiler())
            {
                foreach (string yol in OrnekYollari(kisi.Ad))
                    ornekler.Add(new YuzOrnegi(kisi.Ad, yol));
            }
            return ornekler;
        }

        public List<string> OrnekYollari(string kisi)
        {
            string? klasor = KisiKlasoru(kisi);
            if (klasor == null)
                return new List<string>();

            return Directory.GetFiles(klasor, Desen).OrderBy(y => y, StringComparer.Ordinal).ToList();
        }

        /// <summary>
        /// Örneği kişinin klasörüne kaydeder ve dosya yolunu döndürür. Aynı ad büyük/küçük harf farkıyla
        /// yazılırsa mevcut kişinin klasörü kullanılır.
        /// </summary>
        /// <exception cref="ArgumentException">Kişi adı kurallara uymuyorsa.</exception>
        public string Ekle(string kisi, Bitmap yuz, DateTime zaman)
        {
            string? hata = KisiAdiKurali.Denetle(kisi);
            if (hata != null)
                throw new ArgumentException(hata, nameof(kisi));

            string ad = KisiAdiKurali.Temizle(kisi);
            string klasor = KisiKlasoru(ad) ?? Path.Combine(KokKlasor, ad);
            Directory.CreateDirectory(klasor);

            string temel = "ornek_" + zaman.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture);
            string yol = Path.Combine(klasor, temel + ".png");
            for (int i = 2; File.Exists(yol); i++)
                yol = Path.Combine(klasor, temel + "_" + i + ".png");

            yuz.Save(yol, ImageFormat.Png);
            return yol;
        }

        /// <summary>Kişinin bütün örneklerini klasörüyle birlikte siler.</summary>
        public void KisiyiSil(string kisi)
        {
            string? klasor = KisiKlasoru(kisi);
            if (klasor != null)
                Directory.Delete(klasor, true);
        }

        /// <summary>Kişinin klasörünü büyük/küçük harf farkı gözetmeden bulur; yoksa null döner.</summary>
        public string? KisiKlasoru(string kisi)
        {
            if (!Directory.Exists(KokKlasor))
                return null;

            string aranan = KisiAdiKurali.Temizle(kisi);
            return Directory.GetDirectories(KokKlasor)
                .FirstOrDefault(d => string.Equals(Path.GetFileName(d), aranan, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
