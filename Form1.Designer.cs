namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlUstBaslik = null!;
        private Label lblUygulamaBaslik = null!;
        private Label lblAltBaslik = null!;
        private Label lblBaglantiRozet = null!;

        private Panel pnlSolAyarlar = null!;
        private Panel pnlSolAyrac = null!;
        private Label lblBolumModel = null!;
        private Label lblSaglayici = null!;
        private ComboBox cmbSaglayici = null!;
        private Label lblUrl = null!;
        private TextBox txtUrl = null!;
        private Label lblModel = null!;
        private ComboBox cmbModel = null!;
        private Button btnModelleriYenile = null!;
        private Label lblApiAnahtari = null!;
        private TextBox txtApiAnahtari = null!;
        private Label lblApiBilgi = null!;
        private Panel pnlCizgi1 = null!;

        private Label lblBolumRol = null!;
        private ComboBox cmbRol = null!;
        private TextBox txtSistemTalimati = null!;
        private Panel pnlCizgi2 = null!;

        private Label lblBolumYonetim = null!;
        private Button btnKaydetJson = null!;
        private Button btnYukleJson = null!;
        private Button btnDisaAktarTxt = null!;
        private Button btnTemizle = null!;

        private Panel pnlAnaAlan = null!;
        private Panel pnlSohbetKart = null!;
        private RichTextBox rtbSohbet = null!;
        private Panel pnlAltBosluk = null!;
        private Panel pnlGirisAlani = null!;
        private Label lblIpucu = null!;
        private TextBox txtMesaj = null!;
        private Button btnGonder = null!;
        private Button btnDurdur = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblDurum = null!;
        private ToolStripStatusLabel lblMesajSayisi = null!;
        private ToolStripStatusLabel lblSure = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlUstBaslik = new Panel();
            lblUygulamaBaslik = new Label();
            lblAltBaslik = new Label();
            lblBaglantiRozet = new Label();

            pnlSolAyarlar = new Panel();
            pnlSolAyrac = new Panel();
            lblBolumModel = new Label();
            lblSaglayici = new Label();
            cmbSaglayici = new ComboBox();
            lblUrl = new Label();
            txtUrl = new TextBox();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelleriYenile = new Button();
            lblApiAnahtari = new Label();
            txtApiAnahtari = new TextBox();
            lblApiBilgi = new Label();
            pnlCizgi1 = new Panel();

            lblBolumRol = new Label();
            cmbRol = new ComboBox();
            txtSistemTalimati = new TextBox();
            pnlCizgi2 = new Panel();

            lblBolumYonetim = new Label();
            btnKaydetJson = new Button();
            btnYukleJson = new Button();
            btnDisaAktarTxt = new Button();
            btnTemizle = new Button();

            pnlAnaAlan = new Panel();
            pnlSohbetKart = new Panel();
            rtbSohbet = new RichTextBox();
            pnlAltBosluk = new Panel();
            pnlGirisAlani = new Panel();
            lblIpucu = new Label();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnDurdur = new Button();

            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblMesajSayisi = new ToolStripStatusLabel();
            lblSure = new ToolStripStatusLabel();

            pnlUstBaslik.SuspendLayout();
            pnlSolAyarlar.SuspendLayout();
            pnlAnaAlan.SuspendLayout();
            pnlSohbetKart.SuspendLayout();
            pnlGirisAlani.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            //
            // pnlUstBaslik
            //
            pnlUstBaslik.BackColor = Color.FromArgb(23, 37, 84);
            pnlUstBaslik.Controls.Add(lblBaglantiRozet);
            pnlUstBaslik.Controls.Add(lblAltBaslik);
            pnlUstBaslik.Controls.Add(lblUygulamaBaslik);
            pnlUstBaslik.Dock = DockStyle.Top;
            pnlUstBaslik.Location = new Point(0, 0);
            pnlUstBaslik.Name = "pnlUstBaslik";
            pnlUstBaslik.Size = new Size(1060, 62);
            pnlUstBaslik.TabIndex = 0;

            lblUygulamaBaslik.AutoSize = true;
            lblUygulamaBaslik.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblUygulamaBaslik.ForeColor = Color.White;
            lblUygulamaBaslik.Location = new Point(18, 9);
            lblUygulamaBaslik.Name = "lblUygulamaBaslik";
            lblUygulamaBaslik.Text = "YMH-219  •  LLM Sohbet Asistanı";

            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 8.5F);
            lblAltBaslik.ForeColor = Color.FromArgb(191, 219, 254);
            lblAltBaslik.Location = new Point(20, 36);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Text = "Windows Forms  |  Ollama (Yerel) & OpenAI-Uyumlu API  |  Bağlam Korumalı Sohbet";

            lblBaglantiRozet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBaglantiRozet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBaglantiRozet.ForeColor = Color.FromArgb(52, 211, 153);
            lblBaglantiRozet.Location = new Point(840, 19);
            lblBaglantiRozet.Name = "lblBaglantiRozet";
            lblBaglantiRozet.Size = new Size(200, 24);
            lblBaglantiRozet.Text = "● Hazır";
            lblBaglantiRozet.TextAlign = ContentAlignment.MiddleRight;

            //
            // pnlSolAyarlar
            //
            pnlSolAyarlar.AutoScroll = true;
            pnlSolAyarlar.BackColor = Color.White;
            pnlSolAyarlar.Controls.Add(pnlSolAyrac);
            pnlSolAyarlar.Controls.Add(lblBolumModel);
            pnlSolAyarlar.Controls.Add(lblSaglayici);
            pnlSolAyarlar.Controls.Add(cmbSaglayici);
            pnlSolAyarlar.Controls.Add(lblUrl);
            pnlSolAyarlar.Controls.Add(txtUrl);
            pnlSolAyarlar.Controls.Add(lblModel);
            pnlSolAyarlar.Controls.Add(cmbModel);
            pnlSolAyarlar.Controls.Add(btnModelleriYenile);
            pnlSolAyarlar.Controls.Add(lblApiAnahtari);
            pnlSolAyarlar.Controls.Add(txtApiAnahtari);
            pnlSolAyarlar.Controls.Add(lblApiBilgi);
            pnlSolAyarlar.Controls.Add(pnlCizgi1);
            pnlSolAyarlar.Controls.Add(lblBolumRol);
            pnlSolAyarlar.Controls.Add(cmbRol);
            pnlSolAyarlar.Controls.Add(txtSistemTalimati);
            pnlSolAyarlar.Controls.Add(pnlCizgi2);
            pnlSolAyarlar.Controls.Add(lblBolumYonetim);
            pnlSolAyarlar.Controls.Add(btnKaydetJson);
            pnlSolAyarlar.Controls.Add(btnYukleJson);
            pnlSolAyarlar.Controls.Add(btnDisaAktarTxt);
            pnlSolAyarlar.Controls.Add(btnTemizle);
            pnlSolAyarlar.Dock = DockStyle.Left;
            pnlSolAyarlar.Location = new Point(0, 62);
            pnlSolAyarlar.Name = "pnlSolAyarlar";
            pnlSolAyarlar.Size = new Size(292, 594);
            pnlSolAyarlar.TabIndex = 1;

            pnlSolAyrac.BackColor = Color.FromArgb(226, 232, 240);
            pnlSolAyrac.Dock = DockStyle.Right;
            pnlSolAyrac.Location = new Point(291, 0);
            pnlSolAyrac.Name = "pnlSolAyrac";
            pnlSolAyrac.Size = new Size(1, 594);

            lblBolumModel.AutoSize = true;
            lblBolumModel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBolumModel.ForeColor = Color.FromArgb(100, 116, 139);
            lblBolumModel.Location = new Point(16, 14);
            lblBolumModel.Name = "lblBolumModel";
            lblBolumModel.Text = "MODEL VE BAĞLANTI";

            lblSaglayici.AutoSize = true;
            lblSaglayici.Location = new Point(16, 36);
            lblSaglayici.Name = "lblSaglayici";
            lblSaglayici.Text = "Sağlayıcı:";

            cmbSaglayici.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaglayici.Location = new Point(16, 56);
            cmbSaglayici.Name = "cmbSaglayici";
            cmbSaglayici.Size = new Size(256, 25);
            cmbSaglayici.SelectedIndexChanged += cmbSaglayici_SelectedIndexChanged;

            lblUrl.AutoSize = true;
            lblUrl.Location = new Point(16, 89);
            lblUrl.Name = "lblUrl";
            lblUrl.Text = "Servis URL:";

            txtUrl.Location = new Point(16, 109);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(256, 25);

            lblModel.AutoSize = true;
            lblModel.Location = new Point(16, 142);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model:";

            cmbModel.Location = new Point(16, 162);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(156, 25);

            btnModelleriYenile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnModelleriYenile.FlatStyle = FlatStyle.Flat;
            btnModelleriYenile.Font = new Font("Segoe UI", 8.2F);
            btnModelleriYenile.Location = new Point(178, 161);
            btnModelleriYenile.Name = "btnModelleriYenile";
            btnModelleriYenile.Size = new Size(94, 27);
            btnModelleriYenile.Text = "Yenile";
            btnModelleriYenile.UseVisualStyleBackColor = true;
            btnModelleriYenile.Click += btnModelleriYenile_Click;

            lblApiAnahtari.AutoSize = true;
            lblApiAnahtari.Location = new Point(16, 196);
            lblApiAnahtari.Name = "lblApiAnahtari";
            lblApiAnahtari.Text = "API Anahtarı (Bulut için):";

            txtApiAnahtari.Location = new Point(16, 216);
            txtApiAnahtari.Name = "txtApiAnahtari";
            txtApiAnahtari.PasswordChar = '•';
            txtApiAnahtari.PlaceholderText = "CHATBOT_API_KEY veya geçici giriş";
            txtApiAnahtari.Size = new Size(256, 25);

            lblApiBilgi.AutoSize = true;
            lblApiBilgi.Font = new Font("Segoe UI", 7.8F, FontStyle.Italic);
            lblApiBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblApiBilgi.Location = new Point(16, 245);
            lblApiBilgi.Name = "lblApiBilgi";
            lblApiBilgi.Text = "Yerel Ollama için API anahtarı gerekmez.";

            pnlCizgi1.BackColor = Color.FromArgb(226, 232, 240);
            pnlCizgi1.Location = new Point(16, 270);
            pnlCizgi1.Name = "pnlCizgi1";
            pnlCizgi1.Size = new Size(256, 1);

            lblBolumRol.AutoSize = true;
            lblBolumRol.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBolumRol.ForeColor = Color.FromArgb(100, 116, 139);
            lblBolumRol.Location = new Point(16, 282);
            lblBolumRol.Name = "lblBolumRol";
            lblBolumRol.Text = "BOT ROLÜ (SİSTEM TALİMATI)";

            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Location = new Point(16, 304);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(256, 25);
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;

            txtSistemTalimati.Font = new Font("Segoe UI", 8.8F);
            txtSistemTalimati.Location = new Point(16, 336);
            txtSistemTalimati.Multiline = true;
            txtSistemTalimati.Name = "txtSistemTalimati";
            txtSistemTalimati.ScrollBars = ScrollBars.Vertical;
            txtSistemTalimati.Size = new Size(256, 86);
            txtSistemTalimati.TextChanged += txtSistemTalimati_TextChanged;

            pnlCizgi2.BackColor = Color.FromArgb(226, 232, 240);
            pnlCizgi2.Location = new Point(16, 434);
            pnlCizgi2.Name = "pnlCizgi2";
            pnlCizgi2.Size = new Size(256, 1);

            lblBolumYonetim.AutoSize = true;
            lblBolumYonetim.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBolumYonetim.ForeColor = Color.FromArgb(100, 116, 139);
            lblBolumYonetim.Location = new Point(16, 446);
            lblBolumYonetim.Name = "lblBolumYonetim";
            lblBolumYonetim.Text = "SOHBET GEÇMİŞİ";

            btnKaydetJson.BackColor = Color.FromArgb(241, 245, 249);
            btnKaydetJson.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnKaydetJson.FlatStyle = FlatStyle.Flat;
            btnKaydetJson.Font = new Font("Segoe UI", 8.8F);
            btnKaydetJson.Location = new Point(16, 468);
            btnKaydetJson.Name = "btnKaydetJson";
            btnKaydetJson.Size = new Size(124, 32);
            btnKaydetJson.Text = "Kaydet (.json)";
            btnKaydetJson.UseVisualStyleBackColor = false;
            btnKaydetJson.Click += btnKaydetJson_Click;

            btnYukleJson.BackColor = Color.FromArgb(241, 245, 249);
            btnYukleJson.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnYukleJson.FlatStyle = FlatStyle.Flat;
            btnYukleJson.Font = new Font("Segoe UI", 8.8F);
            btnYukleJson.Location = new Point(148, 468);
            btnYukleJson.Name = "btnYukleJson";
            btnYukleJson.Size = new Size(124, 32);
            btnYukleJson.Text = "Yükle (.json)";
            btnYukleJson.UseVisualStyleBackColor = false;
            btnYukleJson.Click += btnYukleJson_Click;

            btnDisaAktarTxt.BackColor = Color.FromArgb(241, 245, 249);
            btnDisaAktarTxt.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDisaAktarTxt.FlatStyle = FlatStyle.Flat;
            btnDisaAktarTxt.Font = new Font("Segoe UI", 8.8F);
            btnDisaAktarTxt.Location = new Point(16, 506);
            btnDisaAktarTxt.Name = "btnDisaAktarTxt";
            btnDisaAktarTxt.Size = new Size(256, 32);
            btnDisaAktarTxt.Text = "Metin Olarak Dışa Aktar (.txt)";
            btnDisaAktarTxt.UseVisualStyleBackColor = false;
            btnDisaAktarTxt.Click += btnDisaAktarTxt_Click;

            btnTemizle.BackColor = Color.FromArgb(254, 242, 242);
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.FromArgb(185, 28, 28);
            btnTemizle.Location = new Point(16, 544);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(256, 32);
            btnTemizle.Text = "Sohbeti Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;

            //
            // pnlAnaAlan
            //
            pnlAnaAlan.BackColor = Color.FromArgb(245, 247, 250);
            pnlAnaAlan.Controls.Add(pnlSohbetKart);
            pnlAnaAlan.Controls.Add(pnlAltBosluk);
            pnlAnaAlan.Controls.Add(pnlGirisAlani);
            pnlAnaAlan.Dock = DockStyle.Fill;
            pnlAnaAlan.Location = new Point(292, 62);
            pnlAnaAlan.Name = "pnlAnaAlan";
            pnlAnaAlan.Padding = new Padding(16, 14, 16, 14);
            pnlAnaAlan.Size = new Size(768, 594);
            pnlAnaAlan.TabIndex = 2;

            //
            // pnlSohbetKart
            //
            pnlSohbetKart.BackColor = Color.White;
            pnlSohbetKart.BorderStyle = BorderStyle.FixedSingle;
            pnlSohbetKart.Controls.Add(rtbSohbet);
            pnlSohbetKart.Dock = DockStyle.Fill;
            pnlSohbetKart.Name = "pnlSohbetKart";
            pnlSohbetKart.Padding = new Padding(12, 10, 10, 10);

            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.None;
            rtbSohbet.DetectUrls = true;
            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.Font = new Font("Segoe UI", 10F);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbSohbet.WordWrap = true;

            //
            // pnlAltBosluk
            //
            pnlAltBosluk.Dock = DockStyle.Bottom;
            pnlAltBosluk.Name = "pnlAltBosluk";
            pnlAltBosluk.Size = new Size(736, 10);

            //
            // pnlGirisAlani
            //
            pnlGirisAlani.BackColor = Color.White;
            pnlGirisAlani.BorderStyle = BorderStyle.FixedSingle;
            pnlGirisAlani.Controls.Add(lblIpucu);
            pnlGirisAlani.Controls.Add(txtMesaj);
            pnlGirisAlani.Controls.Add(btnGonder);
            pnlGirisAlani.Controls.Add(btnDurdur);
            pnlGirisAlani.Dock = DockStyle.Bottom;
            pnlGirisAlani.Name = "pnlGirisAlani";
            pnlGirisAlani.Size = new Size(736, 104);

            lblIpucu.AutoSize = true;
            lblIpucu.Font = new Font("Segoe UI", 8F);
            lblIpucu.ForeColor = Color.FromArgb(100, 116, 139);
            lblIpucu.Location = new Point(12, 7);
            lblIpucu.Name = "lblIpucu";
            lblIpucu.Text = "Komutlar: /temizle  •  /kaydet  •  /yardim    |    Enter: Gönder  •  Shift+Enter: Alt satır";

            txtMesaj.AcceptsReturn = true;
            txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.BorderStyle = BorderStyle.FixedSingle;
            txtMesaj.Font = new Font("Segoe UI", 10F);
            txtMesaj.Location = new Point(12, 26);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı buraya yazın...";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(600, 66);
            txtMesaj.KeyDown += txtMesaj_KeyDown;

            btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGonder.BackColor = Color.FromArgb(37, 99, 235);
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(622, 26);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(102, 34);
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            btnGonder.Click += btnGonder_Click;

            btnDurdur.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDurdur.BackColor = Color.FromArgb(241, 245, 249);
            btnDurdur.Enabled = false;
            btnDurdur.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnDurdur.FlatStyle = FlatStyle.Flat;
            btnDurdur.Font = new Font("Segoe UI", 8.8F);
            btnDurdur.ForeColor = Color.FromArgb(71, 85, 105);
            btnDurdur.Location = new Point(622, 64);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(102, 28);
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = false;
            btnDurdur.Click += btnDurdur_Click;

            //
            // statusStrip
            //
            statusStrip.BackColor = Color.White;
            statusStrip.Items.AddRange(new ToolStripItem[]
            {
                lblDurum,
                lblMesajSayisi,
                lblSure
            });
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1060, 24);

            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            lblMesajSayisi.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblMesajSayisi.Name = "lblMesajSayisi";
            lblMesajSayisi.Text = "Mesaj: 0";

            lblSure.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblSure.Name = "lblSure";
            lblSure.Text = "Son Yanıt: -";

            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1060, 680);
            Controls.Add(pnlAnaAlan);
            Controls.Add(pnlSolAyarlar);
            Controls.Add(pnlUstBaslik);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(880, 580);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH-219 | LLM ile Sohbet Botu (Chatbot)";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;

            pnlUstBaslik.ResumeLayout(false);
            pnlUstBaslik.PerformLayout();
            pnlSolAyarlar.ResumeLayout(false);
            pnlSolAyarlar.PerformLayout();
            pnlAnaAlan.ResumeLayout(false);
            pnlSohbetKart.ResumeLayout(false);
            pnlGirisAlani.ResumeLayout(false);
            pnlGirisAlani.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
