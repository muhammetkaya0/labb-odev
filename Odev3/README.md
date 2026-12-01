# NYPLabOdev – Akıllı Ev Cihaz Yönetimi

## Hafta 2

### Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

Hafta 1'de tek bir Cihaz sınıfı vardı ve cihazın türü CihazTuru enum'u ile tutuluyordu. Lamba, klima ve güvenlik sistemi aynı sınıftan oluşturuluyor, sadece Tur değerleri farklı oluyordu.

Hafta 2'de Cihaz abstract (soyut) bir sınıfa dönüştürüldü. Artık yalnızca bütün cihazların ortak bilgilerini (Kimlik, Ad, AcikMi) ve ortak davranışlarını (Ac, Kapat, BilgileriGoster) taşıyor. Doğrudan new Cihaz(...) ile nesne oluşturulamıyor, constructor'ı da protected oldu. Tür bilgisi alt sınıfın kendisinden geldiği için CihazTuru enum'u gereksiz kaldı ve refactoring sırasında kaldırıldı. Yerine her alt sınıfın override ettiği abstract string Tur property'si geldi. Ayrıca listelemede cihaza özel bilgiyi gösterebilmek için virtual EkBilgi() metodu eklendi.

### Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Cihazlar artık birbirinden farklı özelliklere ve kurallara sahip:

- Lambanın Parlaklik değeri var (başlangıç %50, yalnızca 1–100).
- Klimanın HedefSicaklik değeri var (başlangıç 24 °C, yalnızca 16–30 °C).
- Güvenlik sistemi yalnızca açılıp kapanıyor.

Hepsi tek sınıfta kalsaydı her cihazda kullanılmayan alanlar olacak, kodun birçok yerinde if (Tur == ...) kontrolü gerekecekti. Ayrı sınıflar (inheritance) sayesinde her cihaz yalnızca kendi verisini ve doğrulama kurallarını taşıyor. Ortak kısımlar ise Cihaz sınıfından miras alındığı için tekrar yazılmıyor. Liste hâlâ List<Cihaz> türünde olduğu için listeleme, ekleme, açma ve kapatma işlemleri eskisi gibi çalışmaya devam ediyor (polymorphism).

### IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

IAyarlanabilir interface'i "bu cihazın ayarlanabilir bir değeri var" anlamına geliyor. Lambanın parlaklığı ve klimanın hedef sıcaklığı ayarlanabiliyor, güvenlik sisteminin ise ayarlanacak bir değeri yok. Güvenlik sistemi bu interface'i uygulasaydı içi anlamsız bir Ayarla metodu yazmak gerekecekti.

Menüdeki "5 - Cihaz Ayarla" seçeneği cihazın türüne değil, IAyarlanabilir olup olmadığına bakıyor (cihaz as IAyarlanabilir). Cihaz ayarlanabilir değilse kullanıcıya bunu söylüyor. Böylece ileride ayarlanabilir yeni bir cihaz eklendiğinde menü kodunu değiştirmek gerekmeyecek.
