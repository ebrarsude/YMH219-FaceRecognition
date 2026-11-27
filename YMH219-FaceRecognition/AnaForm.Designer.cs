namespace YMH219_FaceRecognition
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblModelDurumu = new System.Windows.Forms.Label();
            this.pnlAraclar = new System.Windows.Forms.Panel();
            this.btnKamera = new System.Windows.Forms.Button();
            this.cmbKamera = new System.Windows.Forms.ComboBox();
            this.btnGoruntuSec = new System.Windows.Forms.Button();
            this.btnYuzleriKaydet = new System.Windows.Forms.Button();
            this.btnKayitKlasoru = new System.Windows.Forms.Button();
            this.chkNoktalar = new System.Windows.Forms.CheckBox();
            this.lblUyari = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.pnlYuzlerKart = new System.Windows.Forms.Panel();
            this.lblYuzlerBaslik = new System.Windows.Forms.Label();
            this.yuzListesi = new YMH219_FaceRecognition.YuzListesi();
            this.lblYuzOzeti = new System.Windows.Forms.Label();
            this.pnlOrnekKart = new System.Windows.Forms.Panel();
            this.lblOrnekBaslik = new System.Windows.Forms.Label();
            this.lblKisi = new System.Windows.Forms.Label();
            this.cmbKisi = new System.Windows.Forms.ComboBox();
            this.btnYuzEkle = new System.Windows.Forms.Button();
            this.btnOrnekTopla = new System.Windows.Forms.Button();
            this.pbToplama = new System.Windows.Forms.ProgressBar();
            this.lblOrnekBilgi = new System.Windows.Forms.Label();
            this.pnlModelKart = new System.Windows.Forms.Panel();
            this.lblModelBaslik = new System.Windows.Forms.Label();
            this.lblModelOzeti = new System.Windows.Forms.Label();
            this.btnEgit = new System.Windows.Forms.Button();
            this.btnKisiler = new System.Windows.Forms.Button();
            this.lblEsik = new System.Windows.Forms.Label();
            this.tbEsik = new System.Windows.Forms.TrackBar();
            this.pnlGoruntu = new System.Windows.Forms.Panel();
            this.lblYerTutucu = new System.Windows.Forms.Label();
            this.pbGoruntu = new System.Windows.Forms.PictureBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblKareBilgisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlUst.SuspendLayout();
            this.pnlAraclar.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlYuzlerKart.SuspendLayout();
            this.pnlOrnekKart.SuspendLayout();
            this.pnlModelKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbEsik)).BeginInit();
            this.pnlGoruntu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(32)))), ((int)(((byte)(43)))));
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Controls.Add(this.lblModelDurumu);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1200, 64);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(18, 8);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yüz Tanıma Laboratuvarı";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(164)))), ((int)(((byte)(174)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(21, 40);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "YMH219 · OpenCvSharp · YuNet yüz algılama + LBPH yüz tanıma";
            // 
            // lblModelDurumu
            // 
            this.lblModelDurumu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModelDurumu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(168)))), ((int)(((byte)(37)))));
            this.lblModelDurumu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblModelDurumu.ForeColor = System.Drawing.Color.White;
            this.lblModelDurumu.Location = new System.Drawing.Point(944, 18);
            this.lblModelDurumu.Name = "lblModelDurumu";
            this.lblModelDurumu.Size = new System.Drawing.Size(240, 28);
            this.lblModelDurumu.TabIndex = 2;
            this.lblModelDurumu.Text = "MODEL EĞİTİLMEDİ";
            this.lblModelDurumu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlAraclar
            // 
            this.pnlAraclar.BackColor = System.Drawing.Color.White;
            this.pnlAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAraclar.Controls.Add(this.chkNoktalar);
            this.pnlAraclar.Controls.Add(this.btnKayitKlasoru);
            this.pnlAraclar.Controls.Add(this.btnYuzleriKaydet);
            this.pnlAraclar.Controls.Add(this.btnGoruntuSec);
            this.pnlAraclar.Controls.Add(this.cmbKamera);
            this.pnlAraclar.Controls.Add(this.btnKamera);
            this.pnlAraclar.Location = new System.Drawing.Point(0, 64);
            this.pnlAraclar.Name = "pnlAraclar";
            this.pnlAraclar.Size = new System.Drawing.Size(1200, 56);
            this.pnlAraclar.TabIndex = 1;
            // 
            // btnKamera
            // 
            this.btnKamera.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnKamera.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKamera.FlatAppearance.BorderSize = 0;
            this.btnKamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKamera.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnKamera.ForeColor = System.Drawing.Color.White;
            this.btnKamera.Location = new System.Drawing.Point(16, 10);
            this.btnKamera.Name = "btnKamera";
            this.btnKamera.Size = new System.Drawing.Size(176, 36);
            this.btnKamera.TabIndex = 0;
            this.btnKamera.Text = "▶  Kamerayı Başlat";
            this.btnKamera.UseVisualStyleBackColor = false;
            this.btnKamera.Click += new System.EventHandler(this.btnKamera_Click);
            // 
            // cmbKamera
            // 
            this.cmbKamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKamera.FormattingEnabled = true;
            this.cmbKamera.Location = new System.Drawing.Point(200, 17);
            this.cmbKamera.Name = "cmbKamera";
            this.cmbKamera.Size = new System.Drawing.Size(96, 23);
            this.cmbKamera.TabIndex = 1;
            // 
            // btnGoruntuSec
            // 
            this.btnGoruntuSec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGoruntuSec.BackColor = System.Drawing.Color.White;
            this.btnGoruntuSec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGoruntuSec.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnGoruntuSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoruntuSec.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnGoruntuSec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnGoruntuSec.Location = new System.Drawing.Point(312, 10);
            this.btnGoruntuSec.Name = "btnGoruntuSec";
            this.btnGoruntuSec.Size = new System.Drawing.Size(132, 36);
            this.btnGoruntuSec.TabIndex = 2;
            this.btnGoruntuSec.Text = "Görüntü Seç…";
            this.btnGoruntuSec.UseVisualStyleBackColor = false;
            this.btnGoruntuSec.Click += new System.EventHandler(this.btnGoruntuSec_Click);
            // 
            // btnYuzleriKaydet
            // 
            this.btnYuzleriKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnYuzleriKaydet.BackColor = System.Drawing.Color.White;
            this.btnYuzleriKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYuzleriKaydet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnYuzleriKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYuzleriKaydet.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnYuzleriKaydet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnYuzleriKaydet.Location = new System.Drawing.Point(452, 10);
            this.btnYuzleriKaydet.Name = "btnYuzleriKaydet";
            this.btnYuzleriKaydet.Size = new System.Drawing.Size(132, 36);
            this.btnYuzleriKaydet.TabIndex = 3;
            this.btnYuzleriKaydet.Text = "Yüzleri Kaydet";
            this.btnYuzleriKaydet.UseVisualStyleBackColor = false;
            this.btnYuzleriKaydet.Click += new System.EventHandler(this.btnYuzleriKaydet_Click);
            // 
            // btnKayitKlasoru
            // 
            this.btnKayitKlasoru.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKayitKlasoru.BackColor = System.Drawing.Color.White;
            this.btnKayitKlasoru.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKayitKlasoru.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnKayitKlasoru.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitKlasoru.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnKayitKlasoru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnKayitKlasoru.Location = new System.Drawing.Point(592, 10);
            this.btnKayitKlasoru.Name = "btnKayitKlasoru";
            this.btnKayitKlasoru.Size = new System.Drawing.Size(124, 36);
            this.btnKayitKlasoru.TabIndex = 4;
            this.btnKayitKlasoru.Text = "Kayıt Klasörü";
            this.btnKayitKlasoru.UseVisualStyleBackColor = false;
            this.btnKayitKlasoru.Click += new System.EventHandler(this.btnKayitKlasoru_Click);
            // 
            // chkNoktalar
            // 
            this.chkNoktalar.AutoSize = true;
            this.chkNoktalar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.chkNoktalar.Checked = true;
            this.chkNoktalar.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNoktalar.Location = new System.Drawing.Point(734, 19);
            this.chkNoktalar.Name = "chkNoktalar";
            this.chkNoktalar.TabIndex = 5;
            this.chkNoktalar.Text = "Yüz noktalarını göster";
            this.chkNoktalar.UseVisualStyleBackColor = true;
            this.chkNoktalar.CheckedChanged += new System.EventHandler(this.chkNoktalar_CheckedChanged);
            // 
            // lblUyari
            // 
            this.lblUyari.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.lblUyari.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUyari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblUyari.Location = new System.Drawing.Point(0, 120);
            this.lblUyari.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.lblUyari.Name = "lblUyari";
            this.lblUyari.Size = new System.Drawing.Size(1200, 70);
            this.lblUyari.TabIndex = 2;
            this.lblUyari.Text = "";
            this.lblUyari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUyari.Visible = false;
            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSag.Controls.Add(this.pnlModelKart);
            this.pnlSag.Controls.Add(this.pnlOrnekKart);
            this.pnlSag.Controls.Add(this.pnlYuzlerKart);
            this.pnlSag.AutoScroll = true;
            this.pnlSag.Location = new System.Drawing.Point(860, 120);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(340, 618);
            this.pnlSag.TabIndex = 4;
            // 
            // pnlYuzlerKart
            // 
            this.pnlYuzlerKart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlYuzlerKart.BackColor = System.Drawing.Color.White;
            this.pnlYuzlerKart.Controls.Add(this.lblYuzOzeti);
            this.pnlYuzlerKart.Controls.Add(this.yuzListesi);
            this.pnlYuzlerKart.Controls.Add(this.lblYuzlerBaslik);
            this.pnlYuzlerKart.Location = new System.Drawing.Point(12, 12);
            this.pnlYuzlerKart.Name = "pnlYuzlerKart";
            this.pnlYuzlerKart.Size = new System.Drawing.Size(316, 206);
            this.pnlYuzlerKart.TabIndex = 0;
            // 
            // lblYuzlerBaslik
            // 
            this.lblYuzlerBaslik.AutoSize = true;
            this.lblYuzlerBaslik.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblYuzlerBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblYuzlerBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblYuzlerBaslik.Name = "lblYuzlerBaslik";
            this.lblYuzlerBaslik.TabIndex = 0;
            this.lblYuzlerBaslik.Text = "ALGILANAN YÜZLER";
            // 
            // yuzListesi
            // 
            this.yuzListesi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.yuzListesi.BackColor = System.Drawing.Color.White;
            this.yuzListesi.FormattingEnabled = true;
            this.yuzListesi.Location = new System.Drawing.Point(12, 32);
            this.yuzListesi.Name = "yuzListesi";
            this.yuzListesi.Size = new System.Drawing.Size(292, 140);
            this.yuzListesi.TabIndex = 1;
            // 
            // lblYuzOzeti
            // 
            this.lblYuzOzeti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblYuzOzeti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblYuzOzeti.Location = new System.Drawing.Point(12, 178);
            this.lblYuzOzeti.Name = "lblYuzOzeti";
            this.lblYuzOzeti.Size = new System.Drawing.Size(292, 20);
            this.lblYuzOzeti.TabIndex = 2;
            this.lblYuzOzeti.Text = "Henüz görüntü yok.";
            // 
            // pnlOrnekKart
            // 
            this.pnlOrnekKart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOrnekKart.BackColor = System.Drawing.Color.White;
            this.pnlOrnekKart.Controls.Add(this.lblOrnekBilgi);
            this.pnlOrnekKart.Controls.Add(this.pbToplama);
            this.pnlOrnekKart.Controls.Add(this.btnOrnekTopla);
            this.pnlOrnekKart.Controls.Add(this.btnYuzEkle);
            this.pnlOrnekKart.Controls.Add(this.cmbKisi);
            this.pnlOrnekKart.Controls.Add(this.lblKisi);
            this.pnlOrnekKart.Controls.Add(this.lblOrnekBaslik);
            this.pnlOrnekKart.Location = new System.Drawing.Point(12, 230);
            this.pnlOrnekKart.Name = "pnlOrnekKart";
            this.pnlOrnekKart.Size = new System.Drawing.Size(316, 176);
            this.pnlOrnekKart.TabIndex = 1;
            // 
            // lblOrnekBaslik
            // 
            this.lblOrnekBaslik.AutoSize = true;
            this.lblOrnekBaslik.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblOrnekBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblOrnekBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblOrnekBaslik.Name = "lblOrnekBaslik";
            this.lblOrnekBaslik.TabIndex = 0;
            this.lblOrnekBaslik.Text = "ÖRNEK EKLE";
            // 
            // lblKisi
            // 
            this.lblKisi.AutoSize = true;
            this.lblKisi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblKisi.Location = new System.Drawing.Point(12, 32);
            this.lblKisi.Name = "lblKisi";
            this.lblKisi.TabIndex = 1;
            this.lblKisi.Text = "Kişi adı";
            // 
            // cmbKisi
            // 
            this.cmbKisi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKisi.FormattingEnabled = true;
            this.cmbKisi.Location = new System.Drawing.Point(12, 52);
            this.cmbKisi.MaxLength = 30;
            this.cmbKisi.Name = "cmbKisi";
            this.cmbKisi.Size = new System.Drawing.Size(292, 25);
            this.cmbKisi.TabIndex = 2;
            // 
            // btnYuzEkle
            // 
            this.btnYuzEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnYuzEkle.BackColor = System.Drawing.Color.White;
            this.btnYuzEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYuzEkle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnYuzEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYuzEkle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnYuzEkle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnYuzEkle.Location = new System.Drawing.Point(12, 86);
            this.btnYuzEkle.Name = "btnYuzEkle";
            this.btnYuzEkle.Size = new System.Drawing.Size(140, 34);
            this.btnYuzEkle.TabIndex = 3;
            this.btnYuzEkle.Text = "Bu Yüzü Ekle";
            this.btnYuzEkle.UseVisualStyleBackColor = false;
            this.btnYuzEkle.Click += new System.EventHandler(this.btnYuzEkle_Click);
            // 
            // btnOrnekTopla
            // 
            this.btnOrnekTopla.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrnekTopla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnOrnekTopla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrnekTopla.FlatAppearance.BorderSize = 0;
            this.btnOrnekTopla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrnekTopla.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOrnekTopla.ForeColor = System.Drawing.Color.White;
            this.btnOrnekTopla.Location = new System.Drawing.Point(160, 86);
            this.btnOrnekTopla.Name = "btnOrnekTopla";
            this.btnOrnekTopla.Size = new System.Drawing.Size(144, 34);
            this.btnOrnekTopla.TabIndex = 4;
            this.btnOrnekTopla.Text = "●  10 Örnek Topla";
            this.btnOrnekTopla.UseVisualStyleBackColor = false;
            this.btnOrnekTopla.Click += new System.EventHandler(this.btnOrnekTopla_Click);
            // 
            // pbToplama
            // 
            this.pbToplama.Location = new System.Drawing.Point(12, 128);
            this.pbToplama.Maximum = 10;
            this.pbToplama.Name = "pbToplama";
            this.pbToplama.Size = new System.Drawing.Size(292, 8);
            this.pbToplama.TabIndex = 5;
            // 
            // lblOrnekBilgi
            // 
            this.lblOrnekBilgi.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblOrnekBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblOrnekBilgi.Location = new System.Drawing.Point(12, 140);
            this.lblOrnekBilgi.Name = "lblOrnekBilgi";
            this.lblOrnekBilgi.Size = new System.Drawing.Size(292, 32);
            this.lblOrnekBilgi.TabIndex = 6;
            this.lblOrnekBilgi.Text = "Kişinin adını yazın; yalnızca o kişinin göründüğü karede örnek ekleyin.";
            // 
            // pnlModelKart
            // 
            this.pnlModelKart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlModelKart.BackColor = System.Drawing.Color.White;
            this.pnlModelKart.Controls.Add(this.tbEsik);
            this.pnlModelKart.Controls.Add(this.lblEsik);
            this.pnlModelKart.Controls.Add(this.btnKisiler);
            this.pnlModelKart.Controls.Add(this.btnEgit);
            this.pnlModelKart.Controls.Add(this.lblModelOzeti);
            this.pnlModelKart.Controls.Add(this.lblModelBaslik);
            this.pnlModelKart.Location = new System.Drawing.Point(12, 418);
            this.pnlModelKart.Name = "pnlModelKart";
            this.pnlModelKart.Size = new System.Drawing.Size(316, 188);
            this.pnlModelKart.TabIndex = 2;
            // 
            // lblModelBaslik
            // 
            this.lblModelBaslik.AutoSize = true;
            this.lblModelBaslik.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblModelBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(144)))), ((int)(((byte)(156)))));
            this.lblModelBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblModelBaslik.Name = "lblModelBaslik";
            this.lblModelBaslik.TabIndex = 0;
            this.lblModelBaslik.Text = "TANIMA MODELİ";
            // 
            // lblModelOzeti
            // 
            this.lblModelOzeti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblModelOzeti.Location = new System.Drawing.Point(12, 30);
            this.lblModelOzeti.Name = "lblModelOzeti";
            this.lblModelOzeti.Size = new System.Drawing.Size(292, 36);
            this.lblModelOzeti.TabIndex = 1;
            this.lblModelOzeti.Text = "0 kişi · 0 örnek kayıtlı";
            // 
            // btnEgit
            // 
            this.btnEgit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEgit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnEgit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEgit.FlatAppearance.BorderSize = 0;
            this.btnEgit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEgit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEgit.ForeColor = System.Drawing.Color.White;
            this.btnEgit.Location = new System.Drawing.Point(12, 70);
            this.btnEgit.Name = "btnEgit";
            this.btnEgit.Size = new System.Drawing.Size(140, 34);
            this.btnEgit.TabIndex = 2;
            this.btnEgit.Text = "Modeli Eğit";
            this.btnEgit.UseVisualStyleBackColor = false;
            this.btnEgit.Click += new System.EventHandler(this.btnEgit_Click);
            // 
            // btnKisiler
            // 
            this.btnKisiler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKisiler.BackColor = System.Drawing.Color.White;
            this.btnKisiler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKisiler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnKisiler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKisiler.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnKisiler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnKisiler.Location = new System.Drawing.Point(160, 70);
            this.btnKisiler.Name = "btnKisiler";
            this.btnKisiler.Size = new System.Drawing.Size(144, 34);
            this.btnKisiler.TabIndex = 3;
            this.btnKisiler.Text = "Kişileri Yönet…";
            this.btnKisiler.UseVisualStyleBackColor = false;
            this.btnKisiler.Click += new System.EventHandler(this.btnKisiler_Click);
            // 
            // lblEsik
            // 
            this.lblEsik.AutoSize = true;
            this.lblEsik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEsik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblEsik.Location = new System.Drawing.Point(12, 114);
            this.lblEsik.Name = "lblEsik";
            this.lblEsik.TabIndex = 4;
            this.lblEsik.Text = "Tanıma eşiği: %50";
            // 
            // tbEsik
            // 
            this.tbEsik.LargeChange = 10;
            this.tbEsik.Location = new System.Drawing.Point(6, 134);
            this.tbEsik.Maximum = 90;
            this.tbEsik.Minimum = 30;
            this.tbEsik.Name = "tbEsik";
            this.tbEsik.Size = new System.Drawing.Size(304, 45);
            this.tbEsik.SmallChange = 5;
            this.tbEsik.TabIndex = 5;
            this.tbEsik.TickFrequency = 10;
            this.tbEsik.Value = 50;
            this.tbEsik.ValueChanged += new System.EventHandler(this.tbEsik_ValueChanged);
            // 
            // pnlGoruntu
            // 
            this.pnlGoruntu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(36)))));
            this.pnlGoruntu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGoruntu.Controls.Add(this.lblYerTutucu);
            this.pnlGoruntu.Controls.Add(this.pbGoruntu);
            this.pnlGoruntu.Location = new System.Drawing.Point(0, 120);
            this.pnlGoruntu.Padding = new System.Windows.Forms.Padding(12);
            this.pnlGoruntu.Name = "pnlGoruntu";
            this.pnlGoruntu.Size = new System.Drawing.Size(860, 618);
            this.pnlGoruntu.TabIndex = 3;
            // 
            // lblYerTutucu
            // 
            this.lblYerTutucu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblYerTutucu.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblYerTutucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(155)))), ((int)(((byte)(166)))));
            this.lblYerTutucu.Location = new System.Drawing.Point(12, 12);
            this.lblYerTutucu.Name = "lblYerTutucu";
            this.lblYerTutucu.Size = new System.Drawing.Size(836, 594);
            this.lblYerTutucu.TabIndex = 0;
            this.lblYerTutucu.Text = "Kamerayı başlatın ya da bir görüntü seçin.\n\nAlgılanan yüzler dikdörtgenle işaretlenir:\nyeşil tanındı, kırmızı bilinmiyor, mavi model henüz eğitilmedi.";
            this.lblYerTutucu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbGoruntu
            // 
            this.pbGoruntu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(31)))), ((int)(((byte)(36)))));
            this.pbGoruntu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbGoruntu.Location = new System.Drawing.Point(12, 12);
            this.pbGoruntu.Name = "pbGoruntu";
            this.pbGoruntu.Size = new System.Drawing.Size(836, 594);
            this.pbGoruntu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbGoruntu.TabIndex = 1;
            this.pbGoruntu.TabStop = false;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum,
            this.lblKareBilgisi});
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Location = new System.Drawing.Point(0, 738);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 5;
            // 
            // lblDurum
            // 
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(1135, 17);
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır.";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblKareBilgisi
            // 
            this.lblKareBilgisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblKareBilgisi.Name = "lblKareBilgisi";
            this.lblKareBilgisi.Size = new System.Drawing.Size(50, 17);
            this.lblKareBilgisi.Text = "";
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.pnlGoruntu);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.lblUyari);
            this.Controls.Add(this.pnlAraclar);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yüz Tanıma Laboratuvarı - YMH219";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AnaForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AnaForm_FormClosed);
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.Shown += new System.EventHandler(this.AnaForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbEsik)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAraclar.ResumeLayout(false);
            this.pnlAraclar.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.pnlYuzlerKart.ResumeLayout(false);
            this.pnlYuzlerKart.PerformLayout();
            this.pnlOrnekKart.ResumeLayout(false);
            this.pnlOrnekKart.PerformLayout();
            this.pnlModelKart.ResumeLayout(false);
            this.pnlModelKart.PerformLayout();
            this.pnlGoruntu.ResumeLayout(false);
            this.pnlGoruntu.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblModelDurumu;
        private System.Windows.Forms.Panel pnlAraclar;
        private System.Windows.Forms.Button btnKamera;
        private System.Windows.Forms.ComboBox cmbKamera;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Button btnYuzleriKaydet;
        private System.Windows.Forms.Button btnKayitKlasoru;
        private System.Windows.Forms.CheckBox chkNoktalar;
        private System.Windows.Forms.Label lblUyari;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Panel pnlYuzlerKart;
        private System.Windows.Forms.Label lblYuzlerBaslik;
        private YMH219_FaceRecognition.YuzListesi yuzListesi;
        private System.Windows.Forms.Label lblYuzOzeti;
        private System.Windows.Forms.Panel pnlOrnekKart;
        private System.Windows.Forms.Label lblOrnekBaslik;
        private System.Windows.Forms.Label lblKisi;
        private System.Windows.Forms.ComboBox cmbKisi;
        private System.Windows.Forms.Button btnYuzEkle;
        private System.Windows.Forms.Button btnOrnekTopla;
        private System.Windows.Forms.ProgressBar pbToplama;
        private System.Windows.Forms.Label lblOrnekBilgi;
        private System.Windows.Forms.Panel pnlModelKart;
        private System.Windows.Forms.Label lblModelBaslik;
        private System.Windows.Forms.Label lblModelOzeti;
        private System.Windows.Forms.Button btnEgit;
        private System.Windows.Forms.Button btnKisiler;
        private System.Windows.Forms.Label lblEsik;
        private System.Windows.Forms.TrackBar tbEsik;
        private System.Windows.Forms.Panel pnlGoruntu;
        private System.Windows.Forms.Label lblYerTutucu;
        private System.Windows.Forms.PictureBox pbGoruntu;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.ToolStripStatusLabel lblKareBilgisi;
    }
}
