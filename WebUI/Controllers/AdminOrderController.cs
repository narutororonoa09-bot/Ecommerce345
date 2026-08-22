using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Data.Contexts;

namespace WebUI.Controllers
{
    [Authorize(Roles = "Admin")] // 🔒 Sadece Satıcılar / Adminler Girebilir
    public class AdminOrderController : Controller
    {
        private readonly ShopContext _context;

        public AdminOrderController(ShopContext context)
        {
            _context = context;
        }

        // GET: /AdminOrder/Index (Gelen Tüm Siparişlerin Listesi)
        public IActionResult Index()
        {
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // POST: /AdminOrder/UpdateStatus (Sipariş Durumunu Güncelleme)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"#SP-{order.Id} numaralı siparişin durumu '{status}' olarak güncellendi.";
            }

            return RedirectToAction("Index");
        }
    }
}