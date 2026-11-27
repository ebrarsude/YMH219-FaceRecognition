using System;
using System.Drawing;
using System.Threading;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Web kamerasından OpenCV VideoCapture ile kare okur. Windows'ta önce hızlı açılan DirectShow arka ucu,
    /// olmazsa OpenCV'nin varsayılan arka ucu denenir.
    /// </summary>
    public sealed class KameraKaynagi : IGoruntuKaynagi
    {
        private const int IstenenGenislik = 640;
        private const int IstenenYukseklik = 480;

        private readonly Mat okunanKare = new Mat();
        private VideoCapture? kamera;

        public bool Acik
        {
            get { return kamera != null; }
        }

        public void Ac(int kameraNo)
        {
            Kapat();

            VideoCapture? yeni = Dene(kameraNo, VideoCaptureAPIs.DSHOW) ?? Dene(kameraNo, VideoCaptureAPIs.ANY);
            if (yeni == null)
                throw KameraException.Acilamadi(kameraNo);

            // Bazı kameralar açıldıktan sonra ilk birkaç karede boş görüntü verir.
            bool goruntuVar = false;
            for (int deneme = 0; deneme < 20 && !goruntuVar; deneme++)
            {
                goruntuVar = yeni.Read(okunanKare) && !okunanKare.Empty();
                if (!goruntuVar)
                    Thread.Sleep(50);
            }

            if (!goruntuVar)
            {
                yeni.Dispose();
                throw KameraException.GoruntuYok(kameraNo);
            }

            kamera = yeni;
        }

        private static VideoCapture? Dene(int kameraNo, VideoCaptureAPIs arkaUc)
        {
            VideoCapture aday;
            try
            {
                aday = new VideoCapture(kameraNo, arkaUc);
            }
            catch (Exception ex) when (ex is OpenCVException || ex is OpenCvSharpException)
            {
                return null;
            }

            if (!aday.IsOpened())
            {
                aday.Dispose();
                return null;
            }

            aday.Set(VideoCaptureProperties.FrameWidth, IstenenGenislik);
            aday.Set(VideoCaptureProperties.FrameHeight, IstenenYukseklik);
            return aday;
        }

        public Bitmap? KareAl()
        {
            VideoCapture? etkin = kamera;
            if (etkin == null)
                return null;

            if (!etkin.Read(okunanKare) || okunanKare.Empty())
                return null;

            return okunanKare.ToBitmap();
        }

        public void Kapat()
        {
            VideoCapture? eski = kamera;
            kamera = null;
            if (eski != null)
            {
                eski.Release();
                eski.Dispose();
            }
        }

        public void Dispose()
        {
            Kapat();
            okunanKare.Dispose();
        }
    }
}
