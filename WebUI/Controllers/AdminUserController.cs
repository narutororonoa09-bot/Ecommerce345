using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Core.Concretes.Entities;
using Data.Contexts;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ShopContext _context;

        public AdminUserController(UserManager<AppUser> userManager, ShopContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // 1. Veritabanındaki Tüm Kullanıcıları Listele
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        // 2. Seçilen Kullanıcının Detayını ve Verdiği Siparişleri Çek
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Kullanıcının Veritabanındaki Siparişlerini Çekiyoruz
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.AppUserId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // Eğer Kullanıcı Satıcı/Mağaza ise Mağaza Bilgilerini Çekiyoruz
            var store = await _context.Stores.FirstOrDefaultAsync(s => s.AppUserId == user.Id);

            ViewBag.Orders = orders;
            ViewBag.Store = store;

            return View(user);
        }
    }
}