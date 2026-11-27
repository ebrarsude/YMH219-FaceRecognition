using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using OpenCvSharp;
using CvSize = OpenCvSharp.Size;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// OpenCV'nin derin öğrenme tabanlı YuNet yüz algılayıcısı (FaceDetectorYN). Her yüz için dikdörtgen,
    /// algılama skoru ve beş yüz noktası (gözler, burun, ağız köşeleri) verir; aynı karede birden çok yüz bulur.
    /// </summary>
    public sealed class YuNetYuzBulucu : IDisposable
    {
        /// <summary>Bu skorun altındaki adaylar yüz sayılmaz.</summary>
        public const float SkorEsigi = 0.8f;

        private const float CakismaEsigi = 0.3f;
        private const int EnFazlaAday = 5000;

        private readonly string modelYolu;
        private FaceDetectorYN? algilayici;
        private CvSize algilayiciBoyutu;

        /// <exception cref="ModelDosyasiBulunamadiException">Model dosyası yoksa.</exception>
        /// <exception cref="YuzTanimaException">Model dosyası okunamazsa.</exception>
        public YuNetYuzBulucu(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                throw new ModelDosyasiBulunamadiException(modelYolu);

            this.modelYolu = UygulamaKlasorleri.OpenCvIcinYol(modelYolu);

            // Bozuk ya da eksik bir model dosyası, ilk karede değil uygulama açılırken fark edilsin.
            AlgilayiciyiHazirla(new CvSize(320, 240));
        }

        /// <summary>BGR renkli karedeki yüzleri bulur.</summary>
        public List<BulunanYuz> Bul(Mat bgr)
        {
            AlgilayiciyiHazirla(new CvSize(bgr.Width, bgr.Height));

            List<BulunanYuz> yuzler = new List<BulunanYuz>();
            using (Mat sonuc = new Mat())
            {
                algilayici!.Detect(bgr, sonuc);

                // Her satır bir yüz: x, y, w, h, sağ göz (x, y), sol göz, burun, ağız sağ, ağız sol, skor.
                for (int i = 0; i < sonuc.Rows; i++)
                {
                    float[] d = new float[15];
                    for (int j = 0; j < 15; j++)
                        d[j] = sonuc.At<float>(i, j);

                    Rectangle alan = Rectangle.Intersect(
                        new Rectangle((int)Math.Round(d[0]), (int)Math.Round(d[1]), (int)Math.Round(d[2]), (int)Math.Round(d[3])),
                        new Rectangle(0, 0, bgr.Width, bgr.Height));
                    if (alan.Width < 2 || alan.Height < 2)
                        continue;

                    yuzler.Add(new BulunanYuz(alan, d[14],
                        new PointF(d[4], d[5]), new PointF(d[6], d[7]), new PointF(d[8], d[9]),
                        new PointF(d[10], d[11]), new PointF(d[12], d[13])));
                }
            }
            return yuzler;
        }

        /// <summary>YuNet, girdi boyutu sabit bir ağdır; kare boyutu değişince algılayıcı yeniden oluşturulur.</summary>
        private void AlgilayiciyiHazirla(CvSize boyut)
        {
            if (algilayici != null && boyut.Width == algilayiciBoyutu.Width && boyut.Height == algilayiciBoyutu.Height)
                return;

            FaceDetectorYN yeni;
            try
            {
                yeni = FaceDetectorYN.Create(modelYolu, "", boyut, SkorEsigi, CakismaEsigi, EnFazlaAday);
            }
            catch (Exception ex) when (ex is OpenCVException || ex is OpenCvSharpException)
            {
                throw new YuzTanimaException("Yüz algılama modeli yüklenemedi; dosya bozuk olabilir:\n" + modelYolu, ex);
            }

            algilayici?.Dispose();
            algilayici = yeni;
            algilayiciBoyutu = boyut;
        }

        public void Dispose()
        {
            algilayici?.Dispose();
            algilayici = null;
        }
    }
}
