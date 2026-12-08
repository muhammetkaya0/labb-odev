using System;
using System.Collections.Generic;

namespace Odev4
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

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[Bildirim] {mesaj}");
        }
    }

    class CihazYoneticisi
    {
        private readonly List<Cihaz> cihazlar = new List<Cihaz>();
        private readonly IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            this.bildirimServisi = bildirimServisi;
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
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
            bildirimServisi.BildirimGonder($"{cihaz.Ad} için {ayarlanabilir.AyarAdi} ayarı {deger} olarak güncellendi.");
            cihaz.BilgileriGoster();
        }
    }

    class Program
    {
        static void Main()
        {
            var yonetici = new CihazYoneticisi(new KonsolBildirimServisi());
            yonetici.CihazEkle(new Lamba(1, "Salon Lambası"));
            yonetici.CihazEkle(new Klima(2, "Oda Kliması"));
            yonetici.CihazEkle(new GuvenlikSistemi(3, "Kapı Güvenliği"));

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
                    case "0":
                    case null:
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }

        static bool KimlikOku(out int kimlik)
        {
            Console.Write("Cihaz kimliği: ");
            if (int.TryParse(Console.ReadLine(), out kimlik))
                return true;

            Console.WriteLine("Kimlik tam sayı olmalıdır.");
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
}
