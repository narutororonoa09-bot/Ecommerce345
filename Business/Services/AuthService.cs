using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Core.Utils;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<AppUser> signInManager;
        private readonly UserManager<AppUser> userManager;

        public AuthService(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        public async Task<AutResponseDto> LoginAsync(LoginDto model)
        {
            var result = await signInManager.PasswordSignInAsync(model.Email,model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                return new AutResponseDto { IsSuccessful = true };
            }
            else if (result.IsLockedOut)
            {
                return new AutResponseDto { IsSuccessful = false, Errors = ["Hesabınız çok fazla yanlış denemden dolayı askıya alınmıştır! DATTEBAYO!!!"] };
            }
            else if (result.IsNotAllowed)
            {
                return new AutResponseDto { IsSuccessful = false, Errors = ["Giriş yapma izniniz bulunmuyor.(Örn:  Eposta onayı gerekli olabilir.) DATTEBAYO!!!"] };
            }
            else if (result.RequiresTwoFactor)
            {
                return new AutResponseDto { IsSuccessful = false, Errors = ["İki adımlı doğrulama (2FA) işlemi gereklidir! DATTEBAYO!!!"] };
            }
            else 
            {
                return new AutResponseDto { IsSuccessful = false, Errors = ["Geçersiz Eposta veya şifre! DATTEBAYO!!!"] };
            }
        }

        public async Task LogoutAsync() => await signInManager.SignOutAsync();
        

        public async Task<AutResponseDto> RegisterAdminAsync(RegisterAdminDto model)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                UserType = UserType.Admin,
                AdminProfile = new Admin
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                }
            };
            return await createUserAsync(user, model.Password);
        }

        public async Task<AutResponseDto> RegisterCustomerAsync(RegisterCustomerDto model)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                UserType = UserType.Customer,
                CustomerProfile = new Customer
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                }
            };
            return await createUserAsync(user, model.Password);
        }

        public async Task<AutResponseDto> RegisterStoreAsync(RegisterStoreDto model)
        {
            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                UserType = UserType.StoreOwner,
                StoreProfile = new Store
                {
                    StoreName = model.StoreName,
                    TaxOffice = model.TaxOffice,
                    TaxNumber = model.TaxNumber,
                    ContactEmail = model.ContactEmail,
                    ContactPhone = model.ContactPhone,
                }
            };
            return await createUserAsync(user, model.Password);
        }

        private async Task<AutResponseDto> createUserAsync(AppUser user, string password)
        {
            var result = await userManager.CreateAsync(user, password);
            if(result.Succeeded)
            {
                return new AutResponseDto { IsSuccessful = true };
            }
            else
            {
                return new AutResponseDto { IsSuccessful = false, Errors = result.Errors.Select(e => e.Description) };
            }
                
        }
    }
}
