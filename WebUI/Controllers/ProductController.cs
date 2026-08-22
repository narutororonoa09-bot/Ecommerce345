using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Data.Contexts;
using Core.Concretes.Entities;

namespace WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ShopContext _context;
        private readonly UserManager<AppUser> _userManager;

        public ProductController(ShopContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Product/Details/5
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            // Yorumları Çekiyoruz
            ViewBag.Reviews = _context.ProductReviews
                .Where(r => r.ProductId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(product);
        }

        // POST: /Product/AddReview
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int productId, int rating, string comment)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null && !string.IsNullOrWhiteSpace(comment))
            {
                var review = new ProductReview
                {
                    ProductId = productId,
                    AppUserId = user.Id,
                    UserName = user.UserName ?? "Müşteri",
                    Rating = rating < 1 ? 1 : (rating > 5 ? 5 : rating),
                    Comment = comment,
                    CreatedAt = DateTime.Now
                };

                _context.ProductReviews.Add(review);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id = productId });
        }

        // GET: /Product/Features/5
        public IActionResult Features(int id)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Features)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }
    }
}