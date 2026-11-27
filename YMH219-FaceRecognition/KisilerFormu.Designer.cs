namespace YMH219_FaceRecognition
{
    partial class KisilerFormu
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lvKisiler = new System.Windows.Forms.ListView();
            this.chKisi = new System.Windows.Forms.ColumnHeader();
            this.chOrnek = new System.Windows.Forms.ColumnHeader();
            this.lblOrnekBaslik = new System.Windows.Forms.Label();
            this.flpOrnekler = new System.Windows.Forms.FlowLayoutPanel();
            this.btnKisiyiSil = new System.Windows.Forms.Button();
            this.btnKlasoruAc = new System.Windows.Forms.Button();
            this.lblGizlilik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.lblBaslik.Location = new System.Drawing.Point(14, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kayıtlı kişiler";
            // 
            // lblOzet
            // 
            this.lblOzet.AutoSize = true;
            this.lblOzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(125)))), ((int)(((byte)(139)))));
            this.lblOzet.Location = new System.Drawing.Point(16, 38);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.TabIndex = 1;
            this.lblOzet.Text = "0 kişi · 0 örnek";
            // 
            // lvKisiler
            // 
            this.lvKisiler.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chKisi,
            this.chOrnek});
            this.lvKisiler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lvKisiler.FullRowSelect = true;
            this.lvKisiler.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvKisiler.HideSelection = false;
            this.lvKisiler.Location = new System.Drawing.Point(14, 62);
            this.lvKisiler.MultiSelect = false;
            this.lvKisiler.Name = "lvKisiler";
            this.lvKisiler.Size = new System.Drawing.Size(250, 340);
            this.lvKisiler.TabIndex = 2;
            this.lvKisiler.UseCompatibleStateImageBehavior = false;
            this.lvKisiler.View = System.Windows.Forms.View.Details;
            this.lvKisiler.SelectedIndexChanged += new System.EventHandler(this.lvKisiler_SelectedIndexChanged);
            // 
            // chKisi
            // 
            this.chKisi.Text = "Kişi";
            this.chKisi.Width = 160;
            // 
            // chOrnek
            // 
            this.chOrnek.Text = "Örnek";
            this.chOrnek.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.chOrnek.Width = 70;
            // 
            // lblOrnekBaslik
            // 
            this.lblOrnekBaslik.AutoSize = true;
            this.lblOrnekBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOrnekBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblOrnekBaslik.Location = new System.Drawing.Point(278, 40);
            this.lblOrnekBaslik.Name = "lblOrnekBaslik";
            this.lblOrnekBaslik.TabIndex = 3;
            this.lblOrnekBaslik.Text = "Örnekler";
            // 
            // flpOrnekler
            // 
            this.flpOrnekler.BackColor = System.Drawing.Color.White;
            this.flpOrnekler.AutoScroll = true;
            this.flpOrnekler.Location = new System.Drawing.Point(278, 62);
            this.flpOrnekler.Padding = new System.Windows.Forms.Padding(6);
            this.flpOrnekler.Name = "flpOrnekler";
            this.flpOrnekler.Size = new System.Drawing.Size(428, 340);
            this.flpOrnekler.TabIndex = 4;
            // 
            // btnKisiyiSil
            // 
            this.btnKisiyiSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKisiyiSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnKisiyiSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKisiyiSil.FlatAppearance.BorderSize = 0;
            this.btnKisiyiSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKisiyiSil.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnKisiyiSil.ForeColor = System.Drawing.Color.White;
            this.btnKisiyiSil.Location = new System.Drawing.Point(14, 418);
            this.btnKisiyiSil.Name = "btnKisiyiSil";
            this.btnKisiyiSil.Size = new System.Drawing.Size(120, 36);
            this.btnKisiyiSil.TabIndex = 5;
            this.btnKisiyiSil.Text = "Kişiyi Sil";
            this.btnKisiyiSil.UseVisualStyleBackColor = false;
            this.btnKisiyiSil.Click += new System.EventHandler(this.btnKisiyiSil_Click);
            // 
            // btnKlasoruAc
            // 
            this.btnKlasoruAc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKlasoruAc.BackColor = System.Drawing.Color.White;
            this.btnKlasoruAc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKlasoruAc.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnKlasoruAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKlasoruAc.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnKlasoruAc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(56)))));
            this.btnKlasoruAc.Location = new System.Drawing.Point(142, 418);
            this.btnKlasoruAc.Name = "btnKlasoruAc";
            this.btnKlasoruAc.Size = new System.Drawing.Size(120, 36);
            this.btnKlasoruAc.TabIndex = 6;
            this.btnKlasoruAc.Text = "Klasörü Aç";
            this.btnKlasoruAc.UseVisualStyleBackColor = false;
            this.btnKlasoruAc.Click += new System.EventHandler(this.btnKlasoruAc_Click);
            // 
            // lblGizlilik
            // 
            this.lblGizlilik.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblGizlilik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(110)))), ((int)(((byte)(99)))));
            this.lblGizlilik.Location = new System.Drawing.Point(278, 418);
            this.lblGizlilik.Name = "lblGizlilik";
            this.lblGizlilik.Size = new System.Drawing.Size(300, 36);
            this.lblGizlilik.TabIndex = 7;
            this.lblGizlilik.Text = "Örnekler yalnızca bu bilgisayarda saklanır. Silinen kişi, model yeniden eğitilince modelden de çıkar.";
            this.lblGizlilik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(586, 418);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 36);
            this.btnKapat.TabIndex = 8;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // KisilerFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(720, 470);
            this.Controls.Add(this.lblGizlilik);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnKlasoruAc);
            this.Controls.Add(this.btnKisiyiSil);
            this.Controls.Add(this.flpOrnekler);
            this.Controls.Add(this.lblOrnekBaslik);
            this.Controls.Add(this.lvKisiler);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.lblBaslik);
            this.CancelButton = this.btnKapat;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KisilerFormu";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kişiler ve Örnekler";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.KisilerFormu_FormClosed);
            this.Load += new System.EventHandler(this.KisilerFormu_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.ListView lvKisiler;
        private System.Windows.Forms.ColumnHeader chKisi;
        private System.Windows.Forms.ColumnHeader chOrnek;
        private System.Windows.Forms.Label lblOrnekBaslik;
        private System.Windows.Forms.FlowLayoutPanel flpOrnekler;
        private System.Windows.Forms.Button btnKisiyiSil;
        private System.Windows.Forms.Button btnKlasoruAc;
        private System.Windows.Forms.Label lblGizlilik;
        private System.Windows.Forms.Button btnKapat;
    }
}
