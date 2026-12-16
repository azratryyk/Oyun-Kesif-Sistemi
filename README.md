
# 🎮 Ne Oynasak?

**Ne Oynasak?**, kullanıcıların ilgi alanlarına ve tercihlerine uygun oyunları keşfetmesini sağlayan web tabanlı bir oyun keşif platformudur.

Proje, oyunları farklı tür ve platformlara göre inceleme, oyunlar hakkında detaylı bilgi edinme, favorilere ekleme, kullanıcı yorumlarını görüntüleme ve oyun durumlarını takip etme imkânı sunar.

## İçindekiler

1. [Projenin Özellikleri](#-projenin-özellikleri)
2. [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
3. [Sistem Mimarisi](#-sistem-mimarisi)
4. [Veritabanı](#-veritabanı)
5. [Veri Kaynağı](#-veri-kaynağı)
6. [Kurulum](#-kurulum)
7. [Haftalık İlerleme](#-haftalık-ilerleme)
8. [Test ve Kontroller](#-test-ve-kontroller)
9. [Geliştirilmesi Planlanan Özellikler](#-geliştirilmesi-planlanan-özellikler)
10. [Proje Durumu](#-proje-durumu)

## 🎯 Projenin Özellikleri

- **Oyun listeleme:** Veritabanında bulunan oyunları görüntüleme.
- **Oyun arama:** Oyun adına göre arama yapabilme.
- **Filtreleme:** Oyunları tür ve platformlarına göre filtreleme.
- **Oyun detayları:** Oyun açıklaması, geliştirici, yayıncı, çıkış tarihi ve puan bilgilerini görüntüleme.
- **Oyun görselleri:** Oyunlara ait görselleri ve galeri alanını görüntüleme.
- **Favoriler:** Kullanıcıların beğendikleri oyunları favorilerine ekleyebilmesi ve favori listesini görüntüleyebilmesi.
- **Kullanıcı sistemi:** Kayıt ve giriş işlemleri.
- **Yorum ve puanlama:** Kullanıcıların oyunlara 1-5 arasında puan vermesi ve yorum yazabilmesi.
- **Oyun durumu takibi:** Kullanıcıların oyunları "Oynadım", "Oynuyorum" veya "Oynamak İstiyorum" olarak işaretleyebilmesi.
- **Oyunlarım sayfası:** Kullanıcıların kendi oyun listelerini görüntüleyebilmesi.
- **Profil yönetimi:** Kullanıcı adı, biyografi ve profil fotoğrafını düzenleyebilme.
- **Tema desteği:** Aydınlık ve karanlık tema arasında geçiş yapabilme.
- **Kişiselleştirilmiş oyun önerileri:** Kullanıcıların favori oyunlarının türlerine göre oyun önerileri sunulması.
- **Öneri açıklamaları:** Önerilen oyunların hangi tür eşleşmelerine göre seçildiğinin gösterilmesi.
- **RAWG puanına göre öneri:** Favorisi bulunmayan kullanıcılara yüksek puanlı oyunların sunulması.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme dili |
| ASP.NET Core MVC | Web uygulaması altyapısı |
| Entity Framework Core | Veritabanı işlemleri |
| Microsoft SQL Server | Verilerin saklanması |
| HTML | Sayfa yapısı |
| CSS | Arayüz tasarımı |
| JavaScript | İstemci tarafı etkileşimler |
| Bootstrap | Duyarlı arayüz tasarımı |
| RAWG API | Oyun bilgilerini ve görsellerini alma |
| Git & GitHub | Sürüm kontrolü ve proje takibi |

## 🏗️ Sistem Mimarisi

Proje, ASP.NET Core MVC mimarisi kullanılarak geliştirilmiştir.

| Katman | Sorumluluk |
|---|---|
| Models | Oyun, kullanıcı, yorum ve diğer veri modelleri |
| Views | Kullanıcı arayüzü ve sayfaların görüntülenmesi |
| Controllers | Kullanıcı isteklerinin ve uygulama işlemlerinin yönetilmesi |
| Data | Veritabanı bağlantısı ve Entity Framework Core işlemleri |
| Services | RAWG API gibi dış servislerle iletişim |

### Veri Akışı

```text
Kullanıcı
   |
   v
ASP.NET Core MVC
   |
   v
Controllers
   |
   +-----------> Services -----------> RAWG API
   |
   v
Models / Entity Framework Core
   |
   v
SQL Server (NeOynasakDB)
   |
   v
Views
   |
   v
Kullanıcıya Gösterilen Sonuç
```

## 🗂️ Veritabanı

Projede Microsoft SQL Server kullanılarak ilişkisel bir veritabanı oluşturulmuştur.

Veritabanı adı: `NeOynasakDB`

### Temel Tablolar

| Tablo | Açıklama |
|---|---|
| Users | Kullanıcı bilgileri |
| Games | Oyun bilgileri |
| Genres | Oyun türleri |
| Platforms | Oyun platformları |
| GameGenres | Oyun ve tür ilişkileri |
| GamePlatforms | Oyun ve platform ilişkileri |
| Favorites | Kullanıcı favorileri |
| Reviews | Kullanıcı yorumları ve puanları |
| GameImages | Oyun görselleri |
| Tags | Oyun etiketleri |
| GameTags | Oyun ve etiket ilişkileri |
| UserGameStatus | Kullanıcıların oyun durumları |

## 🌐 Veri Kaynağı

### RAWG API

Projede oyun bilgilerini elde etmek için RAWG API kullanılmaktadır.

API üzerinden alınan veriler:

- Oyun adı
- Oyun açıklaması
- Çıkış tarihi
- Geliştirici ve yayıncı bilgileri
- Oyun puanı
- Oyun türleri
- Desteklenen platformlar
- Oyun görselleri

Alınan oyun verileri SQL Server veritabanına aktarılmakta ve web arayüzünde görüntülenmektedir.

API anahtarı uygulama yapılandırması üzerinden kullanılmaktadır. Güvenlik amacıyla API anahtarı kaynak kodunda veya GitHub deposunda paylaşılmamalıdır.

## ⚙️ Kurulum

### Gereksinimler

- .NET 10 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio
- Git

### 1. Repoyu Klonlama

```bash
git clone https://github.com/azratryyk/Oyun-Kesif-Sistemi.git
```

### 2. Proje Klasörüne Girme

```bash
cd Oyun-Kesif-Sistemi
```

### 3. Veritabanı Yapılandırması

SQL Server üzerinde `NeOynasakDB` veritabanı oluşturulmalı ve uygulamanın bağlantı ayarları yapılandırılmalıdır.

### 4. RAWG API Yapılandırması

RAWG API anahtarı uygulamanın yapılandırma dosyasında `RAWG:ApiKey` ayarı üzerinden tanımlanmalıdır.

API anahtarı herkese açık depoya eklenmemelidir.

### 5. Projeyi Çalıştırma

Visual Studio üzerinden proje açılarak çalıştırılabilir.

## 📅 Haftalık İlerleme

### Hafta 1-2: Proje Planlama ve Kurulum

- [x] Proje fikri ve amacı belirlendi.
- [x] Kullanılacak teknolojiler seçildi.
- [x] ASP.NET Core MVC projesi oluşturuldu.
- [x] GitHub repository oluşturuldu.
- [x] Temel proje klasör yapısı hazırlandı.

### Hafta 3: Arayüz Geliştirme

- [x] Ana sayfa tasarlandı.
- [x] Navbar ve sayfa yönlendirmeleri oluşturuldu.
- [x] Oyunlar sayfası geliştirildi.
- [x] Bootstrap ile arayüz düzenlemeleri yapıldı.
- [x] Karanlık ve aydınlık tema üzerinde çalışıldı.
- [x] Oyun kartları ve görselleri eklendi.

### Hafta 4: Veritabanı Tasarımı

- [x] SQL Server üzerinde `NeOynasakDB` oluşturuldu.
- [x] Kullanıcı, oyun, tür ve platform tabloları hazırlandı.
- [x] Oyun-tür ve oyun-platform ilişkileri oluşturuldu.
- [x] Favori ve yorum tabloları hazırlandı.
- [x] Veritabanı ilişkileri SQL sorgularıyla kontrol edildi.

### Hafta 5: Veritabanı Bağlantısı ve Oyun İşlemleri

- [x] Entity Framework Core yapılandırıldı.
- [x] ASP.NET Core MVC projesi SQL Server veritabanına bağlandı.
- [x] Oyunların veritabanından listelenmesi sağlandı.
- [x] Oyun arama ve filtreleme işlemleri geliştirildi.
- [x] Oyun detay sayfası oluşturuldu.

### Hafta 6: RAWG API Entegrasyonu

- [x] RAWG API araştırıldı ve projeye entegre edildi.
- [x] API üzerinden oyun verileri alındı.
- [x] Oyun verileri SQL Server veritabanına aktarıldı.
- [x] Oyun görselleri, türleri ve platformları kaydedildi.
- [x] Oyun puanları veritabanına eklendi.

### Hafta 7: Oyun Detaylarının Geliştirilmesi

- [x] Oyun açıklamaları RAWG API üzerinden alındı.
- [x] Geliştirici ve yayıncı bilgileri eklendi.
- [x] Çıkış tarihi ve RAWG puanı detay sayfasında gösterildi.
- [x] Oyun türleri ve platformları detay sayfasına eklendi.
- [x] Oyun görselleri için galeri alanı oluşturuldu.

### Hafta 8: Kullanıcı ve Favori İşlemleri

- [x] Kullanıcı kayıt ve giriş altyapısı üzerinde çalışıldı.
- [x] Kullanıcıların oyunları favorilerine eklemesi sağlandı.
- [x] Favoriler sayfası geliştirildi.
- [x] Favori işlemleri veritabanı ile ilişkilendirildi.

### Hafta 9: Yorum ve Puanlama Sistemi

- [x] Oyun detay sayfasına yorum alanı eklendi.
- [x] Kullanıcıların oyunlara 1-5 arasında puan vermesi sağlandı.
- [x] Yorumların veritabanına kaydedilmesi sağlandı.
- [x] Yorumlar oyun detay sayfasında listelendi.
- [x] Yorum ve puanlama sistemi test edildi.

### Hafta 10: Kullanıcı Oyun Durumu ve Oyunlarım Sayfası

- [x] Kullanıcıların oyun durumlarını belirleyebilmesi sağlandı.
- [x] "Oynadım", "Oynuyorum" ve "Oynamak İstiyorum" durumları eklendi.
- [x] Kullanıcı oyun durumları için `UserGameStatus` modeli oluşturuldu.
- [x] Oyun durumları SQL Server veritabanına kaydedildi.
- [x] Entity Framework Core üzerinde kullanıcı ve oyun ilişkileri yapılandırıldı.
- [x] Oyun detay sayfasına oyun durumu seçme alanı eklendi.
- [x] Kullanıcıların oyunlarını görüntüleyebileceği "Oyunlarım" sayfası oluşturuldu.
- [x] Oyunlarım sayfasında oyun görselleri, isimleri ve güncelleme tarihleri gösterildi.
- [x] Navbar'a giriş yapan kullanıcılar için "Oyunlarım" bağlantısı eklendi.
- [x] Aydınlık ve karanlık tema görünümü üzerinde düzenlemeler yapıldı.
- [x] Oyun durumu kaydetme ve listeleme işlemleri test edildi.

### Hafta 11: Profil Yönetimi ve Oyun Kataloğunun Genişletilmesi

- [x] Kullanıcı profil sayfası geliştirildi.
- [x] Kullanıcı adı düzenleme özelliği eklendi.
- [x] Profil biyografisi düzenleme özelliği eklendi.
- [x] Profil fotoğrafı yükleme özelliği geliştirildi.
- [x] Profil fotoğrafını görüntüleme ve kaldırma işlemleri eklendi.
- [x] Profil düzenleme işlemleri test edildi.
- [x] RAWG API üzerinden oyun kataloğu 200 oyuna genişletildi.
- [x] Tekrar eden oyunların veritabanına yeniden eklenmesi engellendi.
- [x] RAWG API için oyun arama metodu geliştirildi.
- [x] Valorant ve League of Legends oyunlarının katalogda bulunması kontrol edildi.
- [x] Oyun kataloğu ve profil özellikleri test edildi.

### Hafta 12: Kişiselleştirilmiş Oyun Öneri Sistemi

- [x] Kullanıcıların favori oyunlarından ilgi duydukları türler belirlendi.
- [x] Favori türlerle eşleşen oyunları öneren sistem geliştirildi.
- [x] Öneriler eşleşen tür sayısına göre sıralandı.
- [x] RAWG puanları öneri sıralamasında kullanıldı.
- [x] Kullanıcının favorilerinde bulunan oyunların önerilerde tekrar gösterilmesi engellendi.
- [x] Favorisi olmayan kullanıcılar için yüksek puanlı oyun önerileri eklendi.
- [x] Önerilen oyunların neden seçildiğini açıklayan alan geliştirildi.
- [x] Ana sayfadaki oyun arama özelliği düzeltildi.
- [x] Ana sayfa arayüzü sadeleştirildi.

## 🧪 Test ve Kontroller

- [x] Oyunların veritabanından listelenmesi kontrol edildi.
- [x] Oyun detay sayfaları test edildi.
- [x] RAWG API üzerinden veri aktarımı kontrol edildi.
- [x] Oyun türü ve platform bilgilerinin görüntülenmesi test edildi.
- [x] Oyun görsellerinin görüntülenmesi kontrol edildi.
- [x] Favori işlemleri test edildi.
- [x] Yorum ve puanlama işlemleri test edildi.
- [x] Kullanıcıların oyun durumlarını kaydetmesi test edildi.
- [x] Oyunlarım sayfasında kayıtlı oyunların listelenmesi kontrol edildi.
- [x] Aydınlık ve karanlık tema geçişi kontrol edildi.
- [x] Kişiselleştirilmiş oyun önerileri test edildi.
- [x] Favori oyunların öneri listesinde tekrar gösterilmediği kontrol edildi.
- [x] Öneri kartlarındaki açıklamalar kontrol edildi.
- [x] Favorisi olmayan kullanıcılar için alternatif öneriler kontrol edildi.
- [x] Ana sayfa oyun arama özelliği test edildi.

## 🚧 Geliştirilmesi Planlanan Özellikler

- Oyun etiketlerine göre keşif sistemi.
- Öneri algoritmasının geliştirilmesi.
- Arayüz ve kullanıcı deneyiminin iyileştirilmesi.

## 📌 Proje Durumu

Ne Oynasak? projesi geliştirme aşamasındadır.

Projenin temel web arayüzü, SQL Server veritabanı bağlantısı, RAWG API entegrasyonu, oyun listeleme ve detay sayfaları, favori sistemi, kullanıcı yorum ve puanlama sistemi ile kullanıcı oyun durumu takibi geliştirilmiştir.

Kullanıcılar oyunları durumlarına göre listelerine ekleyebilmekte ve "Oyunlarım" sayfası üzerinden kayıtlı oyunlarını görüntüleyebilmektedir.

Kullanıcı profil yönetimi, profil fotoğrafı yükleme ve düzenleme özellikleri geliştirilmiştir. RAWG API aracılığıyla oyun kataloğu 200 oyuna genişletilmiş, oyunların puan bilgileri güncellenmiştir.

Kişiselleştirilmiş oyun öneri sistemi ile kullanıcıların favori oyunlarının türlerine göre yeni oyunlar önerilmektedir. Öneriler eşleşen tür sayısı ve RAWG puanına göre sıralanmakta, önerilerin neden gösterildiği kullanıcıya açıklanmaktadır. Favorisi bulunmayan kullanıcılar için yüksek puanlı oyun önerileri sunulmaktadır.

Ana sayfa oyun arama özelliği ve kullanıcı arayüzü de geliştirilmiştir.

Geliştirme sürecinde yeni özelliklerin eklenmesi, mevcut sistemlerin iyileştirilmesi ve test çalışmalarının sürdürülmesi hedeflenmektedir.
