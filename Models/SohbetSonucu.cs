namespace YMH219_Chatbot.Models
{
    public sealed class SohbetSonucu
    {
        public string YanitMetni { get; init; } = string.Empty;
        public string ModelAdi { get; init; } = string.Empty;
        public long SureMs { get; init; }
        public int ToplamMesajSayisi { get; init; }
    }

    public sealed class SohbetArsivi
    {
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public SaglayiciTuru Saglayici { get; set; } = SaglayiciTuru.OllamaYerel;
        public string TemelUrl { get; set; } = "http://localhost:11434";
        public string ModelAdi { get; set; } = "llama3.2";
        public string SistemTalimati { get; set; } = string.Empty;
        public List<SohbetMesaji> Mesajlar { get; set; } = new();
    }
}
