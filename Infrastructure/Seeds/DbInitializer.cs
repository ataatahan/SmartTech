using Domain.Entities;
using Infrastructure.Persistance;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Seeds
{
    public static class DbInitializer
    {
        public static void ConfigureAndCheckMigration(this IApplicationBuilder app)
        {
            var context = app
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<AppDbContext>();

            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
        }
        public static async void ConfigureSeedDataAsync(this IApplicationBuilder app)
        {
            var context = app
                .ApplicationServices.CreateAsyncScope()
                .ServiceProvider.GetRequiredService<AppDbContext>();

            //1. Var olan kalem temalı kategori ve ürünleri akıllı ev isimlerine dönüştür

            // Kategori adlarını güncelle
            var categoryNameMap = new Dictionary<string, string>
            {
                ["Tükenmez Kalemler"] = "Akıllı Aydınlatma",
                ["Kurşun Kalemler"] = "Güvenlik & Kamera",
                ["Dolma Kalemler"] = "Akıllı Priz & Enerji",
                ["Promosyon Kalemler"] = "Termostat & Isıtma",
                ["Lüks Kalemler"] = "Akıllı Sensörler"
            };

            var categoriesToRename = context.Categories
                .Where(c => categoryNameMap.Keys.Contains(c.Name))
                .ToList();

            foreach (var category in categoriesToRename)
            {
                var newName = categoryNameMap[category.Name];
                category.Rename(newName);
            }

            if (categoriesToRename.Any())
            {
                context.SaveChanges();
            }

            // Ürün adlarını ve açıklamalarını güncelle
            var productNameMap = new Dictionary<string, (string NewName, string NewDescription)>
            {
                // Akıllı Aydınlatma
                ["Pilot G2 Tükenmez Kalem"] = (
                    "Wi‑Fi Akıllı LED Ampul (Renkli)",
                    "Telefon uygulamasıyla renk, parlaklık ve zamanlayıcı kontrolü sunan akıllı LED ampul."
                ),
                ["Faber-Castell Click Tükenmez Kalem"] = (
                    "Akıllı LED Şerit Aydınlatma",
                    "TV arkası, raf ve koridorlarda atmosfer aydınlatması için ideal Wi‑Fi şerit LED."
                ),
                ["Bic Soft Feel Tükenmez Kalem"] = (
                    "Bluetooth Akıllı Masa Lambası",
                    "Kablosuz kontrol edilebilen, kademeli parlaklık ayarlı akıllı masa lambası."
                ),
                ["Uniball Signo Jel Kalem"] = (
                    "Hareket Sensörlü Akıllı Gece Lambası",
                    "Hareket algıladığında otomatik yanan, gece kullanımı için yumuşak ışıklı lambadır."
                ),
                ["Papermate InkJoy Tükenmez Kalem"] = (
                    "Wi‑Fi Akıllı Tavan Lambası",
                    "Odanın tümünü aydınlatan, sahne modlarıyla çalışan akıllı tavan lambası."
                ),

                // Güvenlik & Kamera
                ["Faber-Castell Grip Kurşun Kalem"] = (
                    "1080p Akıllı Güvenlik Kamerası (Wi‑Fi)",
                    "Gece görüşlü, hareket algılamalı ve uygulama üzerinden izlenebilen güvenlik kamerası."
                ),
                ["Pritt HB Kurşun Kalem"] = (
                    "Kablosuz Kapı/Pencere Sensör Seti",
                    "Kapı ve pencereler için anlık bildirim gönderen kablosuz sensör paketi."
                ),
                ["Maped Kurşun Kalem HB"] = (
                    "Akıllı Hareket Sensörü",
                    "Koridor ve girişlerde hareket algılayarak ışık veya alarm tetikleyen sensör."
                ),
                ["Stabilo EasyGraph Kurşun Kalem"] = (
                    "Akıllı Duman ve Gaz Sensörü",
                    "Duman ve gazı algılayıp telefonunuza uyarı gönderen akıllı güvenlik sensörü."
                ),

                // Akıllı Priz & Enerji
                ["Parker IM Dolma Kalem"] = (
                    "Wi‑Fi Akıllı Priz (Tekli)",
                    "Uzaktan aç/kapa ve zamanlama özellikli, enerji ölçümlü akıllı priz."
                ),
                ["Scrikss Noble 35 Dolma Kalem"] = (
                    "Akıllı Priz 3'lü Grup",
                    "Üçlü grup yapısıyla birden fazla cihazı aynı anda kontrol eden akıllı priz seti."
                ),
                ["Rotring 500 Teknik Kalem"] = (
                    "Enerji Takipli Akıllı Priz",
                    "Gerçek zamanlı tüketim verisi sunan, enerji takip özellikli priz."
                ),
                ["Lamy Safari Dolma Kalem"] = (
                    "USB Çıkışlı Akıllı Uzatma Kablosu",
                    "Dört priz ve USB çıkışlı, aşırı akım korumalı akıllı uzatma kablosu."
                ),
                ["Online Switch Dolma Kalem"] = (
                    "Güneş Enerjili Akıllı Bahçe Lambası",
                    "Güneş enerjisiyle çalışan, uygulamadan zamanlayıcı ayarlanabilen bahçe lambası."
                ),
                ["Pelikan Classic 200 Dolma Kalem"] = (
                    "Akıllı Enerji İzleme Modülü",
                    "Evinizin toplam enerji tüketimini panelden izlemenizi sağlayan akıllı modül."
                ),

                // Termostat & Isıtma
                ["Özel Logo Promosyon Kalem"] = (
                    "Akıllı Oda Termostatı",
                    "Oda sıcaklığını otomatik ayarlayan, uzaktan kontrol edilebilen akıllı termostat."
                ),
                ["Kurum İçi Promosyon Kalemi"] = (
                    "Akıllı Radyatör Vanası",
                    "Radyatör başına ayrı kontrol imkânı sunan programlanabilir vana."
                ),
                ["Lüks Metal Gövdeli Promosyon Kalem"] = (
                    "Kablosuz Isıtma Kontrol Cihazı",
                    "Tüm ısıtma sistemini tek panelden yönetmenizi sağlayan kontrol ünitesi."
                ),
                ["Şirket Tanıtım Kalemi (Promosyon)"] = (
                    "Wi‑Fi Akıllı Klima Kumandası",
                    "Eski tip klimaları bile internete bağlayıp uzaktan yönetmenizi sağlayan kumanda."
                ),
                ["Reklam Ajansı Promosyon Kalemi"] = (
                    "Zaman Ayarlı Akıllı Isıtıcı Prizi",
                    "Isıtıcılar için aç/kapa zamanlayıcı ve güç kontrolü sunan akıllı priz."
                )
            };

            var productsToRename = context.Products
                .Where(p => productNameMap.Keys.Contains(p.Name))
                .ToList();

            foreach (var product in productsToRename)
            {
                var map = productNameMap[product.Name];
                product.UpdateDetails(map.NewName, product.Price, product.Stock, map.NewDescription);
            }

            if (productsToRename.Any())
            {
                context.SaveChanges();
            }

            //2.Kategorileri ekle (akıllı ev temalı) - yalnızca hiç kategori yoksa
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new("Akıllı Aydınlatma"),
                    new("Güvenlik & Kamera"),
                    new("Akıllı Priz & Enerji"),
                    new("Termostat & Isıtma"),
                    new("Akıllı Sensörler")
                };
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            //3. Mevcut ürünlerdeki yazım hatalarını düzelt
            var typoFixMap = new Dictionary<string, (string CorrectName, string? CorrectDescription)>
            {
                ["Kap1/Pencere Sensor Seti"] = ("Kapı/Pencere Akıllı Sensör Seti", "Kapı ve pencerelerin açılıp kapanmasını anlık olarak algılayıp telefonunuza bildirim gönderir."),
                ["Kap1/Pencere Akıllı Sensor Seti"] = ("Kapı/Pencere Akıllı Sensör Seti", "Kapı ve pencerelerin açılıp kapanmasını anlık olarak algılayıp telefonunuza bildirim gönderir."),
                ["Hareket Algılayan Sensor"] = ("Hareket Algılayan Akıllı Sensör", "Koridor ve odalarda hareket algıladığında ışık veya alarm tetikleyebilen Wi‑Fi sensör."),
                ["Ak1ll1 Duman & Gaz Sensr"] = ("Akıllı Duman ve Gaz Sensörü", "Duman ve gaz yoğunluğunu takip ederek hem siren hem de mobil bildirim ile uyarı verir."),
                ["Ak1ll1 Duman & Gaz Sensor"] = ("Akıllı Duman ve Gaz Sensörü", "Duman ve gaz yoğunluğunu takip ederek hem siren hem de mobil bildirim ile uyarı verir."),
                ["S1caklık & Nem Sensor"] = ("Akıllı Ortam Sıcaklık & Nem Sensörü", "Odanın sıcaklık ve nem değerlerini ölçer, otomasyon kurallarıyla ısıtma/soğutmayı tetikler."),
                ["Titre_im & A1kl1k Sensor"] = ("Kablosuz Titreşim ve Açıklık Sensörü", "Kasa, çekmece ve pencerelerde titreşim veya izinsiz açılma algılayan güvenlik sensörü."),
                ["Titre_im & A1kl1k Sensör"] = ("Kablosuz Titreşim ve Açıklık Sensörü", "Kasa, çekmece ve pencerelerde titreşim veya izinsiz açılma algılayan güvenlik sensörü.")
            };

            var productsWithTypos = context.Products
                .Where(p => typoFixMap.Keys.Contains(p.Name))
                .ToList();

            foreach (var product in productsWithTypos)
            {
                var fix = typoFixMap[product.Name];
                product.UpdateDetails(fix.CorrectName, product.Price, product.Stock, fix.CorrectDescription ?? product.Description);
            }

            if (productsWithTypos.Any())
            {
                context.SaveChanges();
            }

            //4. Akıllı Sensörler kategorisi için örnek ürünler ekle
            //   Veritabanında daha önce sensör ürünü yoksa çalışır.
            var sensorCategory = context.Categories
                .FirstOrDefault(c => c.Name == "Akıllı Sensörler");

            if (sensorCategory != null && !context.Products.Any(p => p.CategoryId == sensorCategory.Id))
            {
                var sensors = new List<Product>
                {
                    new Product(
                        name: "Kapı/Pencere Akıllı Sensör Seti",
                        price: 1699m, // ~40 USD * güncel kur
                        stock: 150,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Kapı ve pencerelerin açılıp kapanmasını anlık olarak algılayıp telefonunuza bildirim gönderir."),

                    new Product(
                        name: "Hareket Algılayan Akıllı Sensör",
                        price: 1299m, // ~30 USD * güncel kur
                        stock: 200,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Koridor ve odalarda hareket algıladığında ışık veya alarm tetikleyebilen Wi‑Fi sensör."),

                    new Product(
                        name: "Akıllı Su Kaçağı Sensörü",
                        price: 1499m, // ~35 USD * güncel kur
                        stock: 120,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Mutfak, banyo ve kombi altında su sızıntısı algıladığında anında uyarı veren sensör."),

                    new Product(
                        name: "Akıllı Duman ve Gaz Sensörü",
                        price: 1699m, // ~40 USD * güncel kur
                        stock: 100,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Duman ve gaz yoğunluğunu takip ederek hem siren hem de mobil bildirim ile uyarı verir."),

                    new Product(
                        name: "Akıllı Ortam Sıcaklık & Nem Sensörü",
                        price: 1099m, // ~25 USD * güncel kur
                        stock: 250,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Odanın sıcaklık ve nem değerlerini ölçer, otomasyon kurallarıyla ısıtma/soğutmayı tetikler."),

                    new Product(
                        name: "Kablosuz Titreşim ve Açıklık Sensörü",
                        price: 1199m, // ~28 USD * güncel kur
                        stock: 180,
                        image: "",
                        discount: 1m,
                        isFutured: false,
                        categoryId: sensorCategory.Id,
                        description: "Kasa, çekmece ve pencerelerde titreşim veya izinsiz açılma algılayan güvenlik sensörü.")
                };

                context.Products.AddRange(sensors);
                context.SaveChanges();
            }

        }
        public static async void ConfigureDefaultAdminUserAsync(this IApplicationBuilder app)
        {
            const string adminUser = "Admin";
            const string adminPassword = "SmartTech*123456";

            using var scope = app.ApplicationServices.CreateScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Customer>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            // Gerekli rolleri oluştur
            string[] roles = { "Admin", "Customer", "CorporateCustomer", "Agency" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
            }

            // Admin kullanıcıyı oluştur
            Customer user = await userManager.FindByNameAsync(adminUser);
            if (user is null)
            {
                user = new Customer(adminUser, "admin@admin.com")
                {
                    PhoneNumber = "5511659273",
                    UserName = adminUser,
                };

                var result = await userManager.CreateAsync(user, adminPassword);

                if (!result.Succeeded)
                    throw new Exception("Admin user could not been created.");
            }

            // Admin role ataması (emin olmak için)
            if (!await userManager.IsInRoleAsync(user, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(user, "Admin");
                if (!roleResult.Succeeded)
                    throw new Exception("System have problems with role defination for admin.");
            }
        }
    }
}
