# Akıllı Ev Simülatörü

Bu C# konsol uygulamasında evdeki cihazları tek tek yönetebilir veya bir senaryo seçerek hepsini aynı anda kontrol edebilirsin.

## Çalıştırma

.NET 10 SDK kuruluysa proje klasöründe `dotnet run` komutunu çalıştır. Başlangıçta salon lambası (1), oda kliması (2) ve kapı güvenliği (3) kapalıdır.

## Kullanım

Menüden yeni cihaz ekleyebilir, cihazları listeleyebilir, açıp kapatabilirsin. Açık bir lambanın parlaklığı %1–100, klimanın hedef sıcaklığı 16–30 °C arasında ayarlanabilir. Cihazı kapatıp açınca son ayar korunur.

6 ile senaryo seçilir. Sonradan eklenen cihazlar da senaryoya dahildir.

- **Evden Çıkış** tüm lambaları ve klimaları kapatır, güvenlik sistemlerini açar.
- **Gece** lambaları %20 parlaklıkta açar, klimaları kapatır ve güvenlik sistemlerini açar.

7 ile işlem geçmişi görüntülenir. Program yeniden açıldığında cihazlar başlangıç durumuna döner. Önceki işlemler `islem_gecmisi.txt` dosyasında kalır.

## OOP ve SOLID

`Lamba`, `Klima` ve `GuvenlikSistemi` ortak özelliklerini soyut `Cihaz` sınıfından alır. Açık veya kapalı olma bilgisi sınıf içinde değiştirilir (kapsülleme). Her cihaz kendi ek bilgilerini `EkBilgi` metoduyla gösterir (çok biçimlilik).

- **SRP** – Cihazları `CihazYoneticisi` yönetir, dosyayı `DosyaKayitServisi` okur ve yazar.
- **OCP** – Yeni bir senaryo için `ISenaryo` uygulanıp senaryo listesine eklenir. Seçim kodu aynı kalır.
- **LSP** – Listedeki her cihaz ortak açma ve kapatma metotlarıyla kullanılabilir.
- **ISP** – Yalnızca ayarı olan cihazlar `IAyarlanabilir` arayüzünü uygular.
- **DIP** – Yöneticiye bildirim servisi `IBildirimServisi` arayüzü üzerinden verilir.
