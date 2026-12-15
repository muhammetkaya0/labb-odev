using System;
using System.Collections.Generic;

namespace Odev5;

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>
    {
        new Lamba(1, "Salon Lambası"),
        new Klima(2, "Oda Kliması"),
        new GuvenlikSistemi(3, "Kapı Güvenliği")
    };

    private readonly IBildirimServisi bildirimServisi;
    private readonly DosyaKayitServisi kayit;

    public IReadOnlyList<Cihaz> Cihazlar => cihazlar;

    public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi kayit)
    {
        this.bildirimServisi = bildirimServisi;
        this.kayit = kayit;
    }

    private void IslemBildir(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        kayit.Kaydet(mesaj);
    }

    public void SenaryoCalistir(ISenaryo senaryo)
    {
        senaryo.Calistir(this);
        IslemBildir($"{senaryo.Ad} senaryosu çalıştırıldı.");
    }

    public Cihaz? CihazBul(int kimlik)
    {
        return cihazlar.Find(cihaz => cihaz.Kimlik == kimlik);
    }

    public void CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
            return;
        }

        cihazlar.Add(cihaz);
        IslemBildir($"{cihaz.Ad} (No: {cihaz.Kimlik}) eklendi.");
    }

    public void CihazlariListele()
    {
        foreach (Cihaz cihaz in cihazlar)
            cihaz.BilgileriGoster();
    }

    private Cihaz? IslemIcinCihazBul(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
            Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı.");

        return cihaz;
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = IslemIcinCihazBul(kimlik);
        if (cihaz == null)
            return;

        if (cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten açık.");
            return;
        }

        cihaz.Ac();
        IslemBildir($"{cihaz.Ad} (No: {cihaz.Kimlik}) açıldı.");
        cihaz.BilgileriGoster();
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = IslemIcinCihazBul(kimlik);
        if (cihaz == null)
            return;

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} zaten kapalı.");
            return;
        }

        cihaz.Kapat();
        IslemBildir($"{cihaz.Ad} (No: {cihaz.Kimlik}) kapatıldı.");
        cihaz.BilgileriGoster();
    }

    public IAyarlanabilir? AyarlanabilirCihazBul(int kimlik)
    {
        Cihaz? cihaz = IslemIcinCihazBul(kimlik);
        if (cihaz == null)
            return null;

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değil.");
            return null;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"{cihaz.Ad} kapalı. Önce cihazı açın.");
            return null;
        }

        return ayarlanabilir;
    }

    public void CihazAyarla(int kimlik, int deger)
    {
        IAyarlanabilir? ayarlanabilir = AyarlanabilirCihazBul(kimlik);
        if (ayarlanabilir == null)
            return;

        if (!ayarlanabilir.Ayarla(deger))
        {
            Console.WriteLine($"Geçersiz değer. Geçerli aralık: {ayarlanabilir.AyarAraligi}.");
            return;
        }

        Cihaz cihaz = (Cihaz)ayarlanabilir;
        IslemBildir($"{cihaz.Ad} (No: {cihaz.Kimlik}) - {ayarlanabilir.AyarAdi}: {deger}");
        cihaz.BilgileriGoster();
    }
}
