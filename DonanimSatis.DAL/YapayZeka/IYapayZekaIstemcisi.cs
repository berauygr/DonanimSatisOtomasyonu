namespace DonanimSatis.DAL.YapayZeka;

public enum MesajRolu { Kullanici, Model }

/// <summary>Sohbetteki tek bir mesaj.</summary>
public record YapayZekaMesaji(MesajRolu Rol, string Metin);

/// <summary>
/// Bir dil modeline metin gönderip cevap alan istemcinin sözleşmesi.
/// BLL sadece bu arayüzü bilir; yarın Gemini yerine başka bir model kullanılsa
/// sadece yeni bir sınıf yazılır, iş katmanı değişmez (arayüz + bağımlılığın dışarıdan verilmesi).
/// </summary>
public interface IYapayZekaIstemcisi
{
    /// <summary>Anahtar tanımlı mı? (appsettings.json'da)</summary>
    bool HazirMi { get; }

    /// <summary>Kullanılan modelin adı (ekranda göstermek için).</summary>
    string ModelAdi { get; }

    /// <summary>
    /// Sistem talimatı ve konuşma geçmişiyle modelden cevap ister.
    /// <paramref name="jsonIste"/> true ise model cevabı JSON olarak verir.
    /// </summary>
    Task<string> CevapAlAsync(string sistemTalimati, IEnumerable<YapayZekaMesaji> mesajlar, bool jsonIste = false, CancellationToken iptal = default);
}
