using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Data.Contexts;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrderController : Controller
    {
        private readonly ShopContext _context;

        public AdminOrderController(ShopContext context)
        {
            _context = context;
        }

        // Tüm Siparişler Listesi
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.AppUser)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // 🟢 SİPARİŞ DETAY SAYFASI
        public async Task<IActionResult> Detail(int id)
        {
            var order = await _context.Orders
                .Include(o => o.AppUser)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // 🟢 SİPARİŞ DURUMUNU GÜNCELLEME (Hazırlanıyor -> Kargoda -> Teslim Edildi)
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string orderStatus)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = orderStatus;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Sipariş durumu başarıyla '{orderStatus}' olarak güncellendi.";
            }

            return RedirectToAction("Detail", new { id = orderId });
        }
    }
}