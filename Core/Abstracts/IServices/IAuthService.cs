using Core.Concretes.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Abstracts.IServices
{
    public interface IAuthService
    {
        Task<AutResponseDto> LoginAsync(LoginDto model);
        Task<AutResponseDto> RegisterCustomerAsync(RegisterCustomerDto model);
        Task<AutResponseDto> RegisterAdminAsync(RegisterAdminDto model);
        Task<AutResponseDto> RegisterStoreAsync(RegisterStoreDto model);
        Task LogoutAsync();


    }
}
