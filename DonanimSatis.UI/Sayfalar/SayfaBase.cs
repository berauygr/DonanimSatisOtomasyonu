using DevExpress.XtraEditors;
using static DonanimSatis.UI.Tema.Olcek;

namespace DonanimSatis.UI.Sayfalar;

/// <summary>
/// Ana penceredeki tüm sayfaların soyut atası.
/// Ana pencere sayfaları bu tür üzerinden yönetir (çok biçimlilik): hangi sayfa olursa olsun
/// gösterirken Yenile() çağrılır, her sayfa kendi verisini kendisi yükler.
/// </summary>
public abstract class SayfaBase : XtraUserControl
{
    /// <summary>Sayfa başka bir sayfaya geçilmesini istediğinde tetiklenir (ör. "Sanal kasada sistem topla" butonu).</summary>
    public event EventHandler<SayfaTuru> SayfaAcIstendi;

    public abstract string Baslik { get; }

    protected SayfaBase()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(Px(12), Px(10), Px(12), Px(10));
    }

    /// <summary>Sayfa her ekrana geldiğinde çağrılır; veriyi güncel hâliyle yükler.</summary>
    public virtual void Yenile() { }

    protected void SayfaAc(SayfaTuru tur) => SayfaAcIstendi?.Invoke(this, tur);
}
