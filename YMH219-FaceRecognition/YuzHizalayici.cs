using System;
using OpenCvSharp;
using CvSize = OpenCvSharp.Size;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Yüzü tanımaya hazırlar: göz noktalarına göre döndürerek gözleri yatay hâle getirir, ölçekler,
    /// sabit boyutlu gri bir görüntüye keser ve kontrastı dengeler. Eğitim ve tanıma aynı hazırlığı kullanır;
    /// böylece kafa eğikliği ve uzaklık farkları sonucu daha az etkiler.
    /// </summary>
    public static class YuzHizalayici
    {
        /// <summary>Hazırlanan yüz görüntüsünün kenar uzunluğu (piksel).</summary>
        public const int Boyut = 100;

        /// <summary>İki göz arasının, görüntü genişliğine oranı.</summary>
        private const double GozAraligi = 0.36;

        /// <summary>Göz hizasının, görüntü yüksekliğine oranı.</summary>
        private const double GozYuksekligi = 0.40;

        public static Mat Hizala(Mat bgr, BulunanYuz yuz)
        {
            using (Mat gri = new Mat())
            {
                if (bgr.Channels() == 1)
                    bgr.CopyTo(gri);
                else
                    Cv2.CvtColor(bgr, gri, ColorConversionCodes.BGR2GRAY);

                double dx = yuz.SolGoz.X - yuz.SagGoz.X;
                double dy = yuz.SolGoz.Y - yuz.SagGoz.Y;
                double aci = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                double gozUzakligi = Math.Max(1.0, Math.Sqrt(dx * dx + dy * dy));
                double olcek = GozAraligi * Boyut / gozUzakligi;
                Point2f merkez = new Point2f((yuz.SagGoz.X + yuz.SolGoz.X) / 2f, (yuz.SagGoz.Y + yuz.SolGoz.Y) / 2f);

                using (Mat donusum = Cv2.GetRotationMatrix2D(merkez, aci, olcek))
                {
                    // Gözlerin ortası, çıktıda yatayda ortaya ve sabit bir yüksekliğe gelsin.
                    donusum.Set(0, 2, donusum.At<double>(0, 2) + Boyut * 0.5 - merkez.X);
                    donusum.Set(1, 2, donusum.At<double>(1, 2) + Boyut * GozYuksekligi - merkez.Y);

                    Mat hizali = new Mat();
                    Cv2.WarpAffine(gri, hizali, donusum, new CvSize(Boyut, Boyut), InterpolationFlags.Linear, BorderTypes.Replicate);
                    Cv2.EqualizeHist(hizali, hizali);
                    return hizali;
                }
            }
        }
    }
}
