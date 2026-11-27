using System;

namespace YMH219_FaceRecognition
{
    public enum TanimaDurumu
    {
        /// <summary>Tanıma modeli henüz eğitilmedi; yalnızca algılama yapıldı.</summary>
        ModelYok,

        /// <summary>En yakın kişiye benzerlik eşiğin altında kaldı.</summary>
        Bilinmiyor,

        /// <summary>Kişi tanındı.</summary>
        Tanindi
    }

    /// <summary>
    /// Bir yüz için tanıma sonucu. LBPH algoritmasının verdiği mesafe (küçük = daha benzer), kullanıcıya
    /// gösterilen 0–100 arası bir güven yüzdesine çevrilir: mesafe 0 → %100, <see cref="ReferansMesafe"/> → %50.
    /// </summary>
    public sealed class TanimaSonucu
    {
        /// <summary>Güven yüzdesinin %50 olduğu LBPH mesafesi.</summary>
        public const double ReferansMesafe = 80.0;

        private TanimaSonucu(TanimaDurumu durum, string? enYakinKisi, double mesafe, int guvenYuzdesi)
        {
            Durum = durum;
            EnYakinKisi = enYakinKisi;
            Mesafe = mesafe;
            GuvenYuzdesi = guvenYuzdesi;
        }

        public TanimaDurumu Durum { get; }

        /// <summary>Modeldeki en benzer kişi (sonuç "bilinmiyor" olsa da doldurulur).</summary>
        public string? EnYakinKisi { get; }

        public double Mesafe { get; }

        public int GuvenYuzdesi { get; }

        public bool Tanindi
        {
            get { return Durum == TanimaDurumu.Tanindi; }
        }

        /// <summary>Görüntü üzerinde ve listede yazan ad.</summary>
        public string Baslik
        {
            get
            {
                switch (Durum)
                {
                    case TanimaDurumu.Tanindi: return EnYakinKisi ?? "?";
                    case TanimaDurumu.Bilinmiyor: return "Bilinmiyor";
                    default: return "Yüz";
                }
            }
        }

        public static TanimaSonucu ModelYok()
        {
            return new TanimaSonucu(TanimaDurumu.ModelYok, null, double.NaN, 0);
        }

        /// <summary>Tahmini, güven yüzdesi eşiğe ulaşıyorsa "tanındı", ulaşmıyorsa "bilinmiyor" sayar.</summary>
        public static TanimaSonucu Olustur(string? enYakinKisi, double mesafe, int esikYuzdesi)
        {
            int guven = GuvenHesapla(mesafe);
            TanimaDurumu durum = enYakinKisi != null && guven >= esikYuzdesi ? TanimaDurumu.Tanindi : TanimaDurumu.Bilinmiyor;
            return new TanimaSonucu(durum, enYakinKisi, mesafe, guven);
        }

        public static int GuvenHesapla(double mesafe)
        {
            if (double.IsNaN(mesafe) || mesafe < 0)
                return 0;

            double oran = 1.0 - mesafe / (2 * ReferansMesafe);
            return (int)Math.Round(Math.Max(0.0, Math.Min(1.0, oran)) * 100, MidpointRounding.AwayFromZero);
        }

        public override string ToString()
        {
            return Durum == TanimaDurumu.ModelYok ? Baslik : Baslik + " (%" + GuvenYuzdesi + ")";
        }
    }
}
