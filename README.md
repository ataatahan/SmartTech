# SmartTech - Akıllı Ev Ürünleri E-Ticaret Platformu

Modern bir e-ticaret platformu olan SmartTech, akıllı ev ürünlerinin satışını yapan, Clean Architecture prensipleriyle geliştirilmiş bir ASP.NET Core MVC uygulamasıdır.

## 🚀 Özellikler

### Kullanıcı Özellikleri
- ✅ Kullanıcı kayıt ve giriş sistemi (ASP.NET Core Identity)
- ✅ Ürün listeleme, filtreleme ve detay görüntüleme
- ✅ Sepet yönetimi (Oturum ve kalıcı sepet desteği)
- ✅ Sipariş oluşturma ve takibi
- ✅ Profil yönetimi ve adres ekleme/düzenleme
- ✅ Kurumsal müşteri ve bayii başvuru sistemi
- ✅ İletişim formu

### Admin Özellikleri
- ✅ Admin paneli (Area tabanlı)
- ✅ Ürün yönetimi (CRUD işlemleri)
- ✅ Kategori yönetimi
- ✅ Sipariş yönetimi
- ✅ Kullanıcı yönetimi
- ✅ Bayii başvurularını görüntüleme ve onaylama

## 🏗️ Mimari

Proje **Clean Architecture** prensipleriyle geliştirilmiştir ve katmanlı yapıdadır:

```
SmartTech/
├── Domain/           # Domain Layer - Entity'ler, Interface'ler, Domain Logic
├── Application/      # Application Layer - Business Logic, Services, DTOs, Validators
├── Infrastructure/   # Infrastructure Layer - Data Access, DbContext, Repository Implementations
└── UIStoreAppMvc/    # Presentation Layer - Controllers, Views, UI Components
```

### Katman Açıklamaları

- **Domain Layer**: Projenin kalbi. Entity'ler, domain kuralları ve interface'ler burada tanımlanır.
- **Application Layer**: İş mantığı, servisler, DTO'lar ve validasyon kuralları bu katmanda yer alır.
- **Infrastructure Layer**: Veritabanı erişimi, repository implementasyonları ve harici servis entegrasyonları.
- **Presentation Layer**: Kullanıcı arayüzü, controller'lar ve view'lar.

## 🛠️ Teknoloji Stack

### Backend
- **.NET 6.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 6.0**
- **SQL Server**
- **ASP.NET Core Identity** - Kullanıcı yönetimi ve kimlik doğrulama

### Frontend
- **Razor Views**
- **Bootstrap 5**
- **JavaScript/jQuery**
- **Bootstrap Icons**

### Libraries & Tools
- **AutoMapper** - Object mapping
- **FluentValidation** - Validasyon kuralları
- **Unit of Work Pattern** - Veritabanı işlemleri
- **Repository Pattern** - Veri erişim soyutlaması

## 📋 Gereksinimler

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB veya Express yeterli)
- Visual Studio 2022 veya Visual Studio Code
- Git

## 🔧 Kurulum

### 1. Repository'yi Klonlayın

```bash
git clone https://github.com/yourusername/SmartTech.git
cd SmartTech
```

### 2. Veritabanı Bağlantı String'ini Ayarlayın

`UIStoreAppMvc/appsettings.json` dosyasındaki connection string'i kendi SQL Server bilgilerinizle güncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SERVER;Initial Catalog=SmartTechProject;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

### 3. Migration'ları Uygulayın

Proje ilk çalıştırıldığında otomatik olarak migration'lar uygulanacaktır. Manuel olarak uygulamak isterseniz:

```bash
cd UIStoreAppMvc
dotnet ef database update
```

### 4. Projeyi Çalıştırın

```bash
cd UIStoreAppMvc
dotnet run
```

Veya Visual Studio'da `UIStoreAppMvc` projesini başlangıç projesi olarak ayarlayıp F5 ile çalıştırabilirsiniz.

Tarayıcınızda `https://localhost:5001` (veya gösterilen port) adresine gidin.

## 👤 Varsayılan Kullanıcılar

Proje ilk çalıştırıldığında otomatik olarak bir admin kullanıcısı oluşturulur. Admin paneline erişmek için:

- **URL**: `/Account/AdminLogin`
- **Username**: `Admin`
- **Email**: `admin@admin.com`
- **Şifre**: `SmartTech*123456`

**Not**: Admin bilgileri `Infrastructure/Seeds/DbInitializer.cs` dosyasında tanımlanmıştır. Güvenlik için production ortamında mutlaka değiştirin!

## 📁 Proje Yapısı

```
SmartTech/
├── Domain/
│   ├── Entities/          # Domain entity'leri
│   ├── Interfaces/        # Repository interface'leri
│   ├── Enums/            # Enum tanımlamaları
│   ├── Exceptions/       # Domain exception'ları
│   └── UnitOfWorks/      # UnitOfWork interface'i
│
├── Application/
│   ├── DTOs/             # Data Transfer Objects
│   ├── Interfaces/       # Service interface'leri
│   ├── Services/         # Business logic servisleri
│   ├── Validators/       # FluentValidation validators
│   ├── Mappers/          # AutoMapper profilleri
│   └── Exceptions/       # Application exception'ları
│
├── Infrastructure/
│   ├── Persistance/      # DbContext ve Repository implementations
│   ├── UnitOfWorks/      # UnitOfWork implementation
│   ├── DependencyInjection/ # DI registration
│   └── Seeds/            # Veritabanı seed data
│
└── UIStoreAppMvc/
    ├── Areas/
    │   └── Admin/        # Admin paneli
    ├── Controllers/      # MVC Controllers
    ├── Views/            # Razor Views
    ├── Models/           # ViewModels
    └── wwwroot/          # Static files (CSS, JS, Images)
```

## 🔐 Rol Sistemi

Proje şu rollerle çalışır:

- **Customer**: Normal müşteri
- **CorporateCustomer**: Kurumsal müşteri
- **Agency**: Bayii
- **Admin**: Yönetici

## 🛒 Sepet Sistemi

Uygulama iki tür sepet desteği sunar:

1. **Session Cart**: Giriş yapmamış kullanıcılar için oturum tabanlı sepet
2. **Database Cart**: Giriş yapmış kullanıcılar için veritabanı tabanlı kalıcı sepet

Kullanıcı giriş yaptığında, session sepeti otomatik olarak veritabanı sepetine aktarılır.

## 📝 Önemli Notlar

- Migration'lar `UIStoreAppMvc` projesinde tutulmaktadır
- Veritabanı ilk çalıştırmada otomatik oluşturulur
- Seed data (kategori, ürün vb.) otomatik eklenir
- Admin kullanıcısı ilk çalıştırmada otomatik oluşturulur

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Branch'inizi push edin (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 📧 İletişim

Sorularınız için issue açabilirsiniz.

---

## ⚠️ Önemli Güvenlik Notları

- **Connection String**: `appsettings.json` dosyasındaki connection string'i kendi veritabanı bilgilerinizle güncelleyin.
- **Admin Bilgileri**: Production ortamında mutlaka admin kullanıcı adı ve şifresini `Infrastructure/Seeds/DbInitializer.cs` dosyasından değiştirin.
- **Hassas Bilgiler**: Bu proje eğitim ve portfolyo amaçlı geliştirilmiştir. Production ortamında kullanmadan önce güvenlik testleri yapılmalıdır.

