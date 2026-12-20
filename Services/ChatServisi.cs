using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    /// <summary>
    /// LLM API isteklerini, konusma gecmisi (baglam) yonetimini ve hata kontrollerini
    /// tek bir sorumluluk altinda kapsulleyen servis sinifi.
    /// </summary>
    public sealed class ChatServisi : ISohbetServisi
    {
        private readonly HttpClient _httpClient;
        private readonly List<SohbetMesaji> _gecmis = new();
        private SohbetAyarlari _ayarlar = new();
        private bool _disposed;

        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();
        public SohbetAyarlari Ayarlar => _ayarlar.Kopyala();

        public ChatServisi() : this(new HttpClient()) { }

        public ChatServisi(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            // Zaman asimi istek bazinda CancellationTokenSource ile yonetilir.
            _httpClient.Timeout = Timeout.InfiniteTimeSpan;
        }

        public void AyarlariGuncelle(SohbetAyarlari yeniAyarlar)
        {
            ArgumentNullException.ThrowIfNull(yeniAyarlar);
            _ayarlar = yeniAyarlar.Kopyala();
        }

        public async Task<SohbetSonucu> MesajGonderAsync(
            string kullaniciMesaji,
            CancellationToken iptalBelirteci = default)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            {
                throw new ArgumentException("Gönderilecek mesaj boş olamaz.", nameof(kullaniciMesaji));
            }

            TemelUrlDogrula(_ayarlar.TemelUrl);

            if (string.IsNullOrWhiteSpace(_ayarlar.ModelAdi))
            {
                throw new SohbetServisException("Lütfen kullanılacak model adını girin veya seçin.");
            }

            string temizMesaj = kullaniciMesaji.Trim();
            var kullaniciKaydi = new SohbetMesaji("user", temizMesaj);
            _gecmis.Add(kullaniciKaydi);

            var kronometre = Stopwatch.StartNew();

            using var zamanAsimiCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(Math.Clamp(_ayarlar.ZamanAsimiSaniye, 10, 300)));
            using var bagliCts = CancellationTokenSource.CreateLinkedTokenSource(
                iptalBelirteci, zamanAsimiCts.Token);

            try
            {
                string yanitMetni = _ayarlar.Saglayici == SaglayiciTuru.OllamaYerel
                    ? await OllamaIstegiGonderAsync(bagliCts.Token)
                    : await OpenAiUyumluIstekGonderAsync(bagliCts.Token);

                if (string.IsNullOrWhiteSpace(yanitMetni))
                {
                    throw new SohbetServisException("Model boş bir yanıt döndürdü.");
                }

                _gecmis.Add(new SohbetMesaji("assistant", yanitMetni.Trim()));
                kronometre.Stop();

                return new SohbetSonucu
                {
                    YanitMetni = yanitMetni.Trim(),
                    ModelAdi = _ayarlar.ModelAdi.Trim(),
                    SureMs = kronometre.ElapsedMilliseconds,
                    ToplamMesajSayisi = _gecmis.Count
                };
            }
            catch (OperationCanceledException)
            {
                // Hata veya iptal durumunda gonderilemeyen mesaj baglami bozmamak icin geri alinir.
                _gecmis.Remove(kullaniciKaydi);

                if (iptalBelirteci.IsCancellationRequested)
                {
                    throw;
                }

                throw new SohbetServisException(
                    $"İstek {_ayarlar.ZamanAsimiSaniye} saniye içinde yanıt vermedi (zaman aşımı). " +
                    "Model ilk kez yükleniyorsa birkaç saniye bekleyip tekrar deneyin.");
            }
            catch (HttpRequestException ex)
            {
                _gecmis.Remove(kullaniciKaydi);
                string ekBilgi = _ayarlar.Saglayici == SaglayiciTuru.OllamaYerel
                    ? "Yerel Ollama servisinin çalıştığından (terminalde 'ollama serve') ve adresin doğru olduğundan emin olun."
                    : "İnternet bağlantınızı ve API adresini kontrol edin.";

                throw new SohbetServisException(
                    $"Servise ulaşılamadı ({_ayarlar.TemelUrl}). {ekBilgi}", ex);
            }
            catch (JsonException ex)
            {
                _gecmis.Remove(kullaniciKaydi);
                throw new SohbetServisException(
                    "Servisten gelen JSON yanıtı beklenilen biçimde değil.", ex);
            }
            catch
            {
                _gecmis.Remove(kullaniciKaydi);
                throw;
            }
        }

        private List<ApiMesajDto> IstekMesajListesiOlustur()
        {
            var liste = new List<ApiMesajDto>();

            if (!string.IsNullOrWhiteSpace(_ayarlar.SistemTalimati))
            {
                liste.Add(new ApiMesajDto
                {
                    Role = "system",
                    Content = _ayarlar.SistemTalimati.Trim()
                });
            }

            foreach (var mesaj in _gecmis)
            {
                liste.Add(new ApiMesajDto
                {
                    Role = mesaj.Rol,
                    Content = mesaj.Icerik
                });
            }

            return liste;
        }

        private async Task<string> OllamaIstegiGonderAsync(CancellationToken iptal)
        {
            string url = $"{_ayarlar.TemelUrl.Trim().TrimEnd('/')}/api/chat";
            var istekGovdesi = new OllamaSohbetIstegi
            {
                Model = _ayarlar.ModelAdi.Trim(),
                Messages = IstekMesajListesiOlustur(),
                Stream = false,
                Options = new OllamaSeceneklerDto { Temperature = _ayarlar.Sicaklik }
            };

            string jsonGirdi = JsonSerializer.Serialize(istekGovdesi, JsonAyarlari);
            using var icerik = new StringContent(jsonGirdi, Encoding.UTF8, "application/json");
            using var istek = new HttpRequestMessage(HttpMethod.Post, url) { Content = icerik };
            using var cevap = await _httpClient.SendAsync(istek, iptal);
            string yanitGovdesi = await cevap.Content.ReadAsStringAsync(iptal);

            if (!cevap.IsSuccessStatusCode)
            {
                if (cevap.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new SohbetServisException(
                        $"'{_ayarlar.ModelAdi}' modeli Ollama üzerinde bulunamadı. " +
                        $"İndirmek için terminalde 'ollama pull {_ayarlar.ModelAdi}' komutunu çalıştırın.");
                }

                string detay = HataMetniCikar(yanitGovdesi);
                throw new SohbetServisException(
                    $"Ollama servisi hata döndürdü (HTTP {(int)cevap.StatusCode}): {detay}");
            }

            var cozumlenen = JsonSerializer.Deserialize<OllamaSohbetYaniti>(yanitGovdesi, JsonAyarlari);
            if (!string.IsNullOrWhiteSpace(cozumlenen?.Error))
            {
                throw new SohbetServisException($"Ollama hatası: {cozumlenen.Error}");
            }

            return cozumlenen?.Message?.Content ?? string.Empty;
        }

        private async Task<string> OpenAiUyumluIstekGonderAsync(CancellationToken iptal)
        {
            string? apiAnahtari = _ayarlar.EtkiliApiAnahtariGetir();
            if (string.IsNullOrWhiteSpace(apiAnahtari))
            {
                throw new SohbetServisException(
                    "Bulut API anahtarı bulunamadı. Sol paneldeki API Anahtarı kutusuna girebilir " +
                    "veya 'CHATBOT_API_KEY' ortam değişkenini tanımlayabilirsiniz (anahtar repoya yüklenmemelidir).");
            }

            string temel = _ayarlar.TemelUrl.Trim().TrimEnd('/');
            string url = temel.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase)
                ? temel
                : temel.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
                    ? $"{temel}/chat/completions"
                    : $"{temel}/v1/chat/completions";

            var istekGovdesi = new OpenAiSohbetIstegi
            {
                Model = _ayarlar.ModelAdi.Trim(),
                Messages = IstekMesajListesiOlustur(),
                Temperature = _ayarlar.Sicaklik
            };

            string jsonGirdi = JsonSerializer.Serialize(istekGovdesi, JsonAyarlari);
            using var icerik = new StringContent(jsonGirdi, Encoding.UTF8, "application/json");
            using var istek = new HttpRequestMessage(HttpMethod.Post, url) { Content = icerik };
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiAnahtari);

            using var cevap = await _httpClient.SendAsync(istek, iptal);
            string yanitGovdesi = await cevap.Content.ReadAsStringAsync(iptal);

            if (!cevap.IsSuccessStatusCode)
            {
                if (cevap.StatusCode == HttpStatusCode.Unauthorized)
                {
                    throw new SohbetServisException(
                        "API anahtarı geçersiz veya yetkisiz (HTTP 401). Lütfen anahtarınızı kontrol edin.");
                }

                string detay = HataMetniCikar(yanitGovdesi);
                throw new SohbetServisException(
                    $"Bulut API hata döndürdü (HTTP {(int)cevap.StatusCode}): {detay}");
            }

            var cozumlenen = JsonSerializer.Deserialize<OpenAiSohbetYaniti>(yanitGovdesi, JsonAyarlari);
            if (!string.IsNullOrWhiteSpace(cozumlenen?.Error?.Message))
            {
                throw new SohbetServisException($"API hatası: {cozumlenen.Error.Message}");
            }

            return cozumlenen?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;
        }

        public async Task<IReadOnlyList<string>> YerelModelleriGetirAsync(
            CancellationToken iptalBelirteci = default)
        {
            TemelUrlDogrula(_ayarlar.TemelUrl);
            string url = $"{_ayarlar.TemelUrl.Trim().TrimEnd('/')}/api/tags";

            using var zamanAsimiCts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
            using var bagliCts = CancellationTokenSource.CreateLinkedTokenSource(
                iptalBelirteci, zamanAsimiCts.Token);

            try
            {
                using var cevap = await _httpClient.GetAsync(url, bagliCts.Token);
                if (!cevap.IsSuccessStatusCode)
                {
                    throw new SohbetServisException(
                        $"Model listesi alınamadı (HTTP {(int)cevap.StatusCode}).");
                }

                string govde = await cevap.Content.ReadAsStringAsync(bagliCts.Token);
                var etiketler = JsonSerializer.Deserialize<OllamaEtiketlerYaniti>(govde, JsonAyarlari);
                return etiketler?.Models?
                    .Select(m => m.Name)
                    .Where(ad => !string.IsNullOrWhiteSpace(ad))
                    .Cast<string>()
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList() ?? new List<string>();
            }
            catch (OperationCanceledException ex) when (!iptalBelirteci.IsCancellationRequested)
            {
                throw new SohbetServisException("Ollama model listesi zaman aşımına uğradı.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new SohbetServisException(
                    $"Ollama servisine ({_ayarlar.TemelUrl}) ulaşılamadı. 'ollama serve' komutunun çalıştığından emin olun.", ex);
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public void GecmisiDosyayaKaydet(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Geçerli bir dosya yolu belirtin.", nameof(dosyaYolu));
            }

            // API anahtari bilerek arsiv nesnesine dahil edilmez.
            var arsiv = new SohbetArsivi
            {
                KayitTarihi = DateTime.Now,
                Saglayici = _ayarlar.Saglayici,
                TemelUrl = _ayarlar.TemelUrl,
                ModelAdi = _ayarlar.ModelAdi,
                SistemTalimati = _ayarlar.SistemTalimati,
                Mesajlar = new List<SohbetMesaji>(_gecmis)
            };

            string json = JsonSerializer.Serialize(arsiv, JsonAyarlari);
            File.WriteAllText(dosyaYolu, json, new UTF8Encoding(false));
        }

        public void GecmisiMetinOlarakDisaAktar(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Geçerli bir dosya yolu belirtin.", nameof(dosyaYolu));
            }

            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("YMH-219 LLM Sohbet Botu - Konusma Kaydi");
            sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine($"Saglayici: {_ayarlar.Saglayici}");
            sb.AppendLine($"Model: {_ayarlar.ModelAdi}");
            sb.AppendLine("========================================");
            sb.AppendLine();

            if (!string.IsNullOrWhiteSpace(_ayarlar.SistemTalimati))
            {
                sb.AppendLine($"[Sistem Talimati]: {_ayarlar.SistemTalimati}");
                sb.AppendLine();
            }

            foreach (var mesaj in _gecmis)
            {
                sb.AppendLine($"[{mesaj.Zaman:HH:mm:ss}] {mesaj.GorunenRol}:");
                sb.AppendLine(mesaj.Icerik);
                sb.AppendLine();
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), new UTF8Encoding(true));
        }

        public SohbetArsivi GecmisiDosyadanYukle(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException("Seçilen sohbet dosyası bulunamadı.", dosyaYolu);
            }

            string json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
            var arsiv = JsonSerializer.Deserialize<SohbetArsivi>(json, JsonAyarlari)
                        ?? throw new SohbetServisException("Sohbet dosyası çözümlenemedi.");

            _gecmis.Clear();
            if (arsiv.Mesajlar != null)
            {
                foreach (var mesaj in arsiv.Mesajlar)
                {
                    if (!string.IsNullOrWhiteSpace(mesaj.Icerik) &&
                        (mesaj.Rol == "user" || mesaj.Rol == "assistant" || mesaj.Rol == "system"))
                    {
                        _gecmis.Add(mesaj);
                    }
                }
            }

            _ayarlar.Saglayici = arsiv.Saglayici;
            if (!string.IsNullOrWhiteSpace(arsiv.TemelUrl))
            {
                _ayarlar.TemelUrl = arsiv.TemelUrl;
            }
            if (!string.IsNullOrWhiteSpace(arsiv.ModelAdi))
            {
                _ayarlar.ModelAdi = arsiv.ModelAdi;
            }
            _ayarlar.SistemTalimati = arsiv.SistemTalimati ?? string.Empty;

            return arsiv;
        }

        private static void TemelUrlDogrula(string? url)
        {
            if (string.IsNullOrWhiteSpace(url) ||
                !Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new SohbetServisException(
                    "Geçersiz servis adresi. Adres 'http://' veya 'https://' ile başlamalıdır.");
            }
        }

        private static string HataMetniCikar(string govde)
        {
            if (string.IsNullOrWhiteSpace(govde))
            {
                return "Ek ayrıntı döndürülmedi.";
            }

            try
            {
                var hataObj = JsonSerializer.Deserialize<OpenAiHataYaniti>(govde, JsonAyarlari);
                if (!string.IsNullOrWhiteSpace(hataObj?.Error?.Message))
                {
                    return hataObj.Error.Message;
                }
            }
            catch
            {
                // JSON disi metin govdesi kisaltilip dondurulur.
            }

            return govde.Length > 240 ? govde[..240] + "..." : govde;
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
        }
    }
}
