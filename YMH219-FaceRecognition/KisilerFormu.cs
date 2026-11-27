using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Kayıtlı kişileri ve örneklerini gösterir; kişiyi bütün örnekleriyle silmeye ve örnek klasörünü açmaya yarar.
    /// </summary>
    public partial class KisilerFormu : Form
    {
        private const int EnFazlaKucukResim = 60;

        private readonly OrnekDeposu depo;
        private bool degisiklikYapildi;

        public KisilerFormu(OrnekDeposu depo)
        {
            InitializeComponent();
            this.depo = depo;
        }

        /// <summary>Pencere açıkken bir kişi silindi mi?</summary>
        public bool DegisiklikYapildi
        {
            get { return degisiklikYapildi; }
        }

        private void KisilerFormu_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            List<KisiBilgisi> kisiler = depo.Kisiler();

            lvKisiler.BeginUpdate();
            lvKisiler.Items.Clear();
            foreach (KisiBilgisi kisi in kisiler)
            {
                ListViewItem satir = new ListViewItem(kisi.Ad);
                satir.SubItems.Add(kisi.OrnekSayisi.ToString());
                satir.Tag = kisi;
                lvKisiler.Items.Add(satir);
            }
            lvKisiler.EndUpdate();

            lblOzet.Text = kisiler.Count + " kişi · " + kisiler.Sum(k => k.OrnekSayisi) + " örnek";

            if (lvKisiler.Items.Count > 0)
                lvKisiler.Items[0].Selected = true;
            else
                OrnekleriGoster(null);

            btnKisiyiSil.Enabled = lvKisiler.Items.Count > 0;
        }

        private KisiBilgisi? SeciliKisi
        {
            get { return lvKisiler.SelectedItems.Count == 0 ? null : lvKisiler.SelectedItems[0].Tag as KisiBilgisi; }
        }

        private void lvKisiler_SelectedIndexChanged(object sender, EventArgs e)
        {
            OrnekleriGoster(SeciliKisi);
            btnKisiyiSil.Enabled = SeciliKisi != null;
        }

        private void OrnekleriGoster(KisiBilgisi? kisi)
        {
            KucukResimleriTemizle();

            if (kisi == null)
            {
                lblOrnekBaslik.Text = lvKisiler.Items.Count == 0 ? "Henüz kayıtlı kişi yok." : "Örnekler";
                return;
            }

            List<string> yollar = depo.OrnekYollari(kisi.Ad);
            lblOrnekBaslik.Text = kisi.Ad + " · " + yollar.Count + " örnek" +
                                  (yollar.Count > EnFazlaKucukResim ? " (ilk " + EnFazlaKucukResim + " tanesi gösteriliyor)" : "");

            flpOrnekler.SuspendLayout();
            foreach (string yol in yollar.Take(EnFazlaKucukResim))
            {
                Bitmap resim;
                try
                {
                    resim = GoruntuYardimcisi.KucukResimYukle(yol);
                }
                catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException)
                {
                    continue;   // bozuk bir örnek dosyası pencereyi engellemesin
                }

                flpOrnekler.Controls.Add(new PictureBox
                {
                    Size = new Size(72, 72),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Black,
                    Margin = new Padding(4),
                    Image = resim
                });
            }
            flpOrnekler.ResumeLayout();
        }

        private void KucukResimleriTemizle()
        {
            Control[] eskiler = flpOrnekler.Controls.Cast<Control>().ToArray();
            flpOrnekler.Controls.Clear();
            foreach (Control kontrol in eskiler)
            {
                if (kontrol is PictureBox kutu)
                    kutu.Image?.Dispose();
                kontrol.Dispose();
            }
        }

        private void btnKisiyiSil_Click(object sender, EventArgs e)
        {
            KisiBilgisi? kisi = SeciliKisi;
            if (kisi == null)
                return;

            DialogResult cevap = MessageBox.Show(this,
                "\"" + kisi.Ad + "\" kişisinin " + kisi.OrnekSayisi + " örneği silinsin mi?\nBu işlem geri alınamaz.",
                "Kişiyi sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            KucukResimleriTemizle();
            try
            {
                depo.KisiyiSil(kisi.Ad);
                degisiklikYapildi = true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Örnekler silinemedi.\n\nAyrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ListeyiYenile();
        }

        private void btnKlasoruAc_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(depo.KokKlasor);
                Process.Start(new ProcessStartInfo { FileName = depo.KokKlasor, UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(this, "Klasör açılamadı:\n" + depo.KokKlasor + "\n\nAyrıntı: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void KisilerFormu_FormClosed(object sender, FormClosedEventArgs e)
        {
            KucukResimleriTemizle();
        }
    }
}
