using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace YMH219_FaceRecognition
{
    /// <summary>Görüntü dosyalarını okuma ve işleme uygun biçime getirme işlemleri.</summary>
    public static class GoruntuYardimcisi
    {
        /// <summary>İşlenecek görüntünün uzun kenarı en fazla bu kadar piksel olur.</summary>
        public const int EnBuyukKenar = 1280;

        private const int YonlendirmeEtiketi = 0x0112;

        public const string DosyaFiltresi = "Görüntü dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*";

        /// <summary>
        /// Görüntüyü dosyayı kilitlemeden okur; telefon fotoğraflarındaki döndürme bilgisini uygular,
        /// 24 bit RGB biçimine çevirir ve gerekirse küçültür.
        /// </summary>
        /// <exception cref="IOException">Dosya okunamazsa.</exception>
        /// <exception cref="ArgumentException">Dosya bir görüntü değilse.</exception>
        public static Bitmap DosyadanYukle(string yol, int enBuyukKenar = EnBuyukKenar)
        {
            byte[] veri = File.ReadAllBytes(yol);
            using (MemoryStream akis = new MemoryStream(veri))
            using (Image resim = Image.FromStream(akis))
            {
                YonlendirmeyiUygula(resim);
                return Hazirla(resim, enBuyukKenar);
            }
        }

        /// <summary>Görüntüyü 24 bit RGB bir kopyaya çevirir; uzun kenarı sınırı aşıyorsa orantılı küçültür.</summary>
        public static Bitmap Hazirla(Image kaynak, int enBuyukKenar)
        {
            double oran = Math.Min(1.0, enBuyukKenar / (double)Math.Max(kaynak.Width, kaynak.Height));
            int genislik = Math.Max(1, (int)Math.Round(kaynak.Width * oran));
            int yukseklik = Math.Max(1, (int)Math.Round(kaynak.Height * oran));

            Bitmap hedef = new Bitmap(genislik, yukseklik, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(hedef))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Black);
                g.DrawImage(kaynak, 0, 0, genislik, yukseklik);
            }
            return hedef;
        }

        /// <summary>Örnek dosyasını (küçük, gri PNG) dosyayı kilitlemeden okur.</summary>
        public static Bitmap KucukResimYukle(string yol)
        {
            byte[] veri = File.ReadAllBytes(yol);
            using (MemoryStream akis = new MemoryStream(veri))
            using (Image resim = Image.FromStream(akis))
            {
                return new Bitmap(resim);
            }
        }

        private static void YonlendirmeyiUygula(Image resim)
        {
            if (!resim.PropertyIdList.Contains(YonlendirmeEtiketi))
                return;

            PropertyItem? bilgi = resim.GetPropertyItem(YonlendirmeEtiketi);
            if (bilgi?.Value == null || bilgi.Value.Length < 2)
                return;

            switch (BitConverter.ToUInt16(bilgi.Value, 0))
            {
                case 2: resim.RotateFlip(RotateFlipType.RotateNoneFlipX); break;
                case 3: resim.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                case 4: resim.RotateFlip(RotateFlipType.Rotate180FlipX); break;
                case 5: resim.RotateFlip(RotateFlipType.Rotate90FlipX); break;
                case 6: resim.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                case 7: resim.RotateFlip(RotateFlipType.Rotate270FlipX); break;
                case 8: resim.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
            }
        }
    }
}
