# Odev4 – Akıllı Ev Bildirim Sistemi

Menüden cihaz eklenebilir, cihazlar listelenebilir, açılabilir ve kapatılabilir. Açık bir lambanın parlaklığı %1–100, açık bir klimanın hedef sıcaklığı ise 16–30 °C arasında ayarlanabilir. Başarılı ekleme, açma, kapatma ve ayarlama işlemlerinden sonra konsolda bildirim görünür.

Projeyi çalıştırmak için .NET 10 SDK ile depo ana klasöründe `dotnet run --project Odev4/Odev4.csproj` komutunu kullanabilirsiniz.

**CihazYoneticisi neden oluşturuldu?**  
Cihaz listesini ve bu liste üzerindeki işlemleri tek bir yerde yönetmek için oluşturuldu. Program sınıfı menüyü gösterir, kullanıcıdan giriş alır ve ilgili işlemi yöneticiye iletir.

**CihazYoneticisi neden doğrudan KonsolBildirimServisi sınıfına bağlı değildir?**  
Yönetici, bildirim göndermek için IBildirimServisi arayüzündeki BildirimGonder metodunu çağırır. Böylece aynı yönetici bir SMS servisiyle de çalışabilir.

**Bildirim servisi neden constructor üzerinden verilmektedir?**  
Program, kullanılacak servisi yöneticiyi oluştururken seçer. Bu sayede yönetici sınıfını düzenlemeden başka bir servis verilebilir. Test sırasında mesajları kaydeden bir servis de kullanılabilir.

**Hangi SOLID prensipleri kullanıldı ve amaçları nelerdir?**

- **Tek sorumluluk (SRP)** – Program kullanıcı girişlerini alır, CihazYoneticisi cihaz işlemlerini yürütür, KonsolBildirimServisi bildirimleri yazar.
- **Açık/kapalı (OCP)** – Yeni bir bildirim kanalı eklemek için IBildirimServisi arayüzünü uygulayan bir sınıf yazılabilir. Yöneticinin kodu aynı kalır.
- **Liskov yerine geçme (LSP)** – Lamba, Klima ve GuvenlikSistemi aynı Cihaz listesinde tutulabilir. Yönetici her birini ortak açma ve kapatma metotlarıyla kullanabilir.
- **Arayüz ayrımı (ISP)** – Ayar davranışı IAyarlanabilir arayüzünde tanımlıdır. Bu arayüzü yalnızca Lamba ve Klima uygular.
- **Bağımlılıkların tersine çevrilmesi (DIP)** – CihazYoneticisi bildirim göndermek için IBildirimServisi arayüzüne bağımlıdır. KonsolBildirimServisi de aynı arayüzü uygular.
