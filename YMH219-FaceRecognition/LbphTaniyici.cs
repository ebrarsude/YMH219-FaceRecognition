using System;
using System.Collections.Generic;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// LBPH (Local Binary Patterns Histograms) yüz tanıyıcısı. Az sayıda örnekle eğitilebilir ve ışık
    /// değişimlerine görece dayanıklıdır. Kişi adları, modelin istediği sayısal etiketlere burada çevrilir.
    /// </summary>
    public sealed class LbphTaniyici : IDisposable
    {
        private const int Yaricap = 1;
        private const int KomsuSayisi = 8;
        private const int IzgaraX = 8;
        private const int IzgaraY = 8;

        private readonly List<string> kisiler = new List<string>();
        private LBPHFaceRecognizer? model;

        public bool Egitildi
        {
            get { return model != null; }
        }

        public IReadOnlyList<string> Kisiler
        {
            get { return kisiler; }
        }

        /// <param name="yuzler">Hizalanmış gri yüz görüntüleri.</param>
        /// <param name="adlar">Her görüntünün kişi adı.</param>
        /// <exception cref="YuzTanimaException">İki farklı kişi yoksa veya eğitim başarısız olursa.</exception>
        public void Egit(IReadOnlyList<Mat> yuzler, IReadOnlyList<string> adlar)
        {
            List<string> farkliAdlar = adlar.Distinct(StringComparer.CurrentCultureIgnoreCase)
                                            .OrderBy(a => a, StringComparer.CurrentCulture)
                                            .ToList();
            if (farkliAdlar.Count < 2)
                throw new YuzTanimaException("Modeli eğitmek için en az iki farklı kişinin örneği gerekir.");

            int[] etiketler = adlar.Select(a => farkliAdlar.FindIndex(f => string.Equals(f, a, StringComparison.CurrentCultureIgnoreCase)))
                                   .ToArray();

            LBPHFaceRecognizer yeni = LBPHFaceRecognizer.Create(Yaricap, KomsuSayisi, IzgaraX, IzgaraY);
            try
            {
                yeni.Train(yuzler, etiketler);
            }
            catch (Exception ex) when (ex is OpenCVException || ex is OpenCvSharpException)
            {
                yeni.Dispose();
                throw new YuzTanimaException("Model eğitilemedi: " + ex.Message, ex);
            }

            model?.Dispose();
            model = yeni;
            kisiler.Clear();
            kisiler.AddRange(farkliAdlar);
        }

        /// <summary>Hizalanmış yüzün kime ait olduğunu tahmin eder.</summary>
        public TanimaSonucu Tani(Mat hizaliYuz, int esikYuzdesi)
        {
            if (model == null)
                return TanimaSonucu.ModelYok();

            model.Predict(hizaliYuz, out int etiket, out double mesafe);
            string? kisi = etiket >= 0 && etiket < kisiler.Count ? kisiler[etiket] : null;
            return TanimaSonucu.Olustur(kisi, mesafe, esikYuzdesi);
        }

        public void Sifirla()
        {
            model?.Dispose();
            model = null;
            kisiler.Clear();
        }

        public void Dispose()
        {
            Sifirla();
        }
    }
}
