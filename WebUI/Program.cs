using Business;
using Microsoft.EntityFrameworkCore;
using Data.Contexts;
using WebUI.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddBusiness(builder.Configuration);

// --- SEPET / SESSION AYARLARI ---
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// --- EKSİK TABLO VE SÜTUNLARI OTOMATİK OLUŞTURMA KODU ---
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<ShopContext>();

        // 1. Orders Tablosu
        string patchOrdersSql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
            BEGIN
                CREATE TABLE [Orders] (
                    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [AppUserId] nvarchar(450) NOT NULL,
                    [OrderDate] datetime2 NOT NULL,
                    [TotalAmount] decimal(18,2) NOT NULL,
                    [OrderStatus] nvarchar(max) NOT NULL,
                    [FullName] nvarchar(max) NOT NULL,
                    [PhoneNumber] nvarchar(max) NOT NULL,
                    [City] nvarchar(max) NOT NULL,
                    [Address] nvarchar(max) NOT NULL,
                    [Active] bit NOT NULL DEFAULT 1,
                    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                    [Deleted] bit NOT NULL DEFAULT 0
                );
            END";

        // 2. OrderItems Tablosu
        string patchOrderItemsSql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderItems')
            BEGIN
                CREATE TABLE [OrderItems] (
                    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [OrderId] int NOT NULL,
                    [ProductId] int NOT NULL,
                    [ProductName] nvarchar(max) NOT NULL,
                    [ImageUrl] nvarchar(max) NULL,
                    [Price] decimal(18,2) NOT NULL,
                    [Quantity] int NOT NULL,
                    [Active] bit NOT NULL DEFAULT 1,
                    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                    [Deleted] bit NOT NULL DEFAULT 0
                );
            END";

        // 3. PRODUCTFEATURES (ÜRÜN ÖZELLİKLERİ) TABLOSU
        string patchProductFeaturesSql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductFeatures')
            BEGIN
                CREATE TABLE [ProductFeatures] (
                    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [ProductId] int NOT NULL,
                    [Name] nvarchar(max) NOT NULL,
                    [Value] nvarchar(max) NOT NULL,
                    [DisplayOrder] int NOT NULL DEFAULT 1,
                    [Active] bit NOT NULL DEFAULT 1,
                    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                    [Deleted] bit NOT NULL DEFAULT 0
                );
            END";

        // 4. 🎯 PRODUCTREVIEWS (ÜRÜN YORUMLARI) TABLOSU
        string patchReviewsSql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ProductReviews')
            BEGIN
                CREATE TABLE [ProductReviews] (
                    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [ProductId] int NOT NULL,
                    [AppUserId] nvarchar(450) NOT NULL,
                    [UserName] nvarchar(max) NOT NULL,
                    [Rating] int NOT NULL,
                    [Comment] nvarchar(max) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
                    [Active] bit NOT NULL DEFAULT 1,
                    [Deleted] bit NOT NULL DEFAULT 0
                );
            END";

        context.Database.ExecuteSqlRaw(patchOrdersSql);
        context.Database.ExecuteSqlRaw(patchOrderItemsSql);
        context.Database.ExecuteSqlRaw(patchProductFeaturesSql);
        context.Database.ExecuteSqlRaw(patchReviewsSql);

        // Otomatik Veri Tohumlama (Seed)
        await DbSeeder.SeedProductsAsync(context);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Başlangıç İşlemleri Uyarısı: " + ex.Message);
    }
}
// ----------------------------------------------------------------------------------

app.Run();