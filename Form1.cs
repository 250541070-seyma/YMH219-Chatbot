using YMH219_Chatbot.Models;
using YMH219_Chatbot.Services;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ISohbetServisi _chatServisi = new ChatServisi();
        private CancellationTokenSource? _aktifIptalCts;
        private bool _arayuzYukleniyor;

        private readonly Font _fontRol = new("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font _fontIcerik = new("Segoe UI", 10F, FontStyle.Regular);
        private readonly Font _fontSistem = new("Segoe UI", 9F, FontStyle.Italic);

        private static readonly Color RenkKullanici = Color.FromArgb(30, 64, 175);
        private static readonly Color RenkAsistan = Color.FromArgb(15, 118, 110);
        private static readonly Color RenkSistem = Color.FromArgb(71, 85, 105);
        private static readonly Color RenkHata = Color.FromArgb(185, 28, 28);
        private static readonly Color RenkRozetHazir = Color.FromArgb(52, 211, 153);
        private static readonly Color RenkRozetMesgul = Color.FromArgb(251, 191, 36);
        private static readonly Color RenkRozetHata = Color.FromArgb(248, 113, 113);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            _arayuzYukleniyor = true;

            cmbSaglayici.Items.AddRange(new object[]
            {
                "Ollama (Yerel - Ücretsiz)",
                "OpenAI-Uyumlu API (Bulut)"
            });
            cmbSaglayici.SelectedIndex = 0;

            cmbModel.Items.AddRange(new object[]
            {
                "llama3.2",
                "qwen2.5",
                "gemma2",
                "mistral",
                "gpt-4o-mini",
                "llama-3.3-70b-versatile"
            });
            cmbModel.Text = "llama3.2";

            foreach (var rol in SohbetAyarlari.HazirRoller)
            {
                cmbRol.Items.Add(rol.Ad);
            }
            cmbRol.Items.Add("Özel Talimat");
            cmbRol.SelectedIndex = 0;

            txtSistemTalimati.Text = SohbetAyarlari.HazirRoller[0].Talimat;
            txtUrl.Text = "http://localhost:11434";

            _arayuzYukleniyor = false;

            SaglayiciArayuzunuGuncelle();
            AyarlariServiseAktar();
            KarsilamaMesajiGoster();
            DurumGuncelle("Hazır. Mesaj yazıp Enter'a basabilirsiniz.", RenkRozetHazir, "● Hazır");
        }

        private void KarsilamaMesajiGoster()
        {
            rtbSohbet.Clear();
            SistemMesajiEkle(
                "YMH-219 LLM Sohbet Asistanına hoş geldiniz.\n" +
                "• Varsayılan mod: Yerel Ollama (http://localhost:11434, model: llama3.2).\n" +
                "• Bulut API kullanmak için sol panelden 'OpenAI-Uyumlu API' seçip anahtarınızı geçici olarak girebilir veya CHATBOT_API_KEY ortam değişkenini kullanabilirsiniz.\n" +
                "• Konuşma geçmişi oturum boyunca korunur. Hızlı komutlar: /temizle, /kaydet, /yardim");
            SayacGuncelle();
        }

        private void AyarlariServiseAktar()
        {
            var saglayici = cmbSaglayici.SelectedIndex == 0
                ? SaglayiciTuru.OllamaYerel
                : SaglayiciTuru.OpenAiUyumluBulut;

            _chatServisi.AyarlariGuncelle(new SohbetAyarlari
            {
                Saglayici = saglayici,
                TemelUrl = txtUrl.Text.Trim(),
                ModelAdi = cmbModel.Text.Trim(),
                SistemTalimati = txtSistemTalimati.Text.Trim(),
                ApiAnahtari = string.IsNullOrWhiteSpace(txtApiAnahtari.Text)
                    ? null
                    : txtApiAnahtari.Text.Trim(),
                Sicaklik = 0.7,
                ZamanAsimiSaniye = 90
            });
        }

        private void SaglayiciArayuzunuGuncelle()
        {
            bool yerelMi = cmbSaglayici.SelectedIndex == 0;
            btnModelleriYenile.Enabled = yerelMi;
            txtApiAnahtari.Enabled = !yerelMi;
            lblApiBilgi.Text = yerelMi
                ? "Yerel Ollama için API anahtarı gerekmez."
                : "Anahtar dosyaya/GitHub'a asla kaydedilmez.";

            if (!_arayuzYukleniyor)
            {
                if (yerelMi)
                {
                    txtUrl.Text = "http://localhost:11434";
                    if (cmbModel.Text == "gpt-4o-mini" || cmbModel.Text == "llama-3.3-70b-versatile")
                    {
                        cmbModel.Text = "llama3.2";
                    }
                }
                else
                {
                    if (txtUrl.Text.Contains("localhost:11434", StringComparison.OrdinalIgnoreCase))
                    {
                        txtUrl.Text = "https://api.openai.com/v1";
                    }
                    if (cmbModel.Text == "llama3.2")
                    {
                        cmbModel.Text = "gpt-4o-mini";
                    }
                }
            }
        }

        private void cmbSaglayici_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SaglayiciArayuzunuGuncelle();
            if (!_arayuzYukleniyor)
            {
                AyarlariServiseAktar();
                string ad = cmbSaglayici.SelectedIndex == 0 ? "Ollama (Yerel)" : "OpenAI-Uyumlu API (Bulut)";
                SistemMesajiEkle($"Sağlayıcı değiştirildi: {ad} ({txtUrl.Text})");
            }
        }

        private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;

            int secim = cmbRol.SelectedIndex;
            if (secim >= 0 && secim < SohbetAyarlari.HazirRoller.Count)
            {
                _arayuzYukleniyor = true;
                txtSistemTalimati.Text = SohbetAyarlari.HazirRoller[secim].Talimat;
                _arayuzYukleniyor = false;
                AyarlariServiseAktar();
            }
        }

        private void txtSistemTalimati_TextChanged(object? sender, EventArgs e)
        {
            if (_arayuzYukleniyor) return;

            int ozelIndeks = cmbRol.Items.Count - 1;
            if (ozelIndeks >= 0 && cmbRol.SelectedIndex != ozelIndeks)
            {
                _arayuzYukleniyor = true;
                cmbRol.SelectedIndex = ozelIndeks;
                _arayuzYukleniyor = false;
            }
        }

        private void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                if (btnGonder.Enabled)
                {
                    btnGonder.PerformClick();
                }
            }
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string girdi = txtMesaj.Text.Trim();
            if (string.IsNullOrWhiteSpace(girdi))
            {
                return;
            }

            if (KomutIsle(girdi))
            {
                txtMesaj.Clear();
                txtMesaj.Focus();
                return;
            }

            AyarlariServiseAktar();
            txtMesaj.Clear();
            MesajBalonuEkle("Sen", girdi, RenkKullanici, DateTime.Now);

            _aktifIptalCts?.Dispose();
            _aktifIptalCts = new CancellationTokenSource();
            MesgulDurumuAyarla(true);
            DurumGuncelle($"Yanıt bekleniyor ({cmbModel.Text})...", RenkRozetMesgul, "● Yanıt bekleniyor...");

            try
            {
                SohbetSonucu sonuc = await _chatServisi.MesajGonderAsync(girdi, _aktifIptalCts.Token);
                if (IsDisposed || Disposing) return;

                MesajBalonuEkle($"Asistan ({sonuc.ModelAdi})", sonuc.YanitMetni, RenkAsistan, DateTime.Now);
                lblSure.Text = $"Son Yanıt: {sonuc.SureMs / 1000.0:F2} sn";
                DurumGuncelle("Yanıt başarıyla alındı.", RenkRozetHazir, "● Hazır");
            }
            catch (OperationCanceledException)
            {
                if (IsDisposed || Disposing) return;
                SistemMesajiEkle("İstek kullanıcı tarafından durduruldu.");
                DurumGuncelle("İstek iptal edildi.", RenkRozetHazir, "● Hazır");
            }
            catch (Exception ex) when (ex is SohbetServisException || ex is ArgumentException)
            {
                if (IsDisposed || Disposing) return;
                HataMesajiEkle(ex.Message);
                DurumGuncelle("Bağlantı veya servis hatası.", RenkRozetHata, "● Bağlantı hatası");
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                HataMesajiEkle($"Beklenmeyen hata: {ex.Message}");
                DurumGuncelle("Beklenmeyen hata oluştu.", RenkRozetHata, "● Hata");
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    MesgulDurumuAyarla(false);
                    SayacGuncelle();
                    txtMesaj.Focus();
                }
            }
        }

        private bool KomutIsle(string girdi)
        {
            if (!girdi.StartsWith('/'))
            {
                return false;
            }

            string komut = girdi.Split(' ')[0].ToLowerInvariant();
            switch (komut)
            {
                case "/temizle":
                case "/clear":
                    GecmisiTemizleAkisi(onaySor: false);
                    return true;

                case "/kaydet":
                case "/save":
                    SohbetiJsonKaydet();
                    return true;

                case "/yardim":
                case "/help":
                    SistemMesajiEkle(
                        "Kullanılabilir komutlar:\n" +
                        "• /temizle (veya /clear) : Konuşma geçmişini ve bağlamı temizler.\n" +
                        "• /kaydet (veya /save)   : Sohbeti JSON olarak dosyaya kaydeder.\n" +
                        "• /yardim (veya /help)   : Bu yardım bilgisini gösterir.");
                    return true;

                default:
                    return false;
            }
        }

        private void btnDurdur_Click(object? sender, EventArgs e)
        {
            _aktifIptalCts?.Cancel();
            btnDurdur.Enabled = false;
        }

        private async void btnModelleriYenile_Click(object? sender, EventArgs e)
        {
            AyarlariServiseAktar();
            btnModelleriYenile.Enabled = false;
            btnModelleriYenile.Text = "Alınıyor...";
            DurumGuncelle("Ollama model listesi alınıyor...", RenkRozetMesgul, "● Sorgulanıyor...");

            try
            {
                var modeller = await _chatServisi.YerelModelleriGetirAsync();
                if (IsDisposed || Disposing) return;

                if (modeller.Count == 0)
                {
                    SistemMesajiEkle(
                        "Ollama çalışıyor ancak henüz indirilmiş model bulunmuyor. " +
                        "Örnek: terminalde 'ollama pull llama3.2' çalıştırabilirsiniz.");
                }
                else
                {
                    string onceki = cmbModel.Text;
                    cmbModel.Items.Clear();
                    foreach (string model in modeller)
                    {
                        cmbModel.Items.Add(model);
                    }
                    cmbModel.Text = modeller.Contains(onceki) ? onceki : modeller[0];
                    SistemMesajiEkle($"{modeller.Count} yerel Ollama modeli listelendi.");
                }
                DurumGuncelle("Model listesi güncellendi.", RenkRozetHazir, "● Hazır");
            }
            catch (SohbetServisException ex)
            {
                if (IsDisposed || Disposing) return;
                HataMesajiEkle(ex.Message);
                DurumGuncelle("Model listesi alınamadı.", RenkRozetHata, "● Bağlantı hatası");
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    btnModelleriYenile.Enabled = cmbSaglayici.SelectedIndex == 0;
                    btnModelleriYenile.Text = "Yenile";
                }
            }
        }

        private void btnKaydetJson_Click(object? sender, EventArgs e) => SohbetiJsonKaydet();

        private void SohbetiJsonKaydet()
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek bir sohbet mesajı bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AyarlariServiseAktar();
            using var sfd = new SaveFileDialog
            {
                Filter = "JSON Sohbet Arşivi (*.json)|*.json",
                FileName = $"YMH219_Sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiDosyayaKaydet(sfd.FileName);
                    SistemMesajiEkle($"Sohbet JSON olarak kaydedildi: {Path.GetFileName(sfd.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Kayıt Hatası",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnYukleJson_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "JSON Sohbet Arşivi (*.json)|*.json"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                SohbetArsivi arsiv = _chatServisi.GecmisiDosyadanYukle(ofd.FileName);

                _arayuzYukleniyor = true;
                cmbSaglayici.SelectedIndex = arsiv.Saglayici == SaglayiciTuru.OllamaYerel ? 0 : 1;
                txtUrl.Text = !string.IsNullOrWhiteSpace(arsiv.TemelUrl)
                    ? arsiv.TemelUrl
                    : arsiv.Saglayici == SaglayiciTuru.OllamaYerel
                        ? "http://localhost:11434"
                        : "https://api.openai.com/v1";
                cmbModel.Text = arsiv.ModelAdi;
                txtSistemTalimati.Text = arsiv.SistemTalimati;

                int eslesenRol = -1;
                for (int i = 0; i < SohbetAyarlari.HazirRoller.Count; i++)
                {
                    if (string.Equals(SohbetAyarlari.HazirRoller[i].Talimat, arsiv.SistemTalimati, StringComparison.Ordinal))
                    {
                        eslesenRol = i;
                        break;
                    }
                }
                cmbRol.SelectedIndex = eslesenRol >= 0 ? eslesenRol : cmbRol.Items.Count - 1;
                _arayuzYukleniyor = false;

                SaglayiciArayuzunuGuncelle();
                AyarlariServiseAktar();

                rtbSohbet.Clear();
                SistemMesajiEkle($"'{Path.GetFileName(ofd.FileName)}' dosyasından {_chatServisi.Gecmis.Count} mesaj yüklendi.");
                foreach (var mesaj in _chatServisi.Gecmis)
                {
                    Color renk = mesaj.Rol switch
                    {
                        "user" => RenkKullanici,
                        "assistant" => RenkAsistan,
                        _ => RenkSistem
                    };
                    MesajBalonuEkle(mesaj.GorunenRol, mesaj.Icerik, renk, mesaj.Zaman);
                }
                SayacGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sohbet dosyası yüklenemedi:\n{ex.Message}", "Okuma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisaAktarTxt_Click(object? sender, EventArgs e)
        {
            if (_chatServisi.Gecmis.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak bir sohbet mesajı bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AyarlariServiseAktar();
            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"YMH219_Sohbet_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _chatServisi.GecmisiMetinOlarakDisaAktar(sfd.FileName);
                    SistemMesajiEkle($"Konuşma metin dosyasına aktarıldı: {Path.GetFileName(sfd.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Dışa aktarma başarısız:\n{ex.Message}", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e) => GecmisiTemizleAkisi(onaySor: true);

        private void GecmisiTemizleAkisi(bool onaySor)
        {
            if (onaySor && _chatServisi.Gecmis.Count > 0)
            {
                DialogResult onay = MessageBox.Show(
                    "Tüm konuşma geçmişi ve bağlam temizlensin mi?",
                    "Sohbeti Temizle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (onay != DialogResult.Yes) return;
            }

            _chatServisi.GecmisiTemizle();
            rtbSohbet.Clear();
            SistemMesajiEkle("Konuşma geçmişi temizlendi. Yeni bir sohbet başlatabilirsiniz.");
            lblSure.Text = "Son Yanıt: -";
            SayacGuncelle();
            DurumGuncelle("Hazır.", RenkRozetHazir, "● Hazır");
        }

        private void MesgulDurumuAyarla(bool mesgul)
        {
            btnGonder.Enabled = !mesgul;
            btnDurdur.Enabled = mesgul;
            btnYukleJson.Enabled = !mesgul;
            btnTemizle.Enabled = !mesgul;
            Cursor = mesgul ? Cursors.WaitCursor : Cursors.Default;
        }

        private void MesajBalonuEkle(string baslik, string icerik, Color baslikRenk, DateTime zaman)
        {
            MetinEkle($"{baslik}  •  {zaman:HH:mm:ss}\n", _fontRol, baslikRenk);
            MetinEkle($"{icerik}\n\n", _fontIcerik, Color.FromArgb(15, 23, 42));
            rtbSohbet.ScrollToCaret();
        }

        private void SistemMesajiEkle(string icerik)
        {
            MetinEkle($"[Sistem] {icerik}\n\n", _fontSistem, RenkSistem);
            rtbSohbet.ScrollToCaret();
        }

        private void HataMesajiEkle(string icerik)
        {
            MetinEkle($"[Hata] {icerik}\n\n", _fontRol, RenkHata);
            rtbSohbet.ScrollToCaret();
        }

        private void MetinEkle(string metin, Font font, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionFont = font;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.AppendText(metin);
            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
        }

        private void DurumGuncelle(string durumMetni, Color rozetRenk, string rozetMetni)
        {
            lblDurum.Text = durumMetni;
            lblBaglantiRozet.ForeColor = rozetRenk;
            lblBaglantiRozet.Text = rozetMetni;
        }

        private void SayacGuncelle()
        {
            lblMesajSayisi.Text = $"Mesaj: {_chatServisi.Gecmis.Count}";
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _aktifIptalCts?.Cancel();
            _aktifIptalCts?.Dispose();
            _chatServisi.Dispose();
            _fontRol.Dispose();
            _fontIcerik.Dispose();
            _fontSistem.Dispose();
        }
    }
}
