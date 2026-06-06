  Akıllı Bina ve Enerji Yönetim Simülatörü - Proje Analizi

Bu proje, bir "Akıllı Bina"nın odalarındaki enerji yönetimini (iklimlendirme ve aydınlatma) sensörlerden gelen verilere göre otomatik olarak optimize eden ve aylık enerji tasarrufu raporları sunan bir masaüstü (Windows Forms) simülasyon yazılımıdır. 

Sistem, Nesne Yönelimli Programlama (OOP) prensiplerini ve Tasarım Desenlerini (Design Patterns) merkeze alarak inşa edilmiştir.

 1. Sistemin Amacı

Sistemin temel amacı; gereksiz enerji tüketimini önlemektir. 
Eski tip binalarda insanlar odayı terk ettiğinde ışıklar ve klimalar çalışmaya devam eder. Bizim sistemimiz ise:
*   Oda boşaldığında ısıtma/soğutma cihazlarını ve ışıkları otomatik kapatır.
*   Oda doluyken, ortam sıcaklığı ideal seviyeye ulaştığında klimayı kapatarak (tasarruf moduna alarak) enerji tüketimini minimuma indirir.
*   Bina yöneticisine bu otomasyon sayesinde ne kadar para ve enerji tasarrufu sağlandığını SQL veritabanı üzerinden matematiksel raporlarla sunar.

 2. Sistemi Etkileyen ve Değiştiren Parametreler (Girdiler)

Sistemin "Beynini" tetikleyen 3 ana parametre (veri) vardır. Form üzerindeki araçlarla biz bu parametreleri simüle ederiz:

1.  Ortam Sıcaklığı (10°C - 40°C):
       `trackSicaklik` (Kaydırma Çubuğu) ile belirlenir.
       Klimanın "Isıtma", "Soğutma" veya "Bekleme" durumuna geçmesine karar veren en kritik veridir.
2.  Işık Seviyesi (%0 - %100):**
       `trackIsik` (Kaydırma Çubuğu) ile belirlenir.
       Pencerelerden odaya giren doğal gün ışığını temsil eder. Odadaki aydınlatma (ampul) durumunun Açık/Kapalı olmasını belirler.
3.  Doluluk Durumu (Oda Dolu / Boş):
      `chkOdadaBiriVarMi` (CheckBox) ile belirlenir.
       "Bulanık Mantık" mekanizmasının kilit taşıdır. Eğer bu parametre "Boş" ise, sıcaklık ve ışık değerleri ne olursa olsun sistem hiçbir cihazı çalıştırmaz (Maksimum Tasarruf).

3. Sistemdeki Olaylar (Events) ve Karar Mekanizmaları

Kullanıcı arayüzde bir parametreyi değiştirdiğinde veya "Simüle Et" butonuna bastığında arkada şu olaylar zinciri gerçekleşir:

 A. Aydınlatma Otomasyonu (Basit Karar Yapısı)
   Kural: `Eğer (Isik Seviyesi < 50 VE Odada Biri Varsa) -> Işıklar AÇIK, Değilse -> Işıklar KAPALI.`
   Açıklama: Yani oda karanlık (%50'den az doğal ışık) olsa bile, içeride kimse yoksa ışıklar yanmaz.

 B. İklimlendirme (HVAC) Otomasyonu (State Pattern - Durum Deseni)
Sistemin en karmaşık ve zeki kısmıdır. Klima tek bir düz mantıkla değil, o anki psikolojisine (Durumuna/State) göre çalışır. 3 farklı ruh hali (sınıf) vardır:

1.  `BeklemeDurumu` (Tasarruf Modu):
       Oda BOŞ ise, sıcaklık ne olursa olsun beklemede kalır.
      Oda DOLU ise sıcaklığa bakar:
          Sıcaklık > 25°C ise -> Durumunu `SogutmaDurumu`'na geçirir.
           Sıcaklık < 20°C ise -> Durumunu `IsitmaDurumu`'na geçirir.
           Sıcaklık 20-25°C arası ise -> Beklemeye devam eder.

2.  `SogutmaDurumu` (Klima Soğutuyor):
       Eğer sıcaklık ≤ 24°C olursa (Yeterince soğudu) -> Durumunu `BeklemeDurumu`'na geçirir.
      Eğer Oda BOŞALIRSA -> Durumunu hemen `BeklemeDurumu`'na geçirir.

3.  `IsitmaDurumu` (Klima Isıtıyor):
       Eğer sıcaklık ≥ 22°C olursa (Yeterince ısındı) -> Durumunu `BeklemeDurumu`'na geçirir.
       Eğer Oda BOŞALIRSA -> Durumunu hemen `BeklemeDurumu`'na geçirir.


 4. Kullanılan Teknolojiler ve Mimari Kavramlar (Mülakat / Sunum Notları)


   Nesne Yönelimli Programlama (OOP):
       Kalıtım (Inheritance): Tüm sensörler (Sıcaklık, Işık) ana `Sensor` sınıfından türetildi. Kod tekrarı önlendi.
       Kapsülleme (Encapsulation): Sınıf içindeki değişkenler (`private`) gizlendi, sadece izin verilen `get/set` Property'leri ile dışarıya açıldı.
       Çok Biçimlilik (Polymorphism): `Sensor` sınıfındaki `VeriOku()` metodu, her alt sensör tarafından kendi ihtiyacına göre ezildi (`override`).
       Arayüzler (Interfaces): Klimanın tüm durumları `IHVACState` arayüzüne, veritabanı işlemleri `IVeritabaniIslemleri` arayüzüne bağlanarak katı kurallar belirlendi.
         Design Patterns (Tasarım Desenleri):
       State Pattern: Klimanın iç içe geçmiş onlarca "If-Else" bloğuyla karmaşıklaşmasını önledi. Her durum kendi sınıfında yazıldı (Single Responsibility).
       Singleton Pattern: `DbBaglanti` sınıfı ile uygulandı. Veritabanı bağlantısı program boyunca sadece 1 kez oluşturulur. RAM'i yormaz, profesyonel kurumsal projelerdeki bağlantı mantığıdır.
   Veritabanı Yönetimi (SQL Server):
       Oluşan her olay (Simülasyon anı) SQL'e kaydedilir.
       Geçmiş veriler filtrelenebilir (Bugün, Bu Ay).
       Sistem, SQL'den gelen verilere matematiksel işlemler uygulayarak Tahmini Fatura ve Tasarruf oranlarını hesaplar.
