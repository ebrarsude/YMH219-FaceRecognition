using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Algılanan yüzleri, çevresinden biraz pay bırakarak renkli PNG dosyaları hâlinde ayrı bir klasöre kaydeder.
    /// Dosya adı zamanı, yüzün sırasını ve tanındıysa kişinin adını içerir: yuz_20261127_153012_2_Ayşe.png
    /// </summary>
    public sealed class YuzKaydedici
    {
        /// <summary>Yüz dikdörtgeninin her yönde ne kadar genişletileceği (genişliğe oranla).</summary>
        public const double KenarPayi = 0.25;

        public YuzKaydedici(string klasor)
        {
            Klasor = klasor;
        }

        public string Klasor { get; }

        /// <summary>Yüzleri kaydeder ve oluşturulan dosyaların yollarını döndürür.</summary>
        public List<string> Kaydet(Bitmap kare, IReadOnlyList<YuzSonucu> yuzler, DateTime zaman)
        {
            Directory.CreateDirectory(Klasor);
            List<string> dosyalar = new List<string>();

            foreach (YuzSonucu yuz in yuzler)
            {
                Rectangle alan = Genislet(yuz.Yuz.Alan, KenarPayi, kare.Size);
                if (alan.Width <= 0 || alan.Height <= 0)
                    continue;

                string yol = Path.Combine(Klasor, DosyaAdi(zaman, yuz));
                using (Bitmap kesit = kare.Clone(alan, kare.PixelFormat))
                {
                    kesit.Save(yol, ImageFormat.Png);
                }
                dosyalar.Add(yol);
            }

            return dosyalar;
        }

        public static string DosyaAdi(DateTime zaman, YuzSonucu yuz)
        {
            string ad = "yuz_" + zaman.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + "_" + yuz.Sira;
            if (yuz.Tanima.Tanindi && yuz.Tanima.EnYakinKisi != null)
                ad += "_" + yuz.Tanima.EnYakinKisi.Replace(' ', '_');
            return ad + ".png";
        }

        /// <summary>Dikdörtgeni her yönde büyütür ve görüntünün sınırları içinde tutar.</summary>
        public static Rectangle Genislet(Rectangle alan, double oran, Size sinir)
        {
            int dx = (int)Math.Round(alan.Width * oran);
            int dy = (int)Math.Round(alan.Height * oran);
            Rectangle buyuk = Rectangle.FromLTRB(alan.Left - dx, alan.Top - dy, alan.Right + dx, alan.Bottom + dy);
            return Rectangle.Intersect(buyuk, new Rectangle(Point.Empty, sinir));
        }
    }
}
