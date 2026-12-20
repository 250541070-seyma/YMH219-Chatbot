# YMH219-Chatbot — LLM ile Sohbet Botu

![Build WinForms](https://github.com/250541070-seyma/YMH219-Chatbot/actions/workflows/build.yml/badge.svg)

Fırat Üniversitesi **Nesne Tabanlı Programlama (YMH-219)** dersi ek uygulama ödevi (`EkOdev9_Chatbot_Foyu.pdf`) kapsamında geliştirilen, **C# / .NET 8 Windows Forms** tabanlı ve **çok turlu bağlam korumalı** büyük dil modeli (LLM) sohbet uygulamasıdır.

## Öğrenci Bilgileri

- **Ad Soyad:** Şeyma Nur Katar
- **Öğrenci No:** 250541070
- **Bölüm / Ders:** Yazılım Mühendisliği (2. Sınıf) — Nesne Tabanlı Programlama (YMH-219)
- **GitHub:** [@250541070-seyma](https://github.com/250541070-seyma)

## Kullanılan Teknoloji ve NuGet Paketleri

- **Dil & Platform:** C# 12 · .NET 8 (`net8.0-windows`) · Windows Forms
- **İstek & Asenkron Programlama:** `System.Net.Http.HttpClient` (`POST` / `GET`), `async` / `await`, `CancellationToken`
- **JSON İşlemleri:** `System.Text.Json`
- **Ek NuGet Paketi:** **Gerekmez.** Proje yalnızca .NET yerleşik kütüphanelerini kullanır.
- **macOS Derleme Uyumluluğu:** `.csproj` içindeki `<EnableWindowsTargeting>true</EnableWindowsTargeting>` sayesinde macOS ortamında da `dotnet build` ile söz dizimi/derleme kontrolü yapılabilir (arayüz çalıştırma ve ekran görüntüleri Windows ortamında alınır).
- **Model / API Tercihi:** Varsayılan olarak **yerel Ollama** (`http://localhost:11434`, model: `llama3.2` — ücretsiz ve API anahtarsız) tercih edilmiştir. İstenirse arayüzden **OpenAI-uyumlu bulut API** (ör. OpenAI, Groq, OpenRouter veya LM Studio) seçilebilir.

## Mimari ve Nesne Tabanlı Tasarım

Sohbet mantığı, HTTP iletişimi ve bağlam yönetimi arayüz katmanından tamamen ayrılmış ve `ISohbetServisi` arayüzünü uygulayan **`ChatServisi`** sınıfında kapsüllenmiştir:

```text
YMH219-Chatbot/
├── Models/
│   ├── ApiDto.cs                 # Ollama ve OpenAI-uyumlu JSON istek/yanıt DTO sınıfları
│   ├── SohbetAyarlari.cs         # Sağlayıcı, URL, model, rol ve çalışma zamanı anahtar yönetimi
│   ├── SohbetMesaji.cs           # Rol, içerik ve zaman damgalı mesaj modeli
│   └── SohbetSonucu.cs           # Yanıt özeti ve JSON arşiv modeli
├── Services/
│   ├── ISohbetServisi.cs         # Sohbet servis sözleşmesi (arayüz)
│   ├── ChatServisi.cs            # HttpClient, bağlam listesi, dosya kayıt/okuma, hata yönetimi
│   └── SohbetServisException.cs  # Anlaşılır Türkçe servis hatası istisnası
├── Form1.cs                      # Kullanıcı etkileşimi ve asenkron UI akışı
├── Form1.Designer.cs             # Windows Forms yerleşimi
├── Program.cs                    # Uygulama giriş noktası ve genel arayüz hata yakalayıcı
├── YMH219-Chatbot.sln            # Visual Studio çözüm dosyası
├── YMH219-Chatbot.csproj         # .NET 8 Windows Forms proje dosyası
├── .github/workflows/build.yml   # Windows üzerinde otomatik dotnet build doğrulaması
├── docs/                         # Uygulama ekran görüntüleri
└── .gitignore                    # bin/, obj/, .vs/, .env ve gizli anahtar dışlamaları
```

```mermaid
sequenceDiagram
    participant K as Kullanıcı (Form1)
    participant S as ChatServisi
    participant L as LLM Servisi (Ollama / Bulut API)

    K->>S: MesajGonderAsync(mesaj, ct)
    S->>S: Mesajı _gecmis listesine ekle (+ system talimatı)
    S->>L: POST JSON (HttpClient, async/await)
    alt Başarılı yanıt
        L-->>S: JSON asistan cevabı
        S->>S: Yanıtı _gecmis listesine ekle
        S-->>K: SohbetSonucu (yanıt, model, süre)
    else Ağ / zaman aşımı / HTTP hatası
        L-->>S: Hata veya iptal
        S->>S: Gönderilemeyen mesajı geri al (rollback)
        S-->>K: SohbetServisException (açık Türkçe mesaj)
    end
```

## Uygulamanın Temel Özellikleri

| Özellik | Durum | Açıklama |
| :--- | :---: | :--- |
| Mesaj gönderme / yanıt alma | ✅ | `Enter` ile gönderme, `Shift+Enter` ile alt satır; `Durdur` ile iptal |
| Çok turlu bağlam yönetimi | ✅ | `List<SohbetMesaji>` ile tüm konuşma geçmişi API isteğine eklenir |
| Servis sınıfı kapsüllemesi | ✅ | `ISohbetServisi` + `ChatServisi` + hata durumunda geçmiş geri alma |
| Yerel Ollama + Bulut API desteği | ✅ | Varsayılan ücretsiz Ollama; opsiyonel OpenAI-uyumlu bulut uç noktası |
| Hata yönetimi | ✅ | Bağlantı reddi, eksik model (404), geçersiz anahtar (401), zaman aşımı ve JSON hatası |
| Sistem talimatı / bot rolü *(İsteğe bağlı)* | ✅ | 4 hazır rol (YMH-219 Asistanı, C# İnceleyici, Genel, İngilizce) + serbest düzenleme |
| Geçmiş kaydetme / okuma *(İsteğe bağlı)* | ✅ | `.json` olarak kaydet/geri yükle (URL, model ve bağlam dahil) ve `.txt` olarak dışa aktar |
| Model seçimi *(İsteğe bağlı)* | ✅ | Düzenlenebilir model kutusu + Ollama `/api/tags` canlı **Yenile** butonu |
| Geçmiş temizleme komutu *(İsteğe bağlı)* | ✅ | **Sohbeti Temizle** butonu + sohbet içi `/temizle`, `/kaydet`, `/yardim` komutları |

## Kurulum ve Çalıştırma Adımları

### 1. Yerel Ollama ile Çalıştırma (Önerilen — Ücretsiz)

1. [Ollama](https://ollama.com/download) uygulamasını kurun.
2. Terminalde (PowerShell / Komut İstemi) modeli indirin:
   ```bash
   ollama pull llama3.2
   ```
3. Ollama servisinin çalıştığından emin olun (gerekirse `ollama serve`).
4. `YMH219-Chatbot.sln` dosyasını **Visual Studio** (Windows) ile açıp **`F5`** tuşuna basın.

### 2. Opsiyonel Bulut API (OpenAI-Uyumlu) ile Çalıştırma

API anahtarı kaynak kodda **hiçbir şekilde saklanmaz** ve `.json` sohbet arşivlerine `[JsonIgnore]` ile yazılmaz.

- **Yöntem A (Ortam değişkeni — önerilen):**
  ```powershell
  setx CHATBOT_API_KEY "BURAYA_KENDI_ANAHTARINIZI_YAZIN"
  ```
- **Yöntem B (Çalışma zamanı):** Uygulama açıkken sol panelden `OpenAI-Uyumlu API (Bulut)` seçip anahtarı maskeli kutuya geçici olarak girin.

### 3. Komut Satırından Derleme

```bash
dotnet restore YMH219-Chatbot.sln
dotnet build YMH219-Chatbot.sln -c Release
```

## Ekran Görüntüleri

1. **Çok turlu bağlam korumalı sohbet ekranı:**
   ![Çok turlu sohbet ekranı](docs/ekran1_sohbet.png)

2. **Hata yönetimi / ayar paneli ekranı:**
   ![Hata mesajı ve ayarlar paneli](docs/ekran2_hata_ve_ayarlar.png)

*(Windows ortamında alınan gerçek ekran görüntülerini `docs/` klasörüne bu dosya adlarıyla ekleyin.)*

## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama yanıtları akış (streaming) yerine tam JSON yanıtı tamamlandığında ekrana basar; uzun yanıtlarda birkaç saniye beklenebilir (`Durdur` düğmesiyle iptal edilebilir).
- Çok uzun konuşmalarda modelin bağlam penceresi (context window) sınırını aşmamak için `/temizle` komutu kullanılabilir; ileri sürümlerde kayan pencere (sliding window) eklenebilir.
- Windows Forms (`net8.0-windows`) yalnızca Windows üzerinde yerel olarak çalışır; geliştirme ve GitHub yönetimi macOS üzerinden yapılıp gerçek derleme GitHub Actions (`windows-latest`) ve Windows bilgisayar ile doğrulanmıştır.

## Güvenlik ve Etik Not

- API anahtarları kaynak koda gömülmemiştir; `.env`, `appsettings.local.json`, `secrets.json` ve derleme çıktıları (`bin/`, `obj/`, `.vs/`) `.gitignore` ile dışarıda bırakılmıştır.
- Uygulama yalnızca eğitsel ve yasal kullanım amaçlı geliştirilmiştir.
