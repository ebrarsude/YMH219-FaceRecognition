using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace YMH219_FaceRecognition
{
    /// <summary>Bir karedeki tek bir yüzün algılama ve tanıma sonucu.</summary>
    public sealed class YuzSonucu
    {
        public YuzSonucu(int sira, BulunanYuz yuz, TanimaSonucu tanima)
        {
            Sira = sira;
            Yuz = yuz;
            Tanima = tanima;
        }

        /// <summary>Yüzün karedeki sırası (soldan sağa, 1'den başlar).</summary>
        public int Sira { get; }

        public BulunanYuz Yuz { get; }

        public TanimaSonucu Tanima { get; }
    }

    /// <summary>Bir karenin işlenmesinin sonucu.</summary>
    public sealed class KareSonucu
    {
        public KareSonucu(IReadOnlyList<YuzSonucu> yuzler, Size kareBoyutu, double islemSuresiMs)
        {
            Yuzler = yuzler;
            KareBoyutu = kareBoyutu;
            IslemSuresiMs = islemSuresiMs;
        }

        public IReadOnlyList<YuzSonucu> Yuzler { get; }

        public Size KareBoyutu { get; }

        public double IslemSuresiMs { get; }

        public int TaninanSayisi
        {
            get { return Yuzler.Count(y => y.Tanima.Tanindi); }
        }

        /// <summary>Listenin altında gösterilen kısa özet, ör. "3 yüz · 2 tanındı".</summary>
        public string Ozet(bool modelVar)
        {
            if (Yuzler.Count == 0)
                return "Bu karede yüz bulunamadı.";

            string ozet = Yuzler.Count + " yüz";
            if (modelVar)
                ozet += " · " + TaninanSayisi + " tanındı";
            return ozet;
        }

        public static KareSonucu Bos(Size kareBoyutu)
        {
            return new KareSonucu(new List<YuzSonucu>(), kareBoyutu, 0);
        }
    }
}
