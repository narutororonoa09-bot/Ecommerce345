using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Core.Concretes.Entities;
using Data.Contexts;
using WebUI.Models;

namespace WebUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ShopContext _context;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ShopContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        private async Task EnsureRolesExistAsync()
        {
            if (!await _roleManager.RoleExistsAsync("Customer"))
                await _roleManager.CreateAsync(new IdentityRole("Customer"));

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // ==================== MÜŞTERİ KAYIT ====================
        [HttpGet]
        public IActionResult RegisterCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCustomer(RegisterViewModel model)
        {
            await EnsureRolesExistAsync();

            if (ModelState.IsValid)
            {
                var user = new AppUser { UserName = model.UserName, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // ==================== SATICI / MAĞAZA KAYIT ====================
        [HttpGet]
        public IActionResult RegisterSeller()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterSeller(RegisterSellerViewModel model)
        {
            await EnsureRolesExistAsync();

            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Admin");

                    var store = new Store
                    {
                        AppUserId = user.Id,
                        StoreName = model.StoreName,
                        TaxOffice = model.TaxOffice ?? "Belirtilmedi",
                        TaxNumber = model.TaxNumber,
                        ContactPhone = model.PhoneNumber,
                        ContactEmail = model.Email,
                        CommissionRate = 0,
                        Verified = true
                    };

                    _context.Stores.Add(store);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "AdminProduct");
                }

                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // ==================== GİRİŞ YÖNLENDİRME ====================
        [HttpGet]
        public IActionResult Login()
        {
            return RedirectToAction("LoginCustomer");
        }

        // ==================== MÜŞTERİ GİRİŞ ====================
        [HttpGet]
        public IActionResult LoginCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginCustomer(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.UsernameOrEmail)
                           ?? await _userManager.FindByEmailAsync(model.UsernameOrEmail);

                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, false);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                ModelState.AddModelError("", "Geçersiz kullanıcı adı/e-posta veya şifre.");
            }

            return View(model);
        }

        // ==================== SATICI GİRİŞ ====================
        [HttpGet]
        public IActionResult LoginSeller()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginSeller(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.UsernameOrEmail)
                           ?? await _userManager.FindByEmailAsync(model.UsernameOrEmail);

                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    if (!roles.Contains("Admin"))
                    {
                        ModelState.AddModelError("", "Bu alandan sadece Yetkili Satıcılar / Mağazalar giriş yapabilir.");
                        return View(model);
                    }

                    var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, false);

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "AdminProduct");
                    }
                }

                ModelState.AddModelError("", "Geçersiz satıcı kullanıcı adı/e-posta veya şifre.");
            }

            return View(model);
        }

        // ==================== PROFİLİM VE SİPARİŞLERİM (GÜNCELLENDİ) ====================
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("LoginCustomer");

            bool isSeller = User.IsInRole("Admin");

            var model = new ProfileViewModel
            {
                UserName = user.UserName!,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                IsSeller = isSeller
            };

            // 🎯 SATICI İSE VERİTABANINDAKİ MAĞAZA BİLGİLERİNİ ÇEKİYORUZ
            if (isSeller)
            {
                var store = await _context.Stores.FirstOrDefaultAsync(s => s.AppUserId == user.Id);
                if (store != null)
                {
                    model.StoreName = store.StoreName;
                    model.TaxNumber = store.TaxNumber;
                    model.TaxOffice = store.TaxOffice;
                    model.ContactPhone = store.ContactPhone;
                    model.ContactEmail = store.ContactEmail;
                }
            }

            // Müşterinin / Satıcının Siparişlerini Çekiyoruz
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.AppUserId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            ViewBag.Orders = orders;
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("LoginCustomer");

            bool isSeller = User.IsInRole("Admin");
            model.IsSeller = isSeller;

            if (ModelState.IsValid)
            {
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;

                await _userManager.UpdateAsync(user);

                // 🎯 SATICI İSE MAĞAZA BİLGİLERİNİ VERİTABANINDA GÜNCELLİYORUZ
                if (isSeller)
                {
                    var store = await _context.Stores.FirstOrDefaultAsync(s => s.AppUserId == user.Id);
                    if (store != null)
                    {
                        store.StoreName = model.StoreName ?? store.StoreName;
                        store.TaxNumber = model.TaxNumber ?? store.TaxNumber;
                        store.TaxOffice = model.TaxOffice ?? store.TaxOffice;
                        store.ContactPhone = model.ContactPhone ?? store.ContactPhone;
                        store.ContactEmail = model.ContactEmail ?? store.ContactEmail;

                        _context.Stores.Update(store);
                        await _context.SaveChangesAsync();
                    }
                }

                // Şifre değiştirilmek istendiyse
                if (!string.IsNullOrEmpty(model.CurrentPassword) && !string.IsNullOrEmpty(model.NewPassword))
                {
                    var passResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                    if (!passResult.Succeeded)
                    {
                        foreach (var error in passResult.Errors)
                            ModelState.AddModelError("", error.Description);

                        ViewBag.Orders = _context.Orders.Include(o => o.OrderItems).Where(o => o.AppUserId == user.Id).ToList();
                        return View(model);
                    }
                }

                TempData["SuccessMessage"] = isSeller ? "Profil ve Mağaza bilgileriniz başarıyla güncellendi!" : "Profil bilgileriniz başarıyla güncellendi!";
                return RedirectToAction("Profile");
            }

            ViewBag.Orders = _context.Orders.Include(o => o.OrderItems).Where(o => o.AppUserId == user.Id).ToList();
            return View(model);
        }

        // ==================== SİPARİŞ İPTAL ETME ====================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.AppUserId == user!.Id);

            if (order != null && order.OrderStatus == "Hazırlanıyor")
            {
                order.OrderStatus = "İptal Edildi";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Siparişiniz başarıyla iptal edildi.";
            }

            return RedirectToAction("Profile");
        }

        // ==================== ÇIKIŞ YAP ====================
        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}