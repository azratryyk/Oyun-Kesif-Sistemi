# 🎮 Ne Oynasak?

**Ne Oynasak?**, kullanıcıların kendilerine uygun oyunları keşfetmesini ve oyunlar hakkında bilgi edinmesini sağlayan web tabanlı bir oyun keşif platformudur.

Kullanıcılar oyunları tür ve platform gibi özelliklere göre inceleyebilecek, oyun detaylarını görüntüleyebilecek, favorilerine ekleyebilecek ve oyunlara puan verip yorum yapabilecektir.

## 🎯 Projenin Özellikleri

- Oyunları keşfetme ve detaylarını görüntüleme
- Oyun arama ve filtreleme
- Tür ve platformlara göre listeleme
- Favori oyunlar
- Oyun durumunu belirleme
- Oyunlara puan verme
- Oyunlara yorum yapma
- Kullanıcı hesabı ve profil
- Karanlık / aydınlık tema
- Kullanıcıya oyun önerme

## 🗂️ Veritabanı

Projede birden fazla ilişkili tablo kullanılacaktır.

Temel tablolar:

- Users
- Games
- Genres
- Platforms
- GameGenres
- GamePlatforms
- Favorites
- Reviews
- GameImages
- Tags
- UserGameStatus

### Veritabanı Çalışmaları

- [x] SQL Server üzerinde `NeOynasakDB` veritabanı oluşturuldu.
- [x] Oyun, tür ve platform tabloları oluşturuldu.
- [x] Oyun-tür ilişkisi için `GameGenres` tablosu oluşturuldu.
- [x] Oyun-platform ilişkisi için `GamePlatforms` tablosu oluşturuldu.
- [x] Kullanıcılar, favoriler ve yorumlar için tablolar oluşturuldu.
- [x] Örnek oyun, tür ve platform verileri eklendi.
- [x] Verileri listelemek ve ilişkileri incelemek için SQL sorguları denendi.

## 📅 Haftalık İlerleme

### Hafta 1-2
- [x] Proje fikri ve tasarımı belirlendi.
- [x] ASP.NET Core MVC projesi oluşturuldu.
- [x] GitHub repository oluşturuldu.

### Hafta 3
- [x] Ana sayfa oluşturuldu.
- [x] Oyunlar sayfası oluşturuldu.
- [x] Navbar oluşturuldu.
- [x] Bootstrap kullanılmaya başlandı.
- [x] Karanlık / aydınlık tema eklendi.
- [x] Oyun kartları geliştirildi.
- [x] Gerçek oyun görselleri eklendi.
- [x] Arama ve filtreleme arayüzü oluşturuldu.

### Hafta 4
- [x] Oyun arama ve filtreleme işlevleri üzerinde çalışıldı.
- [x] Favoriler sayfası oluşturuldu.
- [x] SQL Server veritabanı oluşturuldu.
- [x] Veritabanı tabloları ve ilişkileri üzerinde çalışıldı.
- [x] Örnek oyun verileri eklendi.
- [x] SQL sorguları ile oyun, tür ve platform verileri listelendi.
- [x] Veritabanı yapısı kontrol edildi.

## 🚧 Proje Durumu

**Geliştirme aşamasındadır.**

Frontend altyapısı oluşturulmuş ve SQL Server veritabanı için temel tablolar hazırlanmıştır. Veritabanının web uygulamasına bağlanması, kullanıcı sistemi, kalıcı favoriler, yorumlar, puanlama ve oyun önerileri ilerleyen aşamalarda geliştirilecektir.

## 🛠️ Kullanılan Teknolojiler

- C#
- ASP.NET Core MVC
- HTML
- CSS
- JavaScript
- Bootstrap
- Microsoft SQL Server
- Git ve GitHub

