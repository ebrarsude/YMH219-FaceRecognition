using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    /// <summary>
    /// Ana pencere: kamera görüntüsünü veya seçilen resmi gösterir, yüzleri işaretler, örnek eklemeyi,
    /// modeli eğitmeyi ve algılanan yüzleri kaydetmeyi sağlar. Kamera ve yüz işleme sınıflarını
    /// <see cref="IGoruntuKaynagi"/> ve <see cref="IYuzIslemcisi"/> arayüzleri üzerinden kullanır.
    /// </summary>
    public partial class AnaForm : Form
    {
        private const int ToplanacakOrnekSayisi = 10;
        private static readonly TimeSpan ToplamaAraligi = TimeSpan.FromMilliseconds(300);

        private static readonly Color Yesil = Color.FromArgb(46, 125, 50);
        private static readonly Color Kirmizi = Color.FromArgb(198, 40, 40);
        private static readonly Color Mavi = Color.FromArgb(21, 101, 192);
        private static readonly Color Turuncu = Color.FromArgb(239, 108, 0);
        private static readonly Color Sari = Color.FromArgb(249, 168, 37);
        private static readonly Color KoyuYazi = Color.FromArgb(38, 50, 56);
        private static readonly Color PasifZemin = Color.FromArgb(236, 239, 241);
        private static readonly Color PasifYazi = Color.FromArgb(144, 164, 174);

        private readonly IGoruntuKaynagi kamera;
        private readonly Func<IYuzIslemcisi> islemciOlustur;
        private readonly OrnekDeposu depo;
        private readonly YuzKaydedici kaydedici;
        private readonly KareCizici cizici = new KareCizici();
        private readonly Stopwatch fpsSayaci = new Stopwatch();

        private IYuzIslemcisi? islemci;
        private string? islemciHatasi;

        private CancellationTokenSource? kameraIptali;
        private Task? kameraGorevi;
        private bool kameraAciliyor;
        private int fpsKareSayisi;
        private double sonFps;

        private Bitmap? sonKare;
        private KareSonucu? sonSonuc;
        private int goruntuSurumu;
        private bool yenidenIsleniyor;
        private bool yenidenIslemeBekliyor;

        private string? toplananKisi;
        private int toplananSayi;
        private DateTime sonToplama = DateTime.MinValue;

        private int kisiSayisi;
        private int ornekSayisi;
        private bool egitimSuruyor;
        private bool modelGuncel = true;
        private bool kapatmaOnaylandi;

        public AnaForm(IGoruntuKaynagi kamera, Func<IYuzIslemcisi> islemciOlustur, OrnekDeposu depo, YuzKaydedici kaydedici)
        {
            InitializeComponent();
            this.kamera = kamera;
            this.islemciOlustur = islemciOlustur;
            this.depo = depo;
            this.kaydedici = kaydedici;
        }

        // ------------------------------------------------------------------
        //  Açılış ve kapanış
        // ------------------------------------------------------------------

        private void AnaForm_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
                cmbKamera.Items.Add("Kamera " + i);
            cmbKamera.SelectedIndex = 0;
            lblEsik.Text = EsikMetni(tbEsik.Value);

            try
            {
                islemci = islemciOlustur();
                islemci.EsikAyarla(tbEsik.Value);
                Bildir("Yüz algılama modeli yüklendi (YuNet).");
            }
            catch (YuzTanimaException ex)
            {
                islemciHatasi = ex.Message;
                lblUyari.Text = "⚠  " + ex.Message.Replace("\n\n", "  ").Replace("\n", " ");
                lblUyari.Visible = true;
                Bildir("Yüz algılama modeli yüklenemedi; görüntü gösterilir ama yüz aranmaz.");
            }

            KisileriYenile();
            ArayuzuGuncelle();
        }

        private async void AnaForm_Shown(object sender, EventArgs e)
        {
            if (islemciHatasi != null)
            {
                MessageBox.Show(this, islemciHatasi, "Model dosyası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tanıma modeli dosyaya yazılmaz; her açılışta kayıtlı örneklerden yeniden eğitilir.
            if (kisiSayisi >= 2)
                await ModeliEgitAsync(sessiz: true);
        }

        private async void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (kapatmaOnaylandi || (kameraIptali == null && !egitimSuruyor))
                return;

            // Kamera döngüsü ve eğitim bitmeden nesneler serbest bırakılmasın.
            e.Cancel = true;
            ToplamayiBitir(false);
            await KamerayiDurdurAsync();
            while (egitimSuruyor)
                await Task.Delay(50);

            kapatmaOnaylandi = true;
            Close();
        }

        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Image? gosterilen = pbGoruntu.Image;
            pbGoruntu.Image = null;
            gosterilen?.Dispose();
            sonKare?.Dispose();
            islemci?.Dispose();
            kamera.Dispose();
        }

        // ------------------------------------------------------------------
        //  Kamera
        // ------------------------------------------------------------------

        private async void btnKamera_Click(object sender, EventArgs e)
        {
            if (kameraIptali != null)
                await KamerayiDurdurAsync();
            else
                await KamerayiBaslatAsync();
        }

        private async Task KamerayiBaslatAsync()
        {
            int kameraNo = Math.Max(0, cmbKamera.SelectedIndex);
            kameraAciliyor = true;
            ArayuzuGuncelle();
            Bildir("Kamera " + kameraNo + " açılıyor…");

            try
            {
                await Task.Run(() => kamera.Ac(kameraNo));
            }
            catch (KameraException ex)
            {
                kameraAciliyor = false;
                ArayuzuGuncelle();
                Bildir("Kamera açılamadı.");
                MessageBox.Show(this, ex.Message, "Kamera açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            kameraAciliyor = false;
            goruntuSurumu++;
            kameraIptali = new CancellationTokenSource();
            fpsKareSayisi = 0;
            fpsSayaci.Restart();
            Bildir("Kamera " + kameraNo + " açık.");
            kameraGorevi = KameraDongusuAsync(kameraIptali.Token);
            ArayuzuGuncelle();
        }

        private async Task KamerayiDurdurAsync()
        {
            CancellationTokenSource? iptal = kameraIptali;
            Task? gorev = kameraGorevi;
            if (iptal == null || gorev == null)
                return;

            iptal.Cancel();
            await gorev;
        }

        /// <summary>
        /// Kareyi ve yüz işlemeyi arka planda yapar, sonucu arayüzde gösterir. Bir sonraki kare, önceki
        /// gösterilince istenir; böylece arayüz donmaz ve kareler birikmez.
        /// </summary>
        private async Task KameraDongusuAsync(CancellationToken iptal)
        {
            string? hata = null;
            try
            {
                while (!iptal.IsCancellationRequested)
                {
                    Bitmap? kare = await Task.Run(() => kamera.KareAl());
                    if (kare == null)
                    {
                        hata = "Kameradan görüntü alınamıyor. Kamera çıkarılmış ya da başka bir uygulama tarafından kullanılıyor olabilir.";
                        break;
                    }

                    KareSonucu? sonuc = null;
                    IYuzIslemcisi? etkin = islemci;
                    if (etkin != null)
                        sonuc = await Task.Run(() => etkin.Isle(kare));

                    if (iptal.IsCancellationRequested)
                    {
                        kare.Dispose();
                        break;
                    }

                    KareyiGoster(kare, sonuc);
                    FpsGuncelle(sonuc);

                    if (toplananKisi != null && sonuc != null)
                        await OrnekToplaAsync(sonuc);
                }
            }
            catch (Exception ex)
            {
                // Kamera döngüsünde beklenmeyen bir hata uygulamayı kapatmasın; kamera durdurulur ve kullanıcıya gösterilir.
                hata = "Görüntü işlenirken bir hata oluştu; kamera durduruldu.\n\nAyrıntı: " + ex.Message;
            }
            finally
            {
                kamera.Kapat();
                kameraIptali?.Dispose();
                kameraIptali = null;
                kameraGorevi = null;
                ToplamayiBitir(false);
                lblKareBilgisi.Text = "";
                ArayuzuGuncelle();
            }

            if (hata == null)
            {
                Bildir("Kamera durduruldu.");
            }
            else if (!kapatmaOnaylandi && !IsDisposed)
            {
                Bildir("Kamera durdu.");
                MessageBox.Show(this, hata, "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FpsGuncelle(KareSonucu? sonuc)
        {
            fpsKareSayisi++;
            if (fpsSayaci.ElapsedMilliseconds >= 1000)
            {
                sonFps = fpsKareSayisi * 1000.0 / fpsSayaci.ElapsedMilliseconds;
                fpsKareSayisi = 0;
                fpsSayaci.Restart();
            }

            if (sonKare != null)
            {
                lblKareBilgisi.Text = sonKare.Width + "×" + sonKare.Height + " · " + sonFps.ToString("0.0") + " fps" +
                                      (sonuc == null ? "" : " · işlem " + sonuc.IslemSuresiMs.ToString("0") + " ms");
            }
        }

        // ------------------------------------------------------------------
        //  Görüntü dosyası
        // ------------------------------------------------------------------

        private async void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            string dosya;
            using (OpenFileDialog pencere = new OpenFileDialog())
            {
                pencere.Title = "Yüz aranacak görüntüyü seçin";
                pencere.Filter = GoruntuYardimcisi.DosyaFiltresi;
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;
                dosya = pencere.FileName;
            }

            if (kameraIptali != null)
                await KamerayiDurdurAsync();

            Bitmap resim;
            try
            {
                resim = GoruntuYardimcisi.DosyadanYukle(dosya);
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is UnauthorizedAccessException || ex is OutOfMemoryException)
            {
                // GDI+ bozuk görüntülerde bazen OutOfMemoryException verir.
                MessageBox.Show(this, "Görüntü açılamadı. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.\n\nAyrıntı: " + ex.Message,
                                "Görüntü açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            goruntuSurumu++;
            int surum = goruntuSurumu;
            KareSonucu? sonuc = await IsleAsync(resim);
            if (surum != goruntuSurumu)
            {
                resim.Dispose();
                return;
            }

            KareyiGoster(resim, sonuc);
            lblKareBilgisi.Text = resim.Width + "×" + resim.Height + (sonuc == null ? "" : " · işlem " + sonuc.IslemSuresiMs.ToString("0") + " ms");
            Bildir(Path.GetFileName(dosya) + ": " + (sonuc == null ? "yüz algılama kapalı." : sonuc.Ozet(islemci?.Egitildi == true)));
        }

        /// <summary>Kareyi arka planda kendi kopyası üzerinde işler; hata olursa kullanıcıya bildirip null döner.</summary>
        private async Task<KareSonucu?> IsleAsync(Bitmap kare)
        {
            IYuzIslemcisi? etkin = islemci;
            if (etkin == null)
                return null;

            Bitmap kopya = new Bitmap(kare);
            try
            {
                return await Task.Run(() => etkin.Isle(kopya));
            }
            catch (Exception ex)
            {
                // OpenCV'den gelen beklenmeyen hatalar uygulamayı kapatmasın.
                MessageBox.Show(this, "Görüntü işlenemedi.\n\nAyrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            finally
            {
                kopya.Dispose();
            }
        }

        /// <summary>Kamera kapalıyken eşik veya model değişince gösterilen resim yeniden değerlendirilir.</summary>
        private async Task DuragiYenidenIsleAsync()
        {
            if (kameraIptali != null || islemci == null || sonKare == null)
                return;

            if (yenidenIsleniyor)
            {
                yenidenIslemeBekliyor = true;
                return;
            }

            yenidenIsleniyor = true;
            try
            {
                do
                {
                    yenidenIslemeBekliyor = false;
                    if (sonKare == null)
                        return;

                    int surum = goruntuSurumu;
                    Bitmap kopya = new Bitmap(sonKare);
                    KareSonucu? sonuc = await IsleAsync(kopya);
                    if (surum != goruntuSurumu || kameraIptali != null || sonuc == null)
                    {
                        kopya.Dispose();
                        return;
                    }
                    KareyiGoster(kopya, sonuc);
                }
                while (yenidenIslemeBekliyor);
            }
            finally
            {
                yenidenIsleniyor = false;
            }
        }

        // ------------------------------------------------------------------
        //  Gösterim
        // ------------------------------------------------------------------

        /// <summary>Kareyi gösterir; kare bundan sonra pencereye aittir (bir sonraki karede serbest bırakılır).</summary>
        private void KareyiGoster(Bitmap kare, KareSonucu? sonuc)
        {
            Bitmap? eski = sonKare;
            sonKare = kare;
            sonSonuc = sonuc;
            if (eski != null && !ReferenceEquals(eski, kare))
                eski.Dispose();

            GoruntuyuCiz();
            yuzListesi.Goster(sonuc == null ? new List<YuzSonucu>() : sonuc.Yuzler.ToList());
            lblYuzOzeti.Text = sonuc == null ? "Yüz algılama kapalı (model dosyası yok)." : sonuc.Ozet(islemci?.Egitildi == true);
            lblYerTutucu.Visible = false;
            KareDugmeleriniGuncelle();
        }

        private void GoruntuyuCiz()
        {
            if (sonKare == null)
                return;

            Bitmap gosterilecek = sonSonuc == null
                ? new Bitmap(sonKare)
                : cizici.Ciz(sonKare, sonSonuc.Yuzler, chkNoktalar.Checked);

            Image? eski = pbGoruntu.Image;
            pbGoruntu.Image = gosterilecek;
            eski?.Dispose();
        }

        private void chkNoktalar_CheckedChanged(object sender, EventArgs e)
        {
            GoruntuyuCiz();
        }

        // ------------------------------------------------------------------
        //  Örnek ekleme
        // ------------------------------------------------------------------

        private string? GecerliKisiAdi()
        {
            string ad = KisiAdiKurali.Temizle(cmbKisi.Text);
            string? hata = KisiAdiKurali.Denetle(ad);
            if (hata != null)
            {
                MessageBox.Show(this, hata, "Kişi adı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbKisi.Focus();
                return null;
            }
            return ad;
        }

        private async void btnYuzEkle_Click(object sender, EventArgs e)
        {
            IYuzIslemcisi? etkin = islemci;
            if (etkin == null || sonKare == null)
                return;

            string? ad = GecerliKisiAdi();
            if (ad == null)
                return;

            int yuzSayisi = sonSonuc?.Yuzler.Count ?? 0;
            Bitmap kopya = new Bitmap(sonKare);
            Bitmap? yuz;
            try
            {
                yuz = await Task.Run(() => etkin.EnBuyukYuzuHazirla(kopya));
            }
            catch (Exception ex)
            {
                // OpenCV'den gelen beklenmeyen hatalar uygulamayı kapatmasın.
                MessageBox.Show(this, "Yüz hazırlanamadı.\n\nAyrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                kopya.Dispose();
            }

            if (yuz == null)
            {
                MessageBox.Show(this, "Görüntüde yüz bulunamadı. Yüzün önden ve iyi aydınlatılmış göründüğü bir kare seçin.",
                                "Örnek eklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (yuz)
            {
                if (!OrnegiKaydet(ad, yuz))
                    return;
            }

            modelGuncel = false;
            KisileriYenile();
            int toplam = depo.OrnekYollari(ad).Count;
            lblOrnekBilgi.Text = ad + " için örnek eklendi (toplam " + toplam + ")." +
                                 (yuzSayisi > 1 ? " Karede birden çok yüz vardı; en büyüğü alındı." : "");
            Bildir(lblOrnekBilgi.Text);
            ArayuzuGuncelle();
        }

        private void btnOrnekTopla_Click(object sender, EventArgs e)
        {
            if (toplananKisi != null)
            {
                ToplamayiBitir(false);
                return;
            }

            if (kameraIptali == null)
            {
                MessageBox.Show(this, "Örnek toplamak için önce kamerayı başlatın. Seçilen bir resimden örnek eklemek için \"Bu Yüzü Ekle\"yi kullanın.",
                                "Kamera kapalı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? ad = GecerliKisiAdi();
            if (ad == null)
                return;

            toplananKisi = ad;
            toplananSayi = 0;
            sonToplama = DateTime.MinValue;
            pbToplama.Maximum = ToplanacakOrnekSayisi;
            pbToplama.Value = 0;
            lblOrnekBilgi.Text = ad + " için örnek toplanıyor. Başınızı hafifçe sağa sola çevirerek kameraya bakın.";
            Bildir(ad + " için " + ToplanacakOrnekSayisi + " örnek toplanıyor…");
            ArayuzuGuncelle();
        }

        /// <summary>Örnek toplanırken her karede çağrılır: karede tek yüz varsa belirli aralıklarla bir örnek kaydeder.</summary>
        private async Task OrnekToplaAsync(KareSonucu sonuc)
        {
            IYuzIslemcisi? etkin = islemci;
            string? kisi = toplananKisi;
            if (etkin == null || kisi == null || sonKare == null)
                return;

            if (sonuc.Yuzler.Count != 1)
            {
                lblOrnekBilgi.Text = sonuc.Yuzler.Count == 0
                    ? "Yüz görünmüyor; kameraya önden bakın."
                    : "Karede birden çok yüz var; yalnızca " + kisi + " görünmeli.";
                return;
            }

            if (DateTime.Now - sonToplama < ToplamaAraligi)
                return;
            sonToplama = DateTime.Now;

            Bitmap kopya = new Bitmap(sonKare);
            Bitmap? yuz;
            try
            {
                yuz = await Task.Run(() => etkin.EnBuyukYuzuHazirla(kopya));
            }
            finally
            {
                kopya.Dispose();
            }

            if (yuz == null)
                return;

            using (yuz)
            {
                if (toplananKisi != kisi || !OrnegiKaydet(kisi, yuz))
                    return;
            }

            toplananSayi++;
            pbToplama.Value = Math.Min(toplananSayi, pbToplama.Maximum);
            lblOrnekBilgi.Text = kisi + ": " + toplananSayi + " / " + ToplanacakOrnekSayisi + " örnek";

            if (toplananSayi >= ToplanacakOrnekSayisi)
                ToplamayiBitir(true);
        }

        private bool OrnegiKaydet(string kisi, Bitmap yuz)
        {
            try
            {
                depo.Ekle(kisi, yuz, DateTime.Now);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ExternalException || ex is ArgumentException)
            {
                ToplamayiBitir(false);
                MessageBox.Show(this, "Örnek kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ToplamayiBitir(bool tamamlandi)
        {
            string? kisi = toplananKisi;
            if (kisi == null)
                return;

            toplananKisi = null;
            if (toplananSayi > 0)
            {
                modelGuncel = false;
                KisileriYenile();
            }

            lblOrnekBilgi.Text = tamamlandi
                ? kisi + " için " + toplananSayi + " örnek eklendi. Modeli güncellemek için \"Modeli Eğit\"e basın."
                : "Örnek toplama durdu; " + kisi + " için " + toplananSayi + " örnek eklendi.";
            Bildir(lblOrnekBilgi.Text);
            ArayuzuGuncelle();
        }

        // ------------------------------------------------------------------
        //  Model
        // ------------------------------------------------------------------

        private async void btnEgit_Click(object sender, EventArgs e)
        {
            await ModeliEgitAsync(sessiz: false);
        }

        private async Task ModeliEgitAsync(bool sessiz)
        {
            IYuzIslemcisi? etkin = islemci;
            if (etkin == null || egitimSuruyor)
                return;

            List<KisiBilgisi> kisiler = depo.Kisiler();
            if (kisiler.Count < 2)
            {
                if (!sessiz)
                {
                    MessageBox.Show(this, "Modeli eğitmek için en az iki farklı kişinin örneği gerekir.\n" +
                                          "Kişi adını yazıp kameradan \"10 Örnek Topla\" ile ya da resimden \"Bu Yüzü Ekle\" ile örnek ekleyin.",
                                    "Model eğitilemedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            List<YuzOrnegi> ornekler = depo.TumOrnekler();
            egitimSuruyor = true;
            ArayuzuGuncelle();
            Bildir("Model eğitiliyor (" + kisiler.Count + " kişi, " + ornekler.Count + " örnek)…");
            Stopwatch sure = Stopwatch.StartNew();

            try
            {
                await Task.Run(() => etkin.Egit(ornekler));
                modelGuncel = true;

                string azOrnekli = string.Join(", ", kisiler.Where(k => k.OrnekSayisi < 5).Select(k => k.Ad));
                Bildir("Model eğitildi: " + kisiler.Count + " kişi, " + ornekler.Count + " örnek (" + sure.Elapsed.TotalSeconds.ToString("0.0") + " sn)." +
                       (azOrnekli.Length > 0 ? " Az örneği olanlar: " + azOrnekli + " (en az 10 önerilir)." : ""));
            }
            catch (YuzTanimaException ex)
            {
                Bildir("Model eğitilemedi.");
                if (!sessiz)
                    MessageBox.Show(this, ex.Message, "Model eğitilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                egitimSuruyor = false;
                ArayuzuGuncelle();
            }

            await DuragiYenidenIsleAsync();
        }

        private async void btnKisiler_Click(object sender, EventArgs e)
        {
            bool degisti;
            using (KisilerFormu pencere = new KisilerFormu(depo))
            {
                pencere.ShowDialog(this);
                degisti = pencere.DegisiklikYapildi;
            }

            if (!degisti)
                return;

            KisileriYenile();

            // Silinen kişi modelde kalmasın: model kalan örneklerle yeniden eğitilir ya da silinir.
            if (kisiSayisi >= 2)
            {
                await ModeliEgitAsync(sessiz: true);
            }
            else
            {
                islemci?.ModeliSifirla();
                modelGuncel = true;
                Bildir("En az iki kişi kalmadığı için tanıma modeli silindi; yüzler yalnızca algılanacak.");
                ArayuzuGuncelle();
                await DuragiYenidenIsleAsync();
            }
        }

        private async void tbEsik_ValueChanged(object sender, EventArgs e)
        {
            lblEsik.Text = EsikMetni(tbEsik.Value);
            islemci?.EsikAyarla(tbEsik.Value);
            await DuragiYenidenIsleAsync();
        }

        public static string EsikMetni(int yuzde)
        {
            return "Tanıma eşiği: %" + yuzde + (yuzde >= 70 ? " (seçici)" : yuzde <= 40 ? " (gevşek)" : "");
        }

        // ------------------------------------------------------------------
        //  Yüzleri kaydetme
        // ------------------------------------------------------------------

        private void btnYuzleriKaydet_Click(object sender, EventArgs e)
        {
            if (sonKare == null || sonSonuc == null || sonSonuc.Yuzler.Count == 0)
                return;

            try
            {
                List<string> dosyalar = kaydedici.Kaydet(sonKare, sonSonuc.Yuzler, DateTime.Now);
                Bildir(dosyalar.Count + " yüz kaydedildi: " + kaydedici.Klasor);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ExternalException)
            {
                MessageBox.Show(this, "Yüzler kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKayitKlasoru_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(kaydedici.Klasor);
                Process.Start(new ProcessStartInfo { FileName = kaydedici.Klasor, UseShellExecute = true });
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.ComponentModel.Win32Exception)
            {
                MessageBox.Show(this, "Klasör açılamadı:\n" + kaydedici.Klasor + "\n\nAyrıntı: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------
        //  Arayüz durumu
        // ------------------------------------------------------------------

        private void KisileriYenile()
        {
            List<KisiBilgisi> kisiler = depo.Kisiler();
            kisiSayisi = kisiler.Count;
            ornekSayisi = kisiler.Sum(k => k.OrnekSayisi);

            string yazili = cmbKisi.Text;
            cmbKisi.BeginUpdate();
            cmbKisi.Items.Clear();
            foreach (KisiBilgisi kisi in kisiler)
                cmbKisi.Items.Add(kisi.Ad);
            cmbKisi.EndUpdate();
            cmbKisi.Text = yazili;
        }

        private void ArayuzuGuncelle()
        {
            bool kameraAcik = kameraIptali != null;

            btnKamera.Enabled = !kameraAciliyor;
            btnKamera.Text = kameraAcik ? "■  Kamerayı Durdur" : kameraAciliyor ? "Kamera açılıyor…" : "▶  Kamerayı Başlat";
            cmbKamera.Enabled = !kameraAcik && !kameraAciliyor;
            btnGoruntuSec.Enabled = !kameraAciliyor && toplananKisi == null;

            btnOrnekTopla.Enabled = islemci != null && (kameraAcik || toplananKisi != null) && !egitimSuruyor;
            btnOrnekTopla.Text = toplananKisi != null ? "■  Toplamayı Durdur" : "●  " + ToplanacakOrnekSayisi + " Örnek Topla";
            cmbKisi.Enabled = toplananKisi == null;

            btnEgit.Enabled = islemci != null && !egitimSuruyor && toplananKisi == null && kisiSayisi >= 2;
            btnKisiler.Enabled = !egitimSuruyor && toplananKisi == null;
            tbEsik.Enabled = islemci != null;

            DugmeyiBoya(btnKamera, kameraAcik ? Kirmizi : Yesil, Color.White);
            DugmeyiBoya(btnOrnekTopla, Kirmizi, Color.White);
            DugmeyiBoya(btnEgit, !modelGuncel && kisiSayisi >= 2 ? Turuncu : Mavi, Color.White);
            DugmeyiBoya(btnGoruntuSec, Color.White, KoyuYazi);
            DugmeyiBoya(btnKisiler, Color.White, KoyuYazi);

            KareDugmeleriniGuncelle();
            ModelDurumunuGoster();
        }

        private void KareDugmeleriniGuncelle()
        {
            btnYuzleriKaydet.Enabled = sonKare != null && sonSonuc != null && sonSonuc.Yuzler.Count > 0;
            btnYuzEkle.Enabled = islemci != null && sonKare != null && toplananKisi == null && !egitimSuruyor;
            DugmeyiBoya(btnYuzleriKaydet, Color.White, KoyuYazi);
            DugmeyiBoya(btnYuzEkle, Color.White, KoyuYazi);
        }

        /// <summary>Kapalı düğmeler gri gösterilir; renkli bir düğmenin tıklanabilir sanılmasını önler.</summary>
        private static void DugmeyiBoya(Button dugme, Color zemin, Color yazi)
        {
            Color yeniZemin = dugme.Enabled ? zemin : PasifZemin;
            Color yeniYazi = dugme.Enabled ? yazi : PasifYazi;
            if (dugme.BackColor != yeniZemin)
                dugme.BackColor = yeniZemin;
            if (dugme.ForeColor != yeniYazi)
                dugme.ForeColor = yeniYazi;
        }

        private void ModelDurumunuGoster()
        {
            if (islemci == null)
            {
                lblModelDurumu.Text = "ALGILAMA MODELİ YOK";
                lblModelDurumu.BackColor = Kirmizi;
            }
            else if (egitimSuruyor)
            {
                lblModelDurumu.Text = "MODEL EĞİTİLİYOR…";
                lblModelDurumu.BackColor = Mavi;
            }
            else if (!islemci.Egitildi)
            {
                lblModelDurumu.Text = "MODEL EĞİTİLMEDİ";
                lblModelDurumu.BackColor = Sari;
            }
            else if (!modelGuncel)
            {
                lblModelDurumu.Text = "MODEL GÜNCEL DEĞİL";
                lblModelDurumu.BackColor = Turuncu;
            }
            else
            {
                lblModelDurumu.Text = "MODEL HAZIR · " + islemci.Kisiler.Count + " KİŞİ";
                lblModelDurumu.BackColor = Yesil;
            }

            string model = islemci != null && islemci.Egitildi
                ? "Modeldeki kişiler: " + string.Join(", ", islemci.Kisiler)
                : "Model eğitilmedi (en az 2 kişi gerekir).";
            lblModelOzeti.Text = kisiSayisi + " kişi · " + ornekSayisi + " örnek kayıtlı" + Environment.NewLine + model;
        }

        private void Bildir(string mesaj)
        {
            lblDurum.Text = DateTime.Now.ToString("HH:mm:ss") + "   " + mesaj;
        }
    }
}
