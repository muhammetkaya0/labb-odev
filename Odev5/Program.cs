using System;

namespace Odev5;

class Program
{
    static void Main()
    {
        var kayit = new DosyaKayitServisi();
        var yonetici = new CihazYoneticisi(new KonsolBildirimServisi(), kayit);
        ISenaryo[] senaryolar = { new EvdenCikisSenaryosu(), new GeceSenaryosu() };

        while (true)
        {
            Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("6 - Senaryo Çalıştır");
            Console.WriteLine("7 - İşlem Geçmişini Göster");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            switch (Console.ReadLine())
            {
                case "1":
                    yonetici.CihazlariListele();
                    break;
                case "2":
                    YeniCihazEkle(yonetici);
                    break;
                case "3":
                    if (KimlikOku(out int acilacak))
                        yonetici.CihazAc(acilacak);
                    break;
                case "4":
                    if (KimlikOku(out int kapanacak))
                        yonetici.CihazKapat(kapanacak);
                    break;
                case "5":
                    AyarGir(yonetici);
                    break;
                case "6":
                    SenaryoSec(yonetici, senaryolar);
                    break;
                case "7":
                    Console.WriteLine(kayit.GecmisiOku());
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim.");
                    break;
            }
        }
    }

    static void SenaryoSec(CihazYoneticisi yonetici, ISenaryo[] senaryolar)
    {
        for (int i = 0; i < senaryolar.Length; i++)
            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");

        Console.Write("Senaryo seçin: ");
        if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 1 || secim > senaryolar.Length)
        {
            Console.WriteLine("Geçersiz senaryo seçimi.");
            return;
        }

        yonetici.SenaryoCalistir(senaryolar[secim - 1]);
    }

    static bool KimlikOku(out int kimlik)
    {
        Console.Write("Cihaz kimliği: ");
        if (int.TryParse(Console.ReadLine(), out kimlik) && kimlik > 0)
            return true;

        Console.WriteLine("Kimlik pozitif bir tam sayı olmalıdır.");
        return false;
    }

    static void YeniCihazEkle(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik))
            return;

        if (yonetici.CihazBul(kimlik) != null)
        {
            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Cihaz adı: ");
        string? ad = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Cihaz adı boş olamaz.");
            return;
        }

        Console.Write("Tür seçin (1 - Lamba, 2 - Klima, 3 - Güvenlik Sistemi): ");
        switch (Console.ReadLine())
        {
            case "1": yonetici.CihazEkle(new Lamba(kimlik, ad)); break;
            case "2": yonetici.CihazEkle(new Klima(kimlik, ad)); break;
            case "3": yonetici.CihazEkle(new GuvenlikSistemi(kimlik, ad)); break;
            default: Console.WriteLine("Geçersiz cihaz türü."); break;
        }
    }

    static void AyarGir(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik))
            return;

        IAyarlanabilir? cihaz = yonetici.AyarlanabilirCihazBul(kimlik);
        if (cihaz == null)
            return;

        Console.Write($"{cihaz.AyarAdi} ({cihaz.AyarAraligi}): ");
        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Ayar değeri tam sayı olmalıdır.");
            return;
        }

        yonetici.CihazAyarla(kimlik, deger);
    }
}
