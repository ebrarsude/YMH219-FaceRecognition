using System.Drawing;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Algılayıcının bir yüz için verdiği bilgiler: yüz dikdörtgeni, algılama skoru ve beş yüz noktası.
    /// "Sağ göz" kişinin sağ gözüdür; görüntüde solda kalır.
    /// </summary>
    public sealed class BulunanYuz
    {
        public BulunanYuz(Rectangle alan, float skor, PointF sagGoz, PointF solGoz, PointF burun, PointF agizSag, PointF agizSol)
        {
            Alan = alan;
            Skor = skor;
            SagGoz = sagGoz;
            SolGoz = solGoz;
            Burun = burun;
            AgizSag = agizSag;
            AgizSol = agizSol;
        }

        public Rectangle Alan { get; }

        /// <summary>Algılayıcının bu bölgenin yüz olduğundan ne kadar emin olduğu (0–1).</summary>
        public float Skor { get; }

        public PointF SagGoz { get; }

        public PointF SolGoz { get; }

        public PointF Burun { get; }

        public PointF AgizSag { get; }

        public PointF AgizSol { get; }

        public int Buyukluk
        {
            get { return Alan.Width * Alan.Height; }
        }

        public PointF[] Noktalar()
        {
            return new[] { SagGoz, SolGoz, Burun, AgizSag, AgizSol };
        }
    }
}
