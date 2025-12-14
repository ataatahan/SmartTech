using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.IsDeleted)
                .HasDefaultValue(false);

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // veya Cascade

            builder.HasMany(p => p.Images)
                .WithOne(i => i.Product)
                .HasForeignKey(i => i.ProductId);

            builder.Property(p => p.Discount).HasPrecision(18, 2);

            builder.HasOne(p => p.Detail)
                   .WithOne(d => d.Product)
                   .HasForeignKey<ProductDetail>(d => d.ProductId);


            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            
            builder.HasData(
                new Product("Wi-Fi Akıllı LED Ampul (Renkli)", 129.90m, 100, 1, "Telefon uygulamasıyla renk, parlaklık ve zamanlayıcı kontrolü sunan akıllı LED ampul.") 
                { 
                    Id = 1,
                    CreatedDate = seedDate,
                    IsDeleted = false
                },
                new Product("1080p Akıllı Güvenlik Kamerası (Wi-Fi)", 599.00m, 50, 2, "Gece görüşlü, hareket algılamalı ve uygulama üzerinden izlenebilen güvenlik kamerası.") 
                { 
                    Id = 2,
                    CreatedDate = seedDate,
                    IsDeleted = false
                },
                new Product("Wi-Fi Akıllı Priz (Tekli)", 279.00m, 75, 3, "Uzaktan aç/kapa ve zamanlama özellikli, enerji ölçümlü akıllı priz.") 
                { 
                    Id = 3,
                    CreatedDate = seedDate,
                    IsDeleted = false
                }
            );

        }
    }
}
