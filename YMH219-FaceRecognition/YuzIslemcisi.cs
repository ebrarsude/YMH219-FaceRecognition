using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using CvSize = OpenCvSharp.Size;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// <see cref="IYuzIslemcisi"/>'nin OpenCvSharp ile yazılmış hâli: YuNet ile algılar, gözlere göre hizalar,
    /// LBPH ile tanır. Kamera döngüsü ile arayüz aynı anda çağırabileceğinden işlemler kilitle sıraya konur.
    /// </summary>
    public sealed class YuzIslemcisi : IYuzIslemcisi
    {
        private readonly object kilit = new object();
        private readonly YuNetYuzBulucu bulucu;
        private readonly LbphTaniyici taniyici = new LbphTaniyici();
        private int esikYuzdesi = 50;

        // Arayüz, model eğitilirken beklemesin diye durum bilgisi kilit dışında okunabilen bir kopyada tutulur.
        private volatile string[] modeldekiKisiler = new string[0];

        /// <exception cref="ModelDosyasiBulunamadiException">Algılama modeli dosyası yoksa.</exception>
        /// <exception cref="YuzTanimaException">Model dosyası okunamazsa.</exception>
        public YuzIslemcisi(string yuNetModeli)
        {
            bulucu = new YuNetYuzBulucu(yuNetModeli);
        }

        public bool Egitildi
        {
            get { return modeldekiKisiler.Length > 0; }
        }

        public IReadOnlyList<string> Kisiler
        {
            get { return modeldekiKisiler; }
        }

        public int EsikYuzdesi
        {
            get { return esikYuzdesi; }
        }

        public void EsikAyarla(int yuzde)
        {
            esikYuzdesi = Math.Max(1, Math.Min(99, yuzde));
        }

        public KareSonucu Isle(Bitmap kare)
        {
            Stopwatch sure = Stopwatch.StartNew();
            lock (kilit)
            {
                using (Mat bgr = BgrMat(kare))
                {
                    List<BulunanYuz> bulunanlar = bulucu.Bul(bgr).OrderBy(y => y.Alan.X).ToList();
                    List<YuzSonucu> sonuclar = new List<YuzSonucu>();

                    for (int i = 0; i < bulunanlar.Count; i++)
                    {
                        TanimaSonucu tanima;
                        if (!taniyici.Egitildi)
                        {
                            tanima = TanimaSonucu.ModelYok();
                        }
                        else
                        {
                            using (Mat hizali = YuzHizalayici.Hizala(bgr, bulunanlar[i]))
                                tanima = taniyici.Tani(hizali, esikYuzdesi);
                        }
                        sonuclar.Add(new YuzSonucu(i + 1, bulunanlar[i], tanima));
                    }

                    return new KareSonucu(sonuclar, kare.Size, sure.Elapsed.TotalMilliseconds);
                }
            }
        }

        public Bitmap? EnBuyukYuzuHazirla(Bitmap kare)
        {
            lock (kilit)
            {
                using (Mat bgr = BgrMat(kare))
                {
                    BulunanYuz? yuz = bulucu.Bul(bgr).OrderByDescending(y => y.Buyukluk).FirstOrDefault();
                    if (yuz == null)
                        return null;

                    using (Mat hizali = YuzHizalayici.Hizala(bgr, yuz))
                        return hizali.ToBitmap();
                }
            }
        }

        public void Egit(IReadOnlyList<YuzOrnegi> ornekler)
        {
            List<Mat> yuzler = new List<Mat>();
            List<string> adlar = new List<string>();
            try
            {
                foreach (YuzOrnegi ornek in ornekler)
                {
                    Mat? yuz = OrnegiOku(ornek.DosyaYolu);
                    if (yuz == null)
                        continue;   // okunamayan (bozuk) örnek atlanır

                    yuzler.Add(yuz);
                    adlar.Add(ornek.Kisi);
                }

                lock (kilit)
                {
                    taniyici.Egit(yuzler, adlar);
                    modeldekiKisiler = taniyici.Kisiler.ToArray();
                }
            }
            finally
            {
                foreach (Mat yuz in yuzler)
                    yuz.Dispose();
            }
        }

        public void ModeliSifirla()
        {
            lock (kilit)
            {
                taniyici.Sifirla();
                modeldekiKisiler = new string[0];
            }
        }

        /// <summary>
        /// Örnek dosyasını .NET ile okur (OpenCV'nin dosya okuması Türkçe karakterli yollarda başarısız olabilir),
        /// gri ve <see cref="YuzHizalayici.Boyut"/> boyutunda bir görüntüye çevirir.
        /// </summary>
        private static Mat? OrnegiOku(string yol)
        {
            try
            {
                using (Bitmap resim = GoruntuYardimcisi.KucukResimYukle(yol))
                using (Mat ham = resim.ToMat())
                {
                    Mat gri = new Mat();
                    if (ham.Channels() == 1)
                        ham.CopyTo(gri);
                    else if (ham.Channels() == 4)
                        Cv2.CvtColor(ham, gri, ColorConversionCodes.BGRA2GRAY);
                    else
                        Cv2.CvtColor(ham, gri, ColorConversionCodes.BGR2GRAY);

                    if (gri.Width == YuzHizalayici.Boyut && gri.Height == YuzHizalayici.Boyut)
                        return gri;

                    Mat boyutlu = new Mat();
                    Cv2.Resize(gri, boyutlu, new CvSize(YuzHizalayici.Boyut, YuzHizalayici.Boyut));
                    gri.Dispose();
                    return boyutlu;
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException || ex is NotImplementedException)
            {
                return null;
            }
        }

        /// <summary>Bitmap'i algılayıcının istediği 3 kanallı BGR görüntüye çevirir.</summary>
        private static Mat BgrMat(Bitmap kare)
        {
            Mat ham = kare.ToMat();
            if (ham.Channels() == 3)
                return ham;

            Mat bgr = new Mat();
            Cv2.CvtColor(ham, bgr, ham.Channels() == 4 ? ColorConversionCodes.BGRA2BGR : ColorConversionCodes.GRAY2BGR);
            ham.Dispose();
            return bgr;
        }

        public void Dispose()
        {
            lock (kilit)
            {
                taniyici.Dispose();
                bulucu.Dispose();
            }
        }
    }
}
