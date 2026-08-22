using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Data.Contexts;
using Core.Concretes.Entities;
using WebUI.Models;

namespace WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductController : Controller
    {
        private readonly ShopContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<AppUser> _userManager;

        public AdminProductController(
            ShopContext context,
            IWebHostEnvironment webHostEnvironment,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var brand = _context.Brands.FirstOrDefault() ?? new Brand { Name = "Genel Marka" };
                if (brand.Id == 0) { _context.Brands.Add(brand); await _context.SaveChangesAsync(); }

                var userId = _userManager.GetUserId(User);
                var store = _context.Stores.FirstOrDefault(s => s.AppUserId == userId) ?? _context.Stores.FirstOrDefault();
                if (store == null)
                {
                    store = new Store { AppUserId = userId ?? "", StoreName = "Ana Mağaza", TaxNumber = "1111111111", TaxOffice = "Merkez", ContactPhone = "05555555555", ContactEmail = "magaza@email.com" };
                    _context.Stores.Add(store);
                    await _context.SaveChangesAsync();
                }

                var product = new Product
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    Stock = model.Stock,
                    SKU = model.SKU,
                    CategoryId = model.CategoryId,
                    BrandId = brand.Id,
                    StoreId = store.Id
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    int order = 1;
                    foreach (var file in model.ImageFiles)
                    {
                        if (file.Length > 0)
                        {
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            _context.ProductImages.Add(new ProductImage
                            {
                                ProductId = product.Id,
                                ImageUrl = "/uploads/" + uniqueFileName,
                                DisplayOrder = order++
                            });
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name");
            return View(model);
        }

        // GET: /AdminProduct/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Features)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();

            var model = new ProductEditViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                SKU = product.SKU,
                CategoryId = product.CategoryId,
                ExistingImages = product.Images.Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl
                }).ToList(),
                Ram = product.Features.FirstOrDefault(f => f.Name == "RAM")?.Value,
                Storage = product.Features.FirstOrDefault(f => f.Name == "Depolama")?.Value,
                Cpu = product.Features.FirstOrDefault(f => f.Name == "İşlemci")?.Value,
                Screen = product.Features.FirstOrDefault(f => f.Name == "Ekran")?.Value,
                Battery = product.Features.FirstOrDefault(f => f.Name == "Batarya")?.Value,
                BatteryLife = product.Features.FirstOrDefault(f => f.Name == "Pil Ömrü")?.Value,
                Dimensions = product.Features.FirstOrDefault(f => f.Name == "Boyutlar")?.Value,
                Warranty = product.Features.FirstOrDefault(f => f.Name == "Garanti")?.Value
            };

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", product.CategoryId);
            return View(model);
        }

        // POST: /AdminProduct/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Features)
                    .FirstOrDefaultAsync(p => p.Id == model.Id);

                if (product == null) return NotFound();

                product.Name = model.Name;
                product.Description = model.Description;
                product.Price = model.Price;
                product.Stock = model.Stock;
                product.SKU = model.SKU;
                product.CategoryId = model.CategoryId;

                SetOrUpdateFeature(product, "RAM", model.Ram);
                SetOrUpdateFeature(product, "Depolama", model.Storage);
                SetOrUpdateFeature(product, "İşlemci", model.Cpu);
                SetOrUpdateFeature(product, "Ekran", model.Screen);
                SetOrUpdateFeature(product, "Batarya", model.Battery);
                SetOrUpdateFeature(product, "Pil Ömrü", model.BatteryLife);
                SetOrUpdateFeature(product, "Boyutlar", model.Dimensions);
                SetOrUpdateFeature(product, "Garanti", model.Warranty);

                // YENİ EKLENEN ÇOKLU RESİMLERİ KAYDET
                if (model.ImageFiles != null && model.ImageFiles.Any())
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    int order = product.Images.Count + 1;
                    foreach (var file in model.ImageFiles)
                    {
                        if (file.Length > 0)
                        {
                            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }

                            _context.ProductImages.Add(new ProductImage
                            {
                                ProductId = product.Id,
                                ImageUrl = "/uploads/" + uniqueFileName,
                                DisplayOrder = order++
                            });
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        // 🎯 YENİ: TEK BİR FOTOĞRAFI SİLME METODU
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int imageId, int productId)
        {
            var image = await _context.ProductImages.FirstOrDefaultAsync(i => i.Id == imageId && i.ProductId == productId);
            if (image != null)
            {
                _context.ProductImages.Remove(image);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Edit", new { id = productId });
        }

        private void SetOrUpdateFeature(Product product, string featureName, string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;

            var existing = product.Features.FirstOrDefault(f => f.Name == featureName);
            if (existing != null)
            {
                existing.Value = value;
            }
            else
            {
                product.Features.Add(new ProductFeature
                {
                    ProductId = product.Id,
                    Name = featureName,
                    Value = value,
                    DisplayOrder = 1
                });
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}