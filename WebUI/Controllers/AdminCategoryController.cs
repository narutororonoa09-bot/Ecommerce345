using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Data.Contexts;
using Core.Concretes.Entities;

namespace WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCategoryController : Controller
    {
        private readonly ShopContext _context;

        public AdminCategoryController(ShopContext context)
        {
            _context = context;
        }

        // GET: /AdminCategory/Index (Kategori Listesi)
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // GET: /AdminCategory/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /AdminCategory/Create (Kategori Ekleme)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!string.IsNullOrEmpty(category.Name))
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Kategori adı boş olamaz.");
            return View(category);
        }

        // GET: /AdminCategory/Delete/5 (Kategori Silme)
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}