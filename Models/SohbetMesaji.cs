using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models
{
    public enum SaglayiciTuru
    {
        OllamaYerel = 0,
        OpenAiUyumluBulut = 1
    }

    public sealed class SohbetMesaji
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; } = "user";

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public DateTime Zaman { get; set; } = DateTime.Now;

        [JsonIgnore]
        public string GorunenRol => Rol switch
        {
            "user" => "Sen",
            "assistant" => "Asistan",
            "system" => "Sistem",
            _ => Rol
        };

        public SohbetMesaji() { }

        public SohbetMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }
    }
}
