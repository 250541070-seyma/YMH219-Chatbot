using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models
{
    // --- Ollama /api/chat ve /api/tags DTO'lari ---
    public sealed class OllamaSohbetIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<ApiMesajDto> Messages { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;

        [JsonPropertyName("options")]
        public OllamaSeceneklerDto? Options { get; set; }
    }

    public sealed class OllamaSeceneklerDto
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; } = 0.7;
    }

    public sealed class OllamaSohbetYaniti
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("message")]
        public ApiMesajDto? Message { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }

    public sealed class OllamaEtiketlerYaniti
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi>? Models { get; set; }
    }

    public sealed class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    // --- OpenAI-Uyumlu /chat/completions DTO'lari ---
    public sealed class OpenAiSohbetIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<ApiMesajDto> Messages { get; set; } = new();

        [JsonPropertyName("temperature")]
        public double Temperature { get; set; } = 0.7;
    }

    public sealed class OpenAiSohbetYaniti
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("choices")]
        public List<OpenAiSecenekDto>? Choices { get; set; }

        [JsonPropertyName("error")]
        public OpenAiHataDetay? Error { get; set; }
    }

    public sealed class OpenAiSecenekDto
    {
        [JsonPropertyName("message")]
        public ApiMesajDto? Message { get; set; }
    }

    public sealed class OpenAiHataYaniti
    {
        [JsonPropertyName("error")]
        public OpenAiHataDetay? Error { get; set; }
    }

    public sealed class OpenAiHataDetay
    {
        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    // --- Ortak mesaj DTO ---
    public sealed class ApiMesajDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }
}
