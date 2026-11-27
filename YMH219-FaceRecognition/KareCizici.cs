using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Kareye yüz dikdörtgenlerini, yüz noktalarını ve ad etiketlerini çizer. Çizim .NET ile yapıldığından
    /// etiketlerde Türkçe karakterler doğru görünür.
    /// </summary>
    public sealed class KareCizici
    {
        public static readonly Color TanindiRengi = Color.FromArgb(46, 204, 113);
        public static readonly Color BilinmiyorRengi = Color.FromArgb(231, 76, 60);
        public static readonly Color ModelYokRengi = Color.FromArgb(52, 152, 219);

        public static Color Renk(TanimaSonucu tanima)
        {
            switch (tanima.Durum)
            {
                case TanimaDurumu.Tanindi: return TanindiRengi;
                case TanimaDurumu.Bilinmiyor: return BilinmiyorRengi;
                default: return ModelYokRengi;
            }
        }

        /// <summary>Etikette yazan metin, ör. "2. Ayşe %78".</summary>
        public static string EtiketMetni(YuzSonucu yuz)
        {
            string metin = yuz.Sira + ". " + yuz.Tanima.Baslik;
            if (yuz.Tanima.Durum != TanimaDurumu.ModelYok)
                metin += "  %" + yuz.Tanima.GuvenYuzdesi;
            return metin;
        }

        /// <summary>Karenin üzerine çizilmiş yeni bir görüntü döndürür; kare değiştirilmez.</summary>
        public Bitmap Ciz(Bitmap kare, IReadOnlyList<YuzSonucu> yuzler, bool noktalariGoster)
        {
            Bitmap sonuc = new Bitmap(kare.Width, kare.Height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(sonuc))
            {
                g.DrawImage(kare, 0, 0, kare.Width, kare.Height);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Büyük görüntüler küçültülerek gösterildiğinden çizgi ve yazı kareyle orantılı büyütülür.
                float olcek = Math.Max(1f, Math.Max(kare.Width, kare.Height) / 640f);
                using (Font yazi = new Font("Segoe UI", 13f * olcek, FontStyle.Bold, GraphicsUnit.Pixel))
                {
                    foreach (YuzSonucu yuz in yuzler)
                        YuzuCiz(g, yuz, yazi, olcek, noktalariGoster, kare.Size);
                }
            }
            return sonuc;
        }

        private static void YuzuCiz(Graphics g, YuzSonucu yuz, Font yazi, float olcek, bool noktalariGoster, Size kareBoyutu)
        {
            Color renk = Renk(yuz.Tanima);
            Rectangle alan = yuz.Yuz.Alan;

            using (Pen kalem = new Pen(renk, 2f * olcek))
            {
                g.DrawRectangle(kalem, alan);
            }

            if (noktalariGoster)
            {
                float r = 2.5f * olcek;
                using (SolidBrush nokta = new SolidBrush(Color.FromArgb(255, 235, 59)))
                {
                    foreach (PointF p in yuz.Yuz.Noktalar())
                        g.FillEllipse(nokta, p.X - r, p.Y - r, 2 * r, 2 * r);
                }
            }

            string metin = EtiketMetni(yuz);
            SizeF boyut = g.MeasureString(metin, yazi);
            float x = Math.Max(0, Math.Min(alan.Left, kareBoyutu.Width - boyut.Width - 6 * olcek));
            float y = alan.Top - boyut.Height - 4 * olcek;
            if (y < 0)
                y = Math.Min(alan.Bottom + 2 * olcek, kareBoyutu.Height - boyut.Height - 2);

            using (SolidBrush zemin = new SolidBrush(Color.FromArgb(220, renk)))
            {
                g.FillRectangle(zemin, x, y, boyut.Width + 6 * olcek, boyut.Height + 2 * olcek);
            }
            g.DrawString(metin, yazi, Brushes.White, x + 3 * olcek, y + 1 * olcek);
        }
    }
}
