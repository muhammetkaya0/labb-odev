using System;
using System.IO;

namespace Odev5;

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

class DosyaKayitServisi
{
    private const string DosyaAdi = "islem_gecmisi.txt";

    public void Kaydet(string islem)
    {
        try
        {
            string satir = $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} - {islem}";
            File.AppendAllText(DosyaAdi, satir + Environment.NewLine);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("İşlem geçmişine yazılamadı.");
        }
    }

    public string GecmisiOku()
    {
        try
        {
            string gecmis = File.Exists(DosyaAdi) ? File.ReadAllText(DosyaAdi) : "";
            return string.IsNullOrWhiteSpace(gecmis) ? "Henüz kayıt bulunmuyor." : gecmis;
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            return "İşlem geçmişi okunamadı.";
        }
    }
}
