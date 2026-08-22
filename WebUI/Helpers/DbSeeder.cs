using Microsoft.EntityFrameworkCore;
using Data.Contexts;
using Core.Concretes.Entities;

namespace WebUI.Helpers
{
    public static class DbSeeder
    {
        public static async Task SeedProductsAsync(ShopContext context)
        {
            // Eski ürünleri temizleyip çoklu resimli yeni ürünleri yüklüyoruz
            var existingProducts = await context.Products.Include(p => p.Images).ToListAsync();
            var orderedProductIds = await context.OrderItems.Select(o => o.ProductId).ToListAsync();

            var productsToDelete = existingProducts.Where(p => !orderedProductIds.Contains(p.Id)).ToList();
            if (productsToDelete.Any())
            {
                foreach (var p in productsToDelete)
                {
                    context.ProductImages.RemoveRange(p.Images);
                }
                context.Products.RemoveRange(productsToDelete);
                await context.SaveChangesAsync();
            }

            // 1. KATEGORİLER
            var categoryNames = new[] { "Telefon", "Bilgisayar", "Tablet", "Akıllı Saat", "Power Bank" };
            foreach (var name in categoryNames)
            {
                if (!await context.Categories.AnyAsync(c => c.Name == name))
                {
                    context.Categories.Add(new Category { Name = name });
                }
            }
            await context.SaveChangesAsync();

            var catPhone = await context.Categories.FirstAsync(c => c.Name == "Telefon");
            var catPC = await context.Categories.FirstAsync(c => c.Name == "Bilgisayar");
            var catTab = await context.Categories.FirstAsync(c => c.Name == "Tablet");
            var catWatch = await context.Categories.FirstAsync(c => c.Name == "Akıllı Saat");
            var catPB = await context.Categories.FirstAsync(c => c.Name == "Power Bank");

            // 2. MARKALAR
            var brandNames = new[] { "Apple", "Samsung", "Xiaomi", "Asus", "Lenovo", "Dell", "HP", "Anker", "Baseus", "Huawei", "Diğer" };
            foreach (var bName in brandNames)
            {
                if (!await context.Brands.AnyAsync(b => b.Name == bName))
                {
                    context.Brands.Add(new Brand { Name = bName });
                }
            }
            await context.SaveChangesAsync();
            var allBrands = await context.Brands.ToListAsync();

            Brand GetBrand(string productName)
            {
                if (productName.Contains("Apple") || productName.Contains("iPhone") || productName.Contains("MacBook") || productName.Contains("iPad"))
                    return allBrands.First(b => b.Name == "Apple");
                if (productName.Contains("Samsung") || productName.Contains("Galaxy"))
                    return allBrands.First(b => b.Name == "Samsung");
                if (productName.Contains("Xiaomi") || productName.Contains("Redmi") || productName.Contains("POCO"))
                    return allBrands.First(b => b.Name == "Xiaomi");
                if (productName.Contains("Asus")) return allBrands.First(b => b.Name == "Asus");
                if (productName.Contains("Lenovo")) return allBrands.First(b => b.Name == "Lenovo");
                if (productName.Contains("Dell")) return allBrands.First(b => b.Name == "Dell");
                if (productName.Contains("HP")) return allBrands.First(b => b.Name == "HP");
                if (productName.Contains("Anker")) return allBrands.First(b => b.Name == "Anker");
                if (productName.Contains("Baseus")) return allBrands.First(b => b.Name == "Baseus");
                if (productName.Contains("Huawei")) return allBrands.First(b => b.Name == "Huawei");
                return allBrands.First(b => b.Name == "Diğer");
            }

            var store = await context.Stores.FirstOrDefaultAsync() ?? new Store
            {
                AppUserId = "system",
                StoreName = "Tekno Mağaza",
                TaxNumber = "1234567890",
                TaxOffice = "Merkez",
                ContactPhone = "05551112233",
                ContactEmail = "info@teknomarket.com"
            };
            if (store.Id == 0) { context.Stores.Add(store); await context.SaveChangesAsync(); }

            // 📱 ÇOKLU TELEFON GÖRSELLERİ
            var phoneImgs = new[]
            {
                "https://images.unsplash.com/photo-1510557880182-3d4d3cba35a5?w=600",
                "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=600",
                "https://images.unsplash.com/photo-1598327105666-5b89351aff97?w=600",
                "https://images.unsplash.com/photo-1565849904461-04a58ad377e0?w=600"
            };

            // 💻 ÇOKLU BİLGİSAYAR GÖRSELLERİ
            var laptopImgs = new[]
            {
                "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=600",
                "https://images.unsplash.com/photo-1603302576837-37561b2e2302?w=600",
                "https://images.unsplash.com/photo-1588872657578-7efd1f1555ed?w=600",
                "https://images.unsplash.com/photo-1525547719571-a2d4ac8945e2?w=600"
            };

            // 📲 ÇOKLU TABLET GÖRSELLERİ
            var tabletImgs = new[]
            {
                "https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=600",
                "https://images.unsplash.com/photo-1561154464-82e9adf32764?w=600",
                "https://images.unsplash.com/photo-1585790050230-5dd28404ccb9?w=600"
            };

            // ⌚ ÇOKLU AKILLI SAAT GÖRSELLERİ
            var watchImgs = new[]
            {
                "https://images.unsplash.com/photo-1434493789847-2f02dc6ca35d?w=600",
                "https://images.unsplash.com/photo-1508685096489-7aacd43bd3b1?w=600",
                "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=600"
            };

            // 🔋 ÇOKLU POWER BANK GÖRSELLERİ
            var pbImgs = new[]
            {
                "https://images.unsplash.com/photo-1609592424109-dd9892f1b177?w=600",
                "https://images.unsplash.com/photo-1583863788434-e58a36330cf0?w=600"
            };

            var random = new Random(12345);
            var productsToAdd = new List<Product>();
            int skuCounter = 5000;

            // 🎯 1. TELEFONLAR (Her ürüne 3 resim ekliyoruz)
            var phones = new[] { "iPhone 15 Pro Max 256GB", "iPhone 15 Pro 128GB", "iPhone 14 128GB", "Samsung Galaxy S24 Ultra", "Samsung Galaxy S23 FE", "Samsung Galaxy A54", "Xiaomi 14 Pro 512GB", "Xiaomi 13T Pro", "POCO X6 Pro 5G", "Huawei P60 Pro" };
            for (int i = 0; i < 30; i++)
            {
                var pName = $"{phones[i % phones.Length]} {(i % 2 == 0 ? "(Siyah)" : "(Gümüş)")}";
                var p = new Product
                {
                    Name = pName,
                    Description = $"{pName} - Yüksek performanslı akıllı telefon. Akıcı AMOLED ekran, güçlü kamera ve uzun pil ömrü.",
                    Price = random.Next(18900, 82900),
                    Stock = random.Next(5, 30),
                    SKU = $"TEL-{skuCounter++}",
                    CategoryId = catPhone.Id,
                    BrandId = GetBrand(pName).Id,
                    StoreId = store.Id
                };
                // 3 FARKLI RESİM EKLENİYOR
                p.Images.Add(new ProductImage { ImageUrl = phoneImgs[i % phoneImgs.Length], DisplayOrder = 1 });
                p.Images.Add(new ProductImage { ImageUrl = phoneImgs[(i + 1) % phoneImgs.Length], DisplayOrder = 2 });
                p.Images.Add(new ProductImage { ImageUrl = phoneImgs[(i + 2) % phoneImgs.Length], DisplayOrder = 3 });
                productsToAdd.Add(p);
            }

            // 🎯 2. BİLGİSAYARLAR (Her ürüne 3 resim)
            var laptops = new[] { "Apple MacBook Pro M3 14\"", "Apple MacBook Air M2 13\"", "Asus ROG Strix G16 Gaming Laptop", "Asus TUF Gaming A15", "Lenovo Legion Pro 5", "Lenovo IdeaPad Gaming 3", "Dell XPS 15 OLED Laptop", "HP Victus 16 Laptop" };
            for (int i = 0; i < 30; i++)
            {
                var pName = $"{laptops[i % laptops.Length]} {(i % 2 == 0 ? "16GB RAM / 512GB SSD" : "32GB RAM / 1TB SSD")}";
                var p = new Product
                {
                    Name = pName,
                    Description = $"{pName} - İş, yazılım ve yüksek grafikli oyunlar için özel olarak geliştirilmiş dizüstü bilgisayar.",
                    Price = random.Next(24900, 115000),
                    Stock = random.Next(3, 20),
                    SKU = $"PC-{skuCounter++}",
                    CategoryId = catPC.Id,
                    BrandId = GetBrand(pName).Id,
                    StoreId = store.Id
                };
                p.Images.Add(new ProductImage { ImageUrl = laptopImgs[i % laptopImgs.Length], DisplayOrder = 1 });
                p.Images.Add(new ProductImage { ImageUrl = laptopImgs[(i + 1) % laptopImgs.Length], DisplayOrder = 2 });
                p.Images.Add(new ProductImage { ImageUrl = laptopImgs[(i + 2) % laptopImgs.Length], DisplayOrder = 3 });
                productsToAdd.Add(p);
            }

            // 🎯 3. TABLETLER (Her ürüne 3 resim)
            var tablets = new[] { "Apple iPad Pro 11\" M2 128GB", "Apple iPad Air 5. Nesil 64GB", "Apple iPad 10. Nesil 10.9\"", "Samsung Galaxy Tab S9 Ultra", "Samsung Galaxy Tab S9 FE", "Xiaomi Pad 6 11\" 256GB" };
            for (int i = 0; i < 30; i++)
            {
                var pName = $"{tablets[i % tablets.Length]} {(i % 2 == 0 ? "Wi-Fi" : "Wi-Fi + Cellular 5G")}";
                var p = new Product
                {
                    Name = pName,
                    Description = $"{pName} - Çizim yapın, ders çalışın ve film izleyin. Ultra ince hafif tasarım.",
                    Price = random.Next(5900, 48000),
                    Stock = random.Next(6, 25),
                    SKU = $"TAB-{skuCounter++}",
                    CategoryId = catTab.Id,
                    BrandId = GetBrand(pName).Id,
                    StoreId = store.Id
                };
                p.Images.Add(new ProductImage { ImageUrl = tabletImgs[i % tabletImgs.Length], DisplayOrder = 1 });
                p.Images.Add(new ProductImage { ImageUrl = tabletImgs[(i + 1) % tabletImgs.Length], DisplayOrder = 2 });
                p.Images.Add(new ProductImage { ImageUrl = tabletImgs[(i + 2) % tabletImgs.Length], DisplayOrder = 3 });
                productsToAdd.Add(p);
            }

            // 🎯 4. AKILLI SAATLER (Her ürüne 3 resim)
            var watches = new[] { "Apple Watch Ultra 2 Titanyum 49mm", "Apple Watch Series 9 45mm", "Apple Watch SE 2. Nesil", "Samsung Galaxy Watch 6 Classic 47mm", "Samsung Galaxy Watch 6 44mm", "Huawei Watch GT 4 46mm" };
            for (int i = 0; i < 30; i++)
            {
                var pName = $"{watches[i % watches.Length]} {(i % 2 == 0 ? "Silikon Kordon" : "Çelik Kordon")}";
                var p = new Product
                {
                    Name = pName,
                    Description = $"{pName} - Sağlık ve spor takibi yapan, suya dayanıklı akıllı saat.",
                    Price = random.Next(2500, 31900),
                    Stock = random.Next(10, 40),
                    SKU = $"SAT-{skuCounter++}",
                    CategoryId = catWatch.Id,
                    BrandId = GetBrand(pName).Id,
                    StoreId = store.Id
                };
                p.Images.Add(new ProductImage { ImageUrl = watchImgs[i % watchImgs.Length], DisplayOrder = 1 });
                p.Images.Add(new ProductImage { ImageUrl = watchImgs[(i + 1) % watchImgs.Length], DisplayOrder = 2 });
                p.Images.Add(new ProductImage { ImageUrl = watchImgs[(i + 2) % watchImgs.Length], DisplayOrder = 3 });
                productsToAdd.Add(p);
            }

            // 🎯 5. POWER BANK (Her ürüne 2 resim)
            var pbs = new[] { "Anker 737 24.000mAh 140W Hızlı Şarj PowerBank", "Anker 525 20.000mAh Taşınabilir Şarj Cihazı", "Anker MagGo 10.000mAh Magsafe Kablosuz", "Xiaomi 50W Power Bank 20.000mAh", "Baseus Blade 100W 20.000mAh Dijital Ekranlı PowerBank", "Baseus Bipow 30.000mAh 20W" };
            for (int i = 0; i < 30; i++)
            {
                var pName = $"{pbs[i % pbs.Length]} {(i % 2 == 0 ? "(Siyah)" : "(Beyaz)")}";
                var p = new Product
                {
                    Name = pName,
                    Description = $"{pName} - Telefon, tablet ve bilgisayarlarınızı hızlı şarj eden yüksek kapasiteli taşınabilir pil.",
                    Price = random.Next(590, 4500),
                    Stock = random.Next(15, 60),
                    SKU = $"PB-{skuCounter++}",
                    CategoryId = catPB.Id,
                    BrandId = GetBrand(pName).Id,
                    StoreId = store.Id
                };
                p.Images.Add(new ProductImage { ImageUrl = pbImgs[i % pbImgs.Length], DisplayOrder = 1 });
                p.Images.Add(new ProductImage { ImageUrl = pbImgs[(i + 1) % pbImgs.Length], DisplayOrder = 2 });
                productsToAdd.Add(p);
            }

            context.Products.AddRange(productsToAdd);
            await context.SaveChangesAsync();
        }
    }
}