namespace YMH219_Chatbot.Services
{
    /// <summary>
    /// LLM servis iletisimi, yapilandirma veya yanit cozumleme sirasinda
    /// kullaniciya anlasilir Turkce hata mesaji tasimak icin ozel istisna sinifi.
    /// </summary>
    public sealed class SohbetServisException : Exception
    {
        public SohbetServisException(string mesaj) : base(mesaj) { }

        public SohbetServisException(string mesaj, Exception icIstisna)
            : base(mesaj, icIstisna) { }
    }
}
