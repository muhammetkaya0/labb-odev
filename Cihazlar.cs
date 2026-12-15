using System;

namespace Odev5;

interface IAyarlanabilir
{
    string AyarAdi { get; }
    string AyarAraligi { get; }
    bool Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; }
    public string Ad { get; }
    public bool AcikMi { get; private set; }

    public abstract string Tur { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
    }

    protected virtual string EkBilgi()
    {
        return "";
    }

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"{Kimlik} - {Ad} | {Tur} | {durum}{EkBilgi()}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }
    public override string Tur => "Lamba";
    public string AyarAdi => "Parlaklık";
    public string AyarAraligi => "1-100";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi || deger < 1 || deger > 100)
            return false;

        Parlaklik = deger;
        return true;
    }

    protected override string EkBilgi()
    {
        return $" | Parlaklık: %{Parlaklik}";
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }
    public override string Tur => "Klima";
    public string AyarAdi => "Hedef sıcaklık";
    public string AyarAraligi => "16-30 °C";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi || deger < 16 || deger > 30)
            return false;

        HedefSicaklik = deger;
        return true;
    }

    protected override string EkBilgi()
    {
        return $" | Hedef sıcaklık: {HedefSicaklik} °C";
    }
}

class GuvenlikSistemi : Cihaz
{
    public override string Tur => "Güvenlik Sistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }
}
