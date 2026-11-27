using System;
using System.IO;
using System.Linq;

namespace YMH219_FaceRecognition
{
    /// <summary>Uygulamanın kullandığı dosya ve klasörlerin yerleri.</summary>
    public static class UygulamaKlasorleri
    {
        public const string YuNetDosyaAdi = "face_detection_yunet_2023mar.onnx";

        /// <summary>Yüz algılama modeli: programın yanındaki Modeller klasöründe.</summary>
        public static string YuNetModeli
        {
            get { return Path.Combine(AppContext.BaseDirectory, "Modeller", YuNetDosyaAdi); }
        }

        /// <summary>Kullanıcı verilerinin kökü: %LocalAppData%\YMH219-FaceRecognition (depo dışında kalır).</summary>
        public static string VeriKoku
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-FaceRecognition"); }
        }

        /// <summary>Eğitim örnekleri: her kişi için bir alt klasör.</summary>
        public static string OrnekKlasoru
        {
            get { return Path.Combine(VeriKoku, "Ornekler"); }
        }

        /// <summary>"Yüzleri Kaydet" ile kaydedilen yüz görüntüleri.</summary>
        public static string KayitKlasoru
        {
            get { return Path.Combine(VeriKoku, "AlgilananYuzler"); }
        }

        public static bool YalnizcaAscii(string metin)
        {
            return metin.All(c => c < 128);
        }

        /// <summary>
        /// OpenCV, dosya yollarındaki Türkçe gibi ASCII dışı karakterleri Windows'ta okuyamayabilir
        /// (ör. C:\Users\Çağrı\...). Yol böyle bir karakter içeriyorsa dosya ASCII bir klasöre kopyalanır
        /// ve o yol döndürülür.
        /// </summary>
        public static string OpenCvIcinYol(string yol)
        {
            if (YalnizcaAscii(yol))
                return yol;

            string?[] adaylar =
            {
                Path.GetTempPath(),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Environment.GetEnvironmentVariable("PUBLIC")
            };

            foreach (string? aday in adaylar)
            {
                if (string.IsNullOrEmpty(aday))
                    continue;

                string klasor = Path.Combine(aday, "YMH219-FaceRecognition");
                if (!YalnizcaAscii(klasor))
                    continue;

                try
                {
                    Directory.CreateDirectory(klasor);
                    string hedef = Path.Combine(klasor, Path.GetFileName(yol));
                    File.Copy(yol, hedef, true);
                    return hedef;
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // Bu klasöre yazılamıyorsa sıradaki aday denenir.
                }
            }

            return yol;
        }
    }
}
