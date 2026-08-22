using Core.Concretes.Entities;
using Data.Contexts;
using Ecommerce345.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebUI.Helpers;
using WebUI.Models;

namespace WebUI.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ShopContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CheckoutController(ShopContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            if (cart.Items.Count == 0) return RedirectToAction("Index", "Home");

            ViewBag.Cart = cart;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            if (cart.Items.Count == 0) return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                try
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user == null) return RedirectToAction("LoginCustomer", "Account");

                    var order = new Order
                    {
                        AppUserId = user.Id,
                        OrderDate = DateTime.Now,
                        TotalAmount = cart.ComputeTotalValue(),
                        OrderStatus = "Hazırlanıyor",
                        FullName = model.FullName,
                        PhoneNumber = model.PhoneNumber,
                        City = model.City,
                        Address = model.Address
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    foreach (var item in cart.Items)
                    {
                        var dbProduct = _context.Products.FirstOrDefault(p => p.Id == item.ProductId);
                        int validProductId = dbProduct != null ? dbProduct.Id : _context.Products.First().Id;

                        // 🎯 OTOMATİK STOK DÜŞÜRME
                        if (dbProduct != null)
                        {
                            dbProduct.Stock -= item.Quantity;
                            if (dbProduct.Stock < 0) dbProduct.Stock = 0; // Stok eksiye düşmesin
                        }

                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = validProductId,
                            ProductName = item.ProductName,
                            ImageUrl = item.ImageUrl,
                            Price = item.Price,
                            Quantity = item.Quantity
                        };
                        _context.OrderItems.Add(orderItem);
                    }

                    await _context.SaveChangesAsync();
                    HttpContext.Session.Remove("Cart");

                    return RedirectToAction("Success");
                }
                catch (Exception ex)
                {
                    var inner = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError("", "Sipariş Hatası: " + inner);
                }
            }

            ViewBag.Cart = cart;
            return View("Index", model);
        }

        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }
    }
}