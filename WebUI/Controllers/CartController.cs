using Data.Contexts;
using Ecommerce345.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebUI.Models;

namespace WebUI.Controllers
{
    public class CartController : Controller
    {
        private readonly ShopContext _context;

        public CartController(ShopContext context)
        {
            _context = context;
        }

        // Sepetim Sayfası
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            return View(cart);
        }

        // Sepete Ürün Ekleme (Resimler dahil edildi)
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
                cart.AddItem(product, 1);
                HttpContext.Session.SetJson("Cart", cart);
            }

            return RedirectToAction("Index");
        }

        // Sepetten Ürün Silme
        public IActionResult RemoveFromCart(int id)
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            cart.RemoveItem(id);
            HttpContext.Session.SetJson("Cart", cart);

            return RedirectToAction("Index");
        }

        // Sepeti Temizleme
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index");
        }
    }
}