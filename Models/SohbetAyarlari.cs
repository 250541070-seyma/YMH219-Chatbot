using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models
{
    public sealed class SohbetAyarlari
    {
        public SaglayiciTuru Saglayici { get; set; } = SaglayiciTuru.OllamaYerel;
        public string TemelUrl { get; set; } = "http://localhost:11434";
        public string ModelAdi { get; set; } = "llama3.2";
        public string SistemTalimati { get; set; } = HazirRoller[0].Talimat;
        public double Sicaklik { get; set; } = 0.7;
        public int ZamanAsimiSaniye { get; set; } = 90;

        /// <summary>
        /// API anahtari yalnizca calisma zamaninda bellekte tutulur; dosyaya veya JSON'a asla yazilmaz.
        /// </summary>
        [JsonIgnore]
        public string? ApiAnahtari { get; set; }

        public string? EtkiliApiAnahtariGetir()
        {
            if (!string.IsNullOrWhiteSpace(ApiAnahtari))
            {
                return ApiAnahtari.Trim();
            }

            string? anahtar = Environment.GetEnvironmentVariable("CHATBOT_API_KEY");
            if (!string.IsNullOrWhiteSpace(anahtar))
            {
                return anahtar.Trim();
            }

            return Environment.GetEnvironmentVariable("OPENAI_API_KEY")?.Trim();
        }

        public SohbetAyarlari Kopyala()
        {
            return new SohbetAyarlari
            {
                Saglayici = Saglayici,
                TemelUrl = TemelUrl,
                ModelAdi = ModelAdi,
                SistemTalimati = SistemTalimati,
                Sicaklik = Sicaklik,
                ZamanAsimiSaniye = ZamanAsimiSaniye,
                ApiAnahtari = ApiAnahtari
            };
        }

        public static readonly IReadOnlyList<(string Ad, string Talimat)> HazirRoller = new (string Ad, string Talimat)[]
        {
            (
                "YMH-219 Ders Asistanı",
                "Sen Fırat Üniversitesi Yazılım Mühendisliği öğrencileri için yardımcı bir Nesne Tabanlı Programlama (C# / .NET / Windows Forms) ders asistanısın. Cevaplarını açık, kısa, Türkçe ve anlaşılır örneklerle ver."
            ),
            (
                "C# Kod İnceleyici",
                "Sen deneyimli bir C# ve OOP kod inceleyicisisin. Verilen kodlarda kapsülleme, hata yönetimi, okunabilirlik ve performans açısından somut iyileştirme önerilerini Türkçe olarak maddeler halinde sun."
            ),
            (
                "Genel Asistan",
                "Sen nazik, doğru bilgi veren ve Türkçe iletişim kuran yardımcı bir yapay zekâ asistanısın."
            ),
            (
                "İngilizce Pratik Partneri",
                "You are a friendly English conversation tutor for a software engineering student. Reply in clear English and gently correct major grammar mistakes at the end in one short Turkish note."
            )
        };
    }
}
