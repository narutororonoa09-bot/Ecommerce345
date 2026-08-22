using Data.Contexts;
using Ecommerce345.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebUI.Helpers;

namespace WebUI.Controllers
{
    public class WishlistController : Controller
    {
        private readonly ShopContext _context;

        public WishlistController(ShopContext context)
        {
            _context = context;
        }

        // GET: /Wishlist/Index (Favorilerim Sayfası)
        public IActionResult Index()
        {
            var favIds = HttpContext.Session.GetJson<List<int>>("Wishlist") ?? new List<int>();

            var products = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Where(p => favIds.Contains(p.Id))
                .ToList();

            return View(products);
        }

        // Favorilere Ekle / Çıkar
        public IActionResult Toggle(int id)
        {
            var favIds = HttpContext.Session.GetJson<List<int>>("Wishlist") ?? new List<int>();

            if (favIds.Contains(id))
            {
                favIds.Remove(id);
            }
            else
            {
                favIds.Add(id);
            }

            HttpContext.Session.SetJson("Wishlist", favIds);

            // Geldiği sayfaya geri döndür
            string? referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer)) return Redirect(referer);

            return RedirectToAction("Index");
        }
    }
}