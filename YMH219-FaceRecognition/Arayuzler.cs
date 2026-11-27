using System;
using System.Collections.Generic;
using System.Drawing;

namespace YMH219_FaceRecognition
{
    /// <summary>Canlı görüntü kaynağı (web kamerası).</summary>
    public interface IGoruntuKaynagi : IDisposable
    {
        bool Acik { get; }

        /// <exception cref="KameraException">Kamera bulunamazsa, açılamazsa veya görüntü vermezse.</exception>
        void Ac(int kameraNo);

        /// <summary>Sıradaki kareyi döndürür; kamera görüntü vermiyorsa null döner.</summary>
        Bitmap? KareAl();

        void Kapat();
    }

    /// <summary>
    /// Yüz algılama ve tanıma işlemleri. Arayüz bu sözleşmeyi kullanır; OpenCV'ye bağlı ayrıntılar
    /// <see cref="YuzIslemcisi"/> sınıfındadır.
    /// </summary>
    public interface IYuzIslemcisi : IDisposable
    {
        /// <summary>Tanıma modeli eğitildi mi?</summary>
        bool Egitildi { get; }

        /// <summary>Modelin tanıdığı kişiler.</summary>
        IReadOnlyList<string> Kisiler { get; }

        /// <summary>Bir yüzün "tanındı" sayılması için gereken en düşük güven yüzdesi.</summary>
        int EsikYuzdesi { get; }

        void EsikAyarla(int yuzde);

        /// <summary>Karedeki bütün yüzleri bulur ve model eğitilmişse her birini tanımaya çalışır.</summary>
        KareSonucu Isle(Bitmap kare);

        /// <summary>
        /// Karedeki en büyük yüzü, eğitimde kullanılacak biçimde (hizalanmış, gri, sabit boyutlu) döndürür.
        /// Karede yüz yoksa null döner.
        /// </summary>
        Bitmap? EnBuyukYuzuHazirla(Bitmap kare);

        /// <exception cref="YuzTanimaException">Örnekler modeli eğitmeye yetmezse.</exception>
        void Egit(IReadOnlyList<YuzOrnegi> ornekler);

        /// <summary>Modeli siler; yüzler yalnızca algılanır.</summary>
        void ModeliSifirla();
    }
}
