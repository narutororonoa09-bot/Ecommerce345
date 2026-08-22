using Microsoft.AspNetCore.Mvc;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebUI.Models;

namespace WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ShopContext _context;

        public HomeController(ShopContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? q, int? categoryId, int? brandId, decimal? minPrice, decimal? maxPrice, string? sortBy)
        {
            // Dropdown'lara Markaları ve Kategorileri eksiksiz gönderiyoruz
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Brands = _context.Brands.Where(b => b.Name != "Diğer").ToList();

            ViewBag.SearchQuery = q;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedBrand = brandId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortBy = sortBy;

            var query = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .AsQueryable();

            bool isFiltered = false;

            // 1. Kelime Arama
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(p => p.Name.Contains(q) || (p.Description != null && p.Description.Contains(q)));
                isFiltered = true;
            }

            // 2. Kategori Filtresi
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
                isFiltered = true;
            }

            // 3. Marka Filtresi
            if (brandId.HasValue && brandId.Value > 0)
            {
                query = query.Where(p => p.BrandId == brandId.Value);
                isFiltered = true;
            }

            // 4. Fiyat Aralığı
            if (minPrice.HasValue && minPrice.Value > 0)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
                isFiltered = true;
            }
            if (maxPrice.HasValue && maxPrice.Value > 0)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
                isFiltered = true;
            }

            // 5. Sıralama
            if (sortBy == "price_asc") query = query.OrderBy(p => p.Price);
            else if (sortBy == "price_desc") query = query.OrderByDescending(p => p.Price);
            else query = query.OrderByDescending(p => p.Id);

            ViewBag.IsFiltered = isFiltered;

            List<Core.Concretes.Entities.Product> products = new List<Core.Concretes.Entities.Product>();

            // 🎯 FİLTRE YOKSA: HER KATEGORİDEN 2'ŞER TANE ÜRÜN ALIP KARMA VİTRİN SUNUYORUZ (10 Ürün)
            if (!isFiltered)
            {
                var catIds = _context.Categories.Select(c => c.Id).ToList();
                foreach (var catId in catIds)
                {
                    var catProducts = _context.Products
                        .Include(p => p.Images)
                        .Include(p => p.Category)
                        .Include(p => p.Brand)
                        .Where(p => p.CategoryId == catId)
                        .Take(2)
                        .ToList();

                    products.AddRange(catProducts);
                }
            }
            else
            {
                products = query.ToList();
            }

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}