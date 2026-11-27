using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Algılanan yüzleri listeler: renkli sıra numarası, ad, ayrıntı satırı ve güven çubuğu.
    /// Renkler görüntüdeki dikdörtgenlerle aynıdır (yeşil tanındı, kırmızı bilinmiyor, mavi model yok).
    /// </summary>
    public class YuzListesi : ListBox
    {
        public YuzListesi()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 46;
            IntegralHeight = false;
            BorderStyle = BorderStyle.None;
        }

        public void Goster(IReadOnlyList<YuzSonucu> yuzler)
        {
            BeginUpdate();
            Items.Clear();
            foreach (YuzSonucu yuz in yuzler)
                Items.Add(yuz);
            EndUpdate();
        }

        /// <summary>Ad satırının altındaki ayrıntı, ör. "Güven %78 · algılama %94".</summary>
        public static string AyrintiMetni(YuzSonucu yuz)
        {
            string algilama = "algılama %" + (int)Math.Round(yuz.Yuz.Skor * 100);
            switch (yuz.Tanima.Durum)
            {
                case TanimaDurumu.Tanindi:
                    return "Güven %" + yuz.Tanima.GuvenYuzdesi + " · " + algilama;
                case TanimaDurumu.Bilinmiyor:
                    return yuz.Tanima.EnYakinKisi == null
                        ? algilama
                        : "En yakın: " + yuz.Tanima.EnYakinKisi + " (%" + yuz.Tanima.GuvenYuzdesi + ") · " + algilama;
                default:
                    return "Model eğitilmedi · " + algilama;
            }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count || !(Items[e.Index] is YuzSonucu yuz))
                return;

            Graphics g = e.Graphics;
            Rectangle satir = e.Bounds;
            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush zemin = new SolidBrush(secili ? Color.FromArgb(232, 240, 254) : BackColor))
                g.FillRectangle(zemin, satir);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color renk = KareCizici.Renk(yuz.Tanima);

            Rectangle daire = new Rectangle(satir.X + 4, satir.Y + 8, 28, 28);
            using (SolidBrush firca = new SolidBrush(renk))
                g.FillEllipse(firca, daire);
            using (Font numaraYazisi = new Font(Font.FontFamily, 9f, FontStyle.Bold))
                TextRenderer.DrawText(g, yuz.Sira.ToString(), numaraYazisi, daire, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            int metinX = daire.Right + 8;
            int cubukGenisligi = 56;
            Rectangle adAlani = new Rectangle(metinX, satir.Y + 5, satir.Width - metinX - cubukGenisligi - 8, 20);
            Rectangle ayrintiAlani = new Rectangle(metinX, satir.Y + 24, satir.Width - metinX - 4, 18);

            using (Font adYazisi = new Font(Font.FontFamily, 10f, FontStyle.Bold))
                TextRenderer.DrawText(g, yuz.Tanima.Baslik, adYazisi, adAlani, Color.FromArgb(38, 50, 56),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            using (Font ayrintiYazisi = new Font(Font.FontFamily, 8.25f))
                TextRenderer.DrawText(g, AyrintiMetni(yuz), ayrintiYazisi, ayrintiAlani, Color.FromArgb(96, 125, 139),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (yuz.Tanima.Durum != TanimaDurumu.ModelYok)
            {
                Rectangle cubuk = new Rectangle(satir.Right - cubukGenisligi - 4, satir.Y + 12, cubukGenisligi, 6);
                using (SolidBrush bos = new SolidBrush(Color.FromArgb(224, 228, 232)))
                    g.FillRectangle(bos, cubuk);
                int dolu = cubuk.Width * yuz.Tanima.GuvenYuzdesi / 100;
                using (SolidBrush firca = new SolidBrush(renk))
                    g.FillRectangle(firca, cubuk.X, cubuk.Y, dolu, cubuk.Height);
            }

            using (Pen ayirici = new Pen(Color.FromArgb(236, 239, 241)))
                g.DrawLine(ayirici, satir.X + 4, satir.Bottom - 1, satir.Right - 4, satir.Bottom - 1);
        }
    }
}
