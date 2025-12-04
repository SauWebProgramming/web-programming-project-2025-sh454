# 🚀 SecondHandTrade - İkinci El Eşya Satış Platformu

!

Bu proje, **ASP.NET Core 8 MVC** platformunda, yüksek mimari kalitede, tüm zorunlu üniversite (ISE309) gereksinimlerini ve genişletilmiş bonus özellikleri karşılayacak şekilde geliştirilmiştir. Projenin temel amacı, kullanıcıların ikinci el ürünlerini güvenli ve kolay bir şekilde listeleyebildiği bir platform sunmaktır.

---

## 👨‍💻 Projenin Geliştiricisi

**Shahryar Hayati**

---

## 💎 ÖZELLİKLER & TEMEL TEKNİK GEREKSİNİMLER

Proje, **Temiz Kod (Clean Code)** prensiplerine uygun olarak katmanlı mimari ile tasarlanmıştır.

### 1. ⚙️ Platform ve Mimari

* **Platform:** **ASP.NET Core 8 MVC** mimarisi kullanılmıştır.
* **Kimlik (Identity):** **ASP.NET Core Identity** (Kayıt, Giriş, Şifre sıfırlama, Email doğrulama) uygulanmıştır.
* **Yetkilendirme:** **Rol bazlı yetkilendirme** (→ **Admin** ve **User** rolleri) eksiksizdir.
* **Veritabanı:** **Entity Framework Core Code-First** yaklaşımı ve **Migrations** kullanılmıştır.
* **DI (Bağımlılık Enjeksiyonu):** Tüm servisler ve repository'ler **Scoped** olarak enjekte edilmiştir.

### 2. 🧱 Mimari Kalıplar

* **Repository Pattern:** Genel CRUD işlemleri için **Generic Repository** yapısı kurulmuştur.
* **Özel Repository'ler:** `ProductRepository` ve `CategoryRepository` gibi Entity'lere özel ek metotlar tanımlanmıştır.
* **ViewModel (DTO):** View'lara veri taşımak için **ViewModel** kullanımı zorunludur.
* **Doğrulama:** **Data Annotations** ile kapsamlı doğrulama ve **Tag Helpers** ile hata mesajı gösterimi.

### 3. 🖼️ Arayüz ve Kullanılabilirlik

* **Tasarım:** **Bootstrap 5** ile responsive, modern kart tasarımı.
* **Servisler:** **Resim yükleme** & eski resmi silme (`IImageService` ile `wwwroot/images/products` klasörü yönetimi).
* **Geri Bildirim:** **TempData** ile başarılı/uyarı mesajları.

---

## 👑 ADMIN PANELİ İŞLEVLERİ

(Sadece **Admin** rolüne sahip kullanıcılar bu işlevlere erişebilir.)

* **Kategori Yönetimi:** Kategori **CRUD** (Ekle/Düzenle/Sil/Listele) işlemleri.
* **Ürün Yönetimi:** **Tüm** ürünleri görüntüleme, değiştirme ve silme imkânı.
* **Kullanıcı Yönetimi:** **Tüm** kullanıcıları görüntüleme, bilgilerini değiştirme, silme ve onlara farklı **roller verme** imkânı.

---

## 👤 KULLANICI İŞLEVLERİ

* **İlan Yönetimi:** Kullanıcılar kendi ürünlerini **ekle**, **düzenle** ve **sil** yetkisine sahiptir.
* **İlan Oluşturma:** Resim yükleyerek ürün ilanı oluşturma.
* **Listeleme:** Ana sayfada **tüm aktif ürünleri** kartlarla görüntüleme.
* **Özel Sayfa:** Kendi ilanlarım sayfası.

---

## 🎁 BONUS & EKSTRA ÖZELLİKLER

Projenin akademik kalitesini ve işlevselliğini artıran ek geliştirmeler:

| Özellik Adı | Açıklama | Uygulama |
| :--- | :--- | :--- |
| **Arama & Filtreleme** | Ürün başlığına göre arama ve kategori bazlı filtreleme işlevi (`Home/Search`). | **Genişletilmiş CRUD** |
| **Gelişmiş Detay** | Ürün detay sayfası (`Home/Details`). | **Genişletilmiş CRUD** |
| **Kod Temizliği** | **StringExtensions** ile açıklama metni kısaltma (truncate) ve **ImageService** gibi temiz yardımcı sınıflar. | **Clean Code** |
| **Veritabanı Başlangıcı** | 5 adet hazır kategori (**Elektronik, Ev Eşyası, Giyim, Kitap, Spor**) **seed data** olarak eklenmiştir. | **EF Core Seed** |
| **Otomatik Admin** | Uygulama ilk çalıştığında otomatik olarak **Admin hesabı seed** edilir. | **EF Core Seed** |

---

## 🔑 VARSAYILAN GİRİŞ BİLGİLERİ

Projeyi test etmek için kullanılabilecek otomatik oluşturulmuş yönetici hesabı:

| Rol | E-posta | Şifre |
| :--- | :--- | :--- |
| **Admin** | `admin@secondhand.com` | **Admin123!** |

*Not: Normal kullanıcılar kendileri kayıt olarak oluşturulabilir.*

---

## ⚙️ PROJEYİ ÇALIŞTIRMA TALİMATLARI

Projeyi çalıştırmadan önce **MS SQL Server LocalDB** kurulu olmalıdır.

### 1. Veritabanı Kurulumu ve Güncellemesi

Projenin kök dizininde (yani `.csproj` dosyasının olduğu yerde) terminali açın ve aşağıdaki komutları sırasıyla çalıştırın. Bu komutlar, projenin **Code-First** gereksinimini yerine getirir ve **Admin hesabını** ile **kategorileri** otomatik oluşturur.

```bash
# Identity sayfalarını ekler (Scaffolding)
dotnet aspnet-codegenerator identity -dc IkinciElSatisPlatformu.Data.ApplicationDbContext --files "..." 

# Veritabanını oluşturur ve günceller (Tüm Seed Data'ları içerir)
dotnet ef database update

dotnet run

### 2. Veritabanı Kurulumu ve Güncellemesi (Migrations)

Projenin kök dizininde (yani `.csproj` dosyasının olduğu yerde) terminali açın ve aşağıdaki komutları sırasıyla çalıştırın. Bu komutlar, projenizin tüm tablolarını, ilişkilerini, **Admin hesabını** ve **hazır kategorileri** oluşturacaktır.

```bash
# Eğer Identity Scaffolding yapılmadıysa
dotnet aspnet-codegenerator identity -dc IkinciElSatisPlatformu.Data.ApplicationDbContext --files "..." 

# Veritabanını oluşturur ve günceller (Tüm Seed Data'ları içerir)
dotnet ef database update
