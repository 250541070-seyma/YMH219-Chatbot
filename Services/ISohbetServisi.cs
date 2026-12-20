using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    public interface ISohbetServisi : IDisposable
    {
        IReadOnlyList<SohbetMesaji> Gecmis { get; }
        SohbetAyarlari Ayarlar { get; }

        void AyarlariGuncelle(SohbetAyarlari yeniAyarlar);
        Task<SohbetSonucu> MesajGonderAsync(string kullaniciMesaji, CancellationToken iptalBelirteci = default);
        Task<IReadOnlyList<string>> YerelModelleriGetirAsync(CancellationToken iptalBelirteci = default);
        void GecmisiTemizle();
        void GecmisiDosyayaKaydet(string dosyaYolu);
        void GecmisiMetinOlarakDisaAktar(string dosyaYolu);
        SohbetArsivi GecmisiDosyadanYukle(string dosyaYolu);
    }
}
