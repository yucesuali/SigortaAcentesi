using SigortaAcentesi.Domain.Filtreler;
using SigortaAcentesi.Domain.Modeller;
using SigortaAcentesi.Domain.Varliklar;

namespace SigortaAcentesi.Domain.Arayuzler;

/// <summary>
/// Yapay zeka desteği. Uygulama yalnızca bu arayüzü bilir; hangi sağlayıcının (Gemini vb.) kullanıldığı
/// Business katmanındaki uygulamaya kalır. Her hata YapayZekaException olarak, Türkçe mesajla döner.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>Anahtar girilmişse true; girilmemişse çağrılar açıklayıcı bir hatayla sonuçlanır.</summary>
    bool HazirMi { get; }

    /// <summary>Doğal dildeki bir soruyu ("İzmir'deki süresi dolan kaskolar") poliçe filtresine çevirir.</summary>
    Task<PoliceFiltresi> PoliceFiltresiOlusturAsync(string soru, CancellationToken iptal = default);

    /// <summary>Poliçesi yaklaşan ya da dolmuş müşteri için kişisel SMS ve e-posta hatırlatması yazar.</summary>
    Task<HatirlatmaMesaji> HatirlatmaMesajiOlusturAsync(Police police, CancellationToken iptal = default);
}
