using System;
using System.Collections.Generic;

namespace NYPLabOdev
{
    interface IAyarlanabilir
    {
        string AyarAdi { get; }
        string AyarAraligi { get; }
        bool Ayarla(int deger);
    }

    abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        public abstract string Tur { get; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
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
            string ek = EkBilgi();
            if (ek == "")
                Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
            else
                Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum} | {ek}");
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
            if (deger < 1 || deger > 100)
                return false;

            Parlaklik = deger;
            return true;
        }

        protected override string EkBilgi()
        {
            return $"Parlaklık: %{Parlaklik}";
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
            if (deger < 16 || deger > 30)
                return false;

            HedefSicaklik = deger;
            return true;
        }

        protected override string EkBilgi()
        {
            return $"Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    class GuvenlikSistemi : Cihaz
    {
        public override string Tur => "GuvenlikSistemi";

        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oda Kliması"),
                new GuvenlikSistemi(3, "Kapı Güvenliği")
            };

            while (true)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                var secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            cihaz.BilgileriGoster();
                        }
                        break;

                    case "2":
                        Console.Write("Yeni cihazın kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kimlik))
                        {
                            Console.WriteLine("Kimlik tam sayı olmalıdır.");
                            break;
                        }

                        if (cihazlar.Exists(cihaz => cihaz.Kimlik == kimlik))
                        {
                            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var.");
                            break;
                        }

                        Console.Write("Cihaz adı: ");
                        var ad = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(ad))
                        {
                            Console.WriteLine("Cihaz adı boş olamaz.");
                            break;
                        }

                        Console.Write("Tür seçin (1 - Lamba, 2 - Klima, 3 - Güvenlik Sistemi): ");
                        Cihaz yeniCihaz;
                        switch (Console.ReadLine())
                        {
                            case "1": yeniCihaz = new Lamba(kimlik, ad.Trim()); break;
                            case "2": yeniCihaz = new Klima(kimlik, ad.Trim()); break;
                            case "3": yeniCihaz = new GuvenlikSistemi(kimlik, ad.Trim()); break;
                            default:
                                Console.WriteLine("Geçersiz cihaz türü.");
                                continue;
                        }

                        cihazlar.Add(yeniCihaz);
                        Console.WriteLine("Cihaz eklendi.");
                        break;

                    case "3":
                    case "4":
                        Console.Write("Cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int arananKimlik))
                        {
                            Console.WriteLine("Kimlik tam sayı olmalıdır.");
                            break;
                        }

                        var bulunanCihaz = cihazlar.Find(cihaz => cihaz.Kimlik == arananKimlik);
                        if (bulunanCihaz == null)
                        {
                            Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı.");
                            break;
                        }

                        if (secim == "3")
                            bulunanCihaz.Ac();
                        else
                            bulunanCihaz.Kapat();

                        bulunanCihaz.BilgileriGoster();
                        break;

                    case "5":
                        Console.Write("Cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarKimlik))
                        {
                            Console.WriteLine("Kimlik tam sayı olmalıdır.");
                            break;
                        }

                        var ayarCihazi = cihazlar.Find(cihaz => cihaz.Kimlik == ayarKimlik);
                        if (ayarCihazi == null)
                        {
                            Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı.");
                            break;
                        }

                        var ayarlanabilir = ayarCihazi as IAyarlanabilir;
                        if (ayarlanabilir == null)
                        {
                            Console.WriteLine($"{ayarCihazi.Ad} ayarlanabilir bir cihaz değil.");
                            break;
                        }

                        if (!ayarCihazi.AcikMi)
                        {
                            Console.WriteLine($"{ayarCihazi.Ad} kapalı. Önce cihazı açın.");
                            break;
                        }

                        Console.Write($"{ayarlanabilir.AyarAdi} ({ayarlanabilir.AyarAraligi}): ");
                        if (!int.TryParse(Console.ReadLine(), out int deger) || !ayarlanabilir.Ayarla(deger))
                        {
                            Console.WriteLine($"Geçersiz değer. {ayarlanabilir.AyarAdi} değiştirilmedi.");
                            break;
                        }

                        Console.WriteLine($"{ayarlanabilir.AyarAdi} güncellendi.");
                        ayarCihazi.BilgileriGoster();
                        break;

                    case null:
                    case "0":
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }
    }
}
